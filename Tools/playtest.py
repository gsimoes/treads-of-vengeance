#!/usr/bin/env python3
"""Play the game without a person at the keyboard and report what happened.

    python Tools/playtest.py run [NAME ...]   play scenarios (all of them by default)
    python Tools/playtest.py test             run the unit tests
    python Tools/playtest.py check            both; run this before opening a pull request
    python Tools/playtest.py list             list the scenarios
    python Tools/playtest.py last             show the latest run again
    python Tools/playtest.py edit METHOD      run an editor method, such as one that builds a scene

Exit code: 0 everything passed, 1 something failed, 2 the run itself could not finish.
It starts Unity, which cannot work inside a sandboxed terminal: run it outside the sandbox.
Each run writes .playtest/runs/<time>/summary.json. Read that first. Playtests/README.md has the rest.
Needs only Python 3.9+ and the Unity version named in Game/ProjectSettings/ProjectVersion.txt.
"""
from __future__ import annotations

import argparse
import fnmatch
import json
import os
import re
import shutil
import subprocess
import sys
import time
import xml.etree.ElementTree as ET
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
PROJECT = REPO / "Game"
SCENARIOS = REPO / "Playtests" / "scenarios"
WORK = REPO / ".playtest"
SHADOW = WORK / "shadow" / "Game"
MIRRORED = ("Assets", "Packages", "ProjectSettings")
SCENARIO_TEST = re.compile(r'Scenarios\.Play\("(.+)"\)$')
COMPILE_ERROR = re.compile(r"^(.+?\(\d+,\d+\)): error (CS\d+: .*)$", re.MULTILINE)
# Unity gives up on its licensing client. It then retries forever instead of exiting.
NO_LICENSING = re.compile(r"\[Licensing::Module\] (?:Error: )?(?:Timed-out after [\d.]+s, waiting for"
                          r"|Licensing initialization failed|The re-connection attempt was UN-successful)")


class Stop(Exception):
    """The run cannot go ahead. The message says what to do about it."""


def find_unity() -> Path:
    override = os.environ.get("UNITY_EDITOR")
    if override:
        if Path(override).is_file():
            return Path(override)
        raise Stop(f"UNITY_EDITOR points to '{override}', which is not a file.")

    version_file = PROJECT / "ProjectSettings" / "ProjectVersion.txt"
    version = re.search(r"m_EditorVersion:\s*(\S+)", version_file.read_text(encoding="utf-8")).group(1)
    if sys.platform == "win32":
        roots = [Path(os.environ.get("ProgramFiles", r"C:\Program Files")) / "Unity" / "Hub" / "Editor"]
        hub = Path(os.environ.get("APPDATA", "")) / "UnityHub"
        binary = Path("Editor") / "Unity.exe"
    elif sys.platform == "darwin":
        roots = [Path("/Applications/Unity/Hub/Editor")]
        hub = Path.home() / "Library" / "Application Support" / "UnityHub"
        binary = Path("Unity.app") / "Contents" / "MacOS" / "Unity"
    else:
        roots = [Path.home() / "Unity" / "Hub" / "Editor"]
        hub = Path.home() / ".config" / "UnityHub"
        binary = Path("Editor") / "Unity"
    try:
        # Unity Hub records a custom install folder here as a bare JSON string.
        extra = json.loads((hub / "secondaryInstallPath.json").read_text(encoding="utf-8"))
        if extra:
            roots.append(Path(extra))
    except (OSError, ValueError):
        pass

    for root in roots:
        if (root / version / binary).is_file():
            return root / version / binary
    looked = ", ".join(str(root / version) for root in roots)
    raise Stop(f"Unity {version} is not installed (looked in {looked}). "
               "Install it with Unity Hub, or set UNITY_EDITOR to the editor's executable.")


def is_open(project: Path) -> bool:
    """True while a Unity process holds the project. Unity refuses to open it a second time."""
    lock = project / "Temp" / "UnityLockfile"
    if not lock.exists():
        return False
    try:
        with open(lock, "r+b") as handle:
            if sys.platform != "win32":
                import fcntl
                fcntl.flock(handle, fcntl.LOCK_EX | fcntl.LOCK_NB)
                fcntl.flock(handle, fcntl.LOCK_UN)
        return False
    except OSError:
        return True


def mirror(source: Path, target: Path) -> None:
    """Make target hold exactly what source holds, copying only what changed."""
    target.mkdir(parents=True, exist_ok=True)
    wanted = set()
    for folder, folders, files in os.walk(source):
        relative = Path(folder).relative_to(source)
        (target / relative).mkdir(exist_ok=True)
        wanted.update(relative / name for name in folders)
        for name in files:
            wanted.add(relative / name)
            original, copy = Path(folder) / name, target / relative / name
            stamp = original.stat()
            if (not copy.exists() or copy.stat().st_size != stamp.st_size
                    or int(copy.stat().st_mtime) != int(stamp.st_mtime)):
                shutil.copy2(original, copy)
    for folder, folders, files in os.walk(target, topdown=False):
        relative = Path(folder).relative_to(target)
        for name in files:
            if relative / name not in wanted:
                (Path(folder) / name).unlink()
        for name in folders:
            if relative / name not in wanted:
                shutil.rmtree(Path(folder) / name, ignore_errors=True)


def adopt_metas(shadow_assets: Path, assets: Path) -> list[str]:
    """Bring back the .meta files Unity wrote for assets that had none.

    Unity gives every new asset a .meta the first time it imports it. When that happened in
    the shadow copy, the working tree needs the same file, or the asset gets a second identity later.
    """
    adopted = []
    for meta in shadow_assets.rglob("*.meta"):
        relative = meta.relative_to(shadow_assets)
        ours = assets / relative
        if ours.with_suffix("").exists() and not ours.exists():
            shutil.copy2(meta, ours)
            adopted.append((Path("Game") / "Assets" / relative).as_posix())
    return sorted(adopted)


def stamps(root: Path) -> dict[Path, tuple[int, int]]:
    return {path.relative_to(root): (path.stat().st_mtime_ns, path.stat().st_size)
            for path in root.rglob("*") if path.is_file()}


def edit(method: str, limit: float) -> int:
    """Run a static editor method in the mirror and bring back the project files it changed.

    This is how an agent builds or changes scenes and assets with no editor open. Only our own
    assets and the layer names come back: Unity also rewrites settings nobody asked it to.
    """
    unity = find_unity()
    # The editor picks up changed assets by itself, but a scene it has open would be pulled from under it.
    editing = is_open(PROJECT)
    if is_open(SHADOW):
        raise Stop("Another playtest is still running. Wait for it, then try again.")
    for name in MIRRORED:
        mirror(PROJECT / name, SHADOW / name)

    run = WORK / "runs" / (time.strftime("%Y%m%d-%H%M%S") + "-edit")
    run.mkdir(parents=True)
    log = run / "unity-edit.log"
    before = {name: stamps(SHADOW / name) for name in MIRRORED}
    print(f"playtest: running {method} in Unity (log: {log.relative_to(REPO)})", flush=True)
    code = wait_for(subprocess.Popen([str(unity), "-batchmode", "-quit", "-projectPath", str(SHADOW),
                                      "-forgetProjectPath", "-executeMethod", method, "-logFile", str(log)]), log, limit)
    text = log.read_text(encoding="utf-8", errors="replace") if log.exists() else ""
    if code != 0:
        print(f"playtest: EDIT FAILED (exit {code}). Nothing was brought back.")
        problems = list(dict.fromkeys(f"{where}: {what}" for where, what in COMPILE_ERROR.findall(text)))
        for line in problems or text.strip().splitlines()[-40:]:
            print(f"  {line}")
        return 2

    changed, held_back = [], []
    for name in MIRRORED:
        for relative, stamp in stamps(SHADOW / name).items():
            path = Path(name) / relative
            ours = path.is_relative_to(Path("Assets") / "_Project") or path == Path("Assets") / "_Project.meta" \
                or path == Path("ProjectSettings") / "TagManager.asset"
            if ours and before[name].get(relative) != stamp:
                if editing and path.suffix in (".unity", ".prefab"):
                    held_back.append(path.as_posix())
                    continue
                (PROJECT / path).parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(SHADOW / path, PROJECT / path)
                changed.append(path.as_posix())
    if held_back:
        print("playtest: the editor has Game open, so these were NOT brought back. Close it and run this again:")
        for path in sorted(held_back):
            print(f"  {path}")
    print(f"playtest: EDIT DONE. {len(changed)} files written under Game:")
    for path in sorted(changed):
        print(f"  {path}")
    return 0


def scenario_names() -> list[str]:
    return sorted(path.relative_to(SCENARIOS).with_suffix("").as_posix() for path in SCENARIOS.rglob("*.json"))


def choose(patterns: list[str]) -> list[str]:
    names = scenario_names()
    if not names:
        raise Stop(f"There are no scenarios in {SCENARIOS}.")
    if not patterns:
        return names
    chosen = []
    for pattern in patterns:
        matched = [n for n in names if fnmatch.fnmatch(n, pattern) or fnmatch.fnmatch(n, "*/" + pattern)]
        if not matched:
            raise Stop(f"No scenario matches '{pattern}'. There are: {', '.join(names)}")
        chosen += [n for n in matched if n not in chosen]
    return chosen


def stop(process: subprocess.Popen) -> None:
    """End the Unity this command launched, and the helpers Unity started."""
    if sys.platform == "win32":
        try:
            # /T ends the helpers too. Inside a sandbox taskkill can hang; kill() below still works there.
            subprocess.run(["taskkill", "/PID", str(process.pid), "/T", "/F"], capture_output=True, timeout=10)
        except subprocess.TimeoutExpired:
            pass
    if process.poll() is None:
        process.kill()
    process.wait()


def wait_for(process: subprocess.Popen, log: Path, limit: float) -> int | str:
    """Wait for Unity to exit and return its exit code.

    Returns "timeout" or "blocked" instead, after stopping Unity, when it runs past the limit or
    its log shows it cannot reach its licensing client. The second is what a sandboxed terminal
    looks like, and Unity would otherwise sit there retrying.
    """
    deadline = time.monotonic() + limit
    read = 0
    try:
        while True:
            try:
                return process.wait(timeout=2)
            except subprocess.TimeoutExpired:
                pass
            if time.monotonic() > deadline:
                stop(process)
                return "timeout"
            if log.exists():
                with open(log, "rb") as handle:
                    handle.seek(max(0, read - 200))
                    fresh = handle.read()
                    read = handle.tell()
                if NO_LICENSING.search(fresh.decode("utf-8", errors="replace")):
                    stop(process)
                    return "blocked"
    except BaseException:
        # Interrupted: do not leave a headless Unity behind holding the mirror.
        stop(process)
        raise


def launch(unity: Path, project: Path, platform: str, category: str | None, run: Path,
           env: dict, limit: float) -> dict:
    """Run one test platform in a headless editor and say how it ended."""
    results = run / f"results-{platform.lower()}.xml"
    log = run / f"unity-{platform.lower()}.log"
    command = [str(unity), "-batchmode", "-projectPath", str(project), "-forgetProjectPath", "-runTests",
               "-testPlatform", platform, "-testResults", str(results), "-logFile", str(log)]
    if category:
        command += ["-testCategory", category]

    started = time.monotonic()
    code = wait_for(subprocess.Popen(command, env=env), log, limit)

    text = log.read_text(encoding="utf-8", errors="replace") if log.exists() else ""
    outcome = {
        "platform": platform,
        "seconds": round(time.monotonic() - started, 1),
        "exit": code,
        "log": log.relative_to(REPO).as_posix(),
        "compile_errors": list(dict.fromkeys(f"{where}: {what}" for where, what in COMPILE_ERROR.findall(text))),
        "total": 0,
        "failed": [],
        "scenarios": {},
    }
    if results.exists():
        root = ET.parse(results).getroot()
        for case in root.iter("test-case"):
            outcome["total"] += 1
            message = (case.findtext("failure/message") or "").strip()
            scenario = SCENARIO_TEST.search(case.get("fullname", ""))
            if scenario:
                outcome["scenarios"][scenario.group(1)] = (case.get("result"), message)
            elif case.get("result") == "Failed":
                outcome["failed"].append({"test": case.get("fullname"), "message": message})

    if code in ("timeout", "blocked"):
        outcome["status"], outcome["exit"] = code, None
    elif outcome["compile_errors"]:
        outcome["status"] = "compile-error"
    elif not results.exists():
        outcome["status"] = "crashed"
        outcome["log_tail"] = text.strip().splitlines()[-15:]
    elif code == 0:
        outcome["status"] = "passed"
    elif code == 2:
        outcome["status"] = "failed"
    else:
        outcome["status"] = "crashed"
        outcome["log_tail"] = text.strip().splitlines()[-15:]
    return outcome


def execute(command: str, patterns: list[str], limit: float) -> int:
    unity = find_unity()
    chosen = choose(patterns) if command != "test" else []

    # Unity opens a project once at a time and rewrites files in it as it does. So a run never opens
    # Game: it plays a mirror of the working tree, which works while the editor has Game open and
    # leaves the working tree as it was.
    if is_open(SHADOW):
        raise Stop("Another playtest is still running. Wait for it, then try again.")
    if not (SHADOW / "Library").exists():
        print("playtest: first run in this checkout. Unity imports every asset, which takes about four minutes.",
              flush=True)
    for name in MIRRORED:
        mirror(PROJECT / name, SHADOW / name)

    run = WORK / "runs" / time.strftime("%Y%m%d-%H%M%S")
    run.mkdir(parents=True)
    env = dict(os.environ, TOV_PLAYTEST_OUT=str(run), TOV_PLAYTEST_SCENARIOS=str(SCENARIOS),
               TOV_PLAYTEST_ONLY=";".join(chosen))
    plan = {"run": [("PlayMode", "Playtest")],
            "test": [("EditMode", None), ("PlayMode", "!Playtest")],
            "check": [("EditMode", None), ("PlayMode", None)]}[command]

    launches = []
    for platform, category in plan:
        print(f"playtest: running {platform} in Unity (log: {(run / f'unity-{platform.lower()}.log').relative_to(REPO)})",
              flush=True)
        launches.append(launch(unity, SHADOW, platform, category, run, env, limit))
        if launches[-1]["status"] not in ("passed", "failed"):
            break

    adopted = adopt_metas(SHADOW / "Assets", PROJECT / "Assets")
    summary = assemble(command, run, chosen, launches, adopted)
    (run / "summary.json").write_text(json.dumps(summary, indent=2), encoding="utf-8")
    (WORK / "latest").write_text(run.relative_to(REPO).as_posix(), encoding="utf-8")
    report(summary)
    return {"passed": 0, "failed": 1}.get(summary["status"], 2)


def assemble(command: str, run: Path, chosen: list[str], launches: list[dict], adopted: list[str]) -> dict:
    """Join what Unity wrote about the scenarios with what the test runner and the log say."""
    played = {}
    written = run / "summary.json"
    if written.exists():
        for scenario in json.loads(written.read_text(encoding="utf-8")).get("scenarios", []):
            played[scenario["name"]] = scenario

    verdicts = {}
    for outcome in launches:
        verdicts.update(outcome.pop("scenarios"))
    scenarios = []
    for name in chosen:
        scenario = played.get(name) or {"name": name, "status": "not-run", "failures": [], "errors": []}
        result, message = verdicts.get(name, (None, ""))
        if result == "Failed" and scenario["status"] in ("passed", "not-run"):
            # The test runner failed it for a reason the scenario itself did not see, such as a timeout
            # or an exception while its scene was loading.
            scenario["status"] = "failed"
            scenario["failures"].append(message or "the test runner failed this scenario; see the Unity log")
        if scenario.get("timeline"):
            scenario["folder"] = (run / name).relative_to(REPO).as_posix()
        if "seconds" in scenario:
            scenario["seconds"] = round(scenario["seconds"], 3)
        scenarios.append(scenario)

    halted = next((o["status"] for o in launches if o["status"] not in ("passed", "failed")), None)
    failed = (any(s["status"] != "passed" for s in scenarios) or any(o["failed"] for o in launches)
              or any(o["status"] == "failed" for o in launches))
    return {
        "status": halted or ("failed" if failed else "passed"),
        "command": command,
        "run": run.relative_to(REPO).as_posix(),
        "project": SHADOW.relative_to(REPO).as_posix(),
        "compile_errors": [e for o in launches for e in o["compile_errors"]],
        "scenarios": scenarios,
        "tests": launches,
        "adopted_metas": adopted,
    }


def report(summary: dict) -> None:
    """Print what an agent needs to decide its next step, and where to read more."""
    scenarios = summary["scenarios"]
    tests = sum(o["total"] for o in summary["tests"]) - sum(1 for s in scenarios if s["status"] != "not-run")
    failed_tests = [f for o in summary["tests"] for f in o["failed"]]
    parts = []
    if scenarios:
        parts.append(f"{sum(1 for s in scenarios if s['status'] == 'passed')}/{len(scenarios)} scenarios passed")
    if tests > 0 or failed_tests:
        parts.append(f"{tests - len(failed_tests)}/{tests} unit tests passed")
    print(f"\nplaytest: {summary['status'].upper()}" + (" (" + ", ".join(parts) + ")" if parts else ""))

    for error in summary["compile_errors"]:
        print(f"  compile error  {error}")
    for outcome in summary["tests"]:
        if outcome["status"] == "timeout":
            print(f"  {outcome['platform']} did not finish in time and was stopped. See {outcome['log']}")
        elif outcome["status"] == "blocked":
            print(f"  {outcome['platform']} could not start: Unity cannot reach its licensing client from this shell,\n"
                  "  which is what a sandboxed terminal looks like. Unity was stopped. Run this command outside\n"
                  "  the sandbox, asking for that permission if your agent needs it, then try again.\n"
                  f"  If the shell is not sandboxed, open Unity Hub and check that you are signed in. See {outcome['log']}")
        elif outcome["status"] == "crashed":
            print(f"  {outcome['platform']} ended without results (exit {outcome['exit']}). Last lines of {outcome['log']}:")
            for line in outcome.get("log_tail", []):
                print(f"      {line}")
    for failure in failed_tests:
        print(f"  FAIL  {failure['test']}")
        for line in failure["message"].splitlines():
            print(f"          {line}")
    for scenario in scenarios:
        mark = {"passed": "ok  ", "failed": "FAIL"}.get(scenario["status"], "--  ")
        print(f"  {mark}  {scenario['name']}" + ("" if scenario["status"] != "not-run" else "  (did not run)"))
        for line in scenario["failures"] + scenario["errors"]:
            print(f"          {line}")
        if scenario["status"] == "failed" and scenario.get("folder"):
            print(f"          timeline: {scenario['folder']}/events.jsonl")
    if summary["adopted_metas"]:
        print("  Unity wrote .meta files for new assets. They are now in the working tree; commit them with the assets:")
        for meta in summary["adopted_metas"]:
            print(f"      {meta}")
    print(f"  details: {summary['run']}/summary.json")


def show_list() -> int:
    for name in scenario_names():
        try:
            about = json.loads((SCENARIOS / (name + ".json")).read_text(encoding="utf-8")).get("about", "")
        except ValueError as problem:
            about = f"(cannot be read: {problem})"
        print(f"{name:<28} {about}")
    return 0


def show_last() -> int:
    pointer = WORK / "latest"
    if not pointer.exists():
        raise Stop("There is no run yet. Start one with: python Tools/playtest.py run")
    report(json.loads((REPO / pointer.read_text(encoding="utf-8") / "summary.json").read_text(encoding="utf-8")))
    return 0


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    commands = parser.add_subparsers(dest="command", required=True)
    for name, text in (("run", "play scenarios"), ("test", "run the unit tests"), ("check", "run everything")):
        command = commands.add_parser(name, help=text)
        if name != "test":
            command.add_argument("names", nargs="*", metavar="NAME",
                                 help="scenario name or pattern, such as ren/jump, jump or 'feel/*'")
        command.add_argument("--timeout", type=float, default=1800, metavar="SECONDS",
                             help="stop Unity if one launch takes longer (default: 1800)")
    commands.add_parser("list", help="list the scenarios")
    commands.add_parser("last", help="show the latest run again")
    command = commands.add_parser("edit", help="run a static editor method and keep the assets it writes")
    command.add_argument("method", metavar="METHOD", help="such as ThreadsOfVengeance.Editor.GreyboxFightBuilder.Build")
    command.add_argument("--timeout", type=float, default=1800, metavar="SECONDS",
                         help="stop Unity if it takes longer (default: 1800)")
    args = parser.parse_args()

    try:
        if args.command == "list":
            return show_list()
        if args.command == "last":
            return show_last()
        if args.command == "edit":
            return edit(args.method, args.timeout)
        return execute(args.command, getattr(args, "names", []), args.timeout)
    except Stop as problem:
        print(f"playtest: {problem}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    sys.exit(main())
