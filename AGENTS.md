# Threads of Vengeance

A metroidvania built in Unity. This file is the standing brief for every coding agent in this
repo: Claude Code, Codex, Antigravity, and any other. Keep it short and current: if a rule here
is wrong, fix it here. `CLAUDE.md` only imports this file.

## Where things live

| Path | What it is |
|---|---|
| `Game/` | The Unity project (open this folder in Unity Hub). |
| `Game/Assets/_Project/` | All of **our** game content. Third-party packages stay outside it. |
| `Design/` | Game design: GDD, concepts, decisions, references, feel targets. Markdown first. |
| `Playtests/` | Scripted playthroughs agents run, and how the agent loop works. |
| `ArtSource/` | Source art that Unity does not import directly (`.blend`, `.psd`, `.aseprite`, raw audio). Exports go into `Game/Assets/_Project/Art` or `Audio`. |
| `Tools/` | Scripts and editor utilities that are not part of the game build. |
| `.playtest/` | Playtest runs and the mirrored project they use. Generated, ignored. |

Inside `Game/Assets/_Project/`:

```
_Project/
  Scripts/         # one assembly, ThreadsOfVengeance
    Core/          # bootstrapping, services, save system, input wrapper, telemetry
    Player/        # controller, abilities, health
    Abilities/     # unlockable movement/combat abilities (dash, wall jump...)
    Enemies/
    World/         # rooms, doors, transitions, ability gates, checkpoints
    UI/
    Editor/        # editor-only tools (own asmdef, Editor platform only)
  Art/  Audio/  Animations/  Prefabs/  Scenes/  ScriptableObjects/  Settings/
  Tests/
    EditMode/      # unit tests
    PlayMode/      # play mode tests, and Playtest/, which plays the scenarios
```

## The agent loop

Agents develop this game by playing it: play, read what happened, fix, play again.
[`Playtests/README.md`](Playtests/README.md) is the full procedure. The short version:

```
python Tools/playtest.py run      # play every scenario headless
python Tools/playtest.py check    # unit tests and scenarios; must pass before a pull request
```

Each run prints a verdict and writes `.playtest/runs/<time>/summary.json`, a timeline per
scenario, and screenshots. Read the summary first.

- **Fix on your own:** bugs, crashes, logged errors, and behaviour that contradicts `Design/`.
  A fix comes with a scenario that fails without it.
- **Propose, do not change:** mechanics, features, and any number that changes how the game
  feels. Write a concept or open an issue and let Guilherme decide.
- **Feel is recorded, then checked.** When Guilherme says how something should feel, follow
  [`Design/Feel/README.md`](Design/Feel/README.md): log his words, find the number, and pin it
  with a `feel/` scenario so later work stays consistent. A failing `feel/` scenario means the
  game drifted; restore the game, never the target.
- **Findings you do not fix** become GitHub issues labelled `playtest` (`loop` for the tooling).
- **Always improve the loop.** If a bug got past the scenarios, a message was unclear, or a step
  was manual, fix that in the same change. The loop is part of the game's code.
- Never make a run pass by weakening a check or deleting a scenario.
- Stop only programs you started. Guilherme's Unity editor may be open with unsaved work, and
  the playtest command ends the Unity it launches by itself.

## Unity conventions

- Unity 6 (`6000.6.0f1`), 2D URP, new Input System. Don't add packages without saying why.
- One `MonoBehaviour` per file; file name = class name. Namespace `ThreadsOfVengeance.<Folder>`.
- Put tunable numbers (speeds, jump heights, timings) in `ScriptableObject` configs or
  `[SerializeField]` fields, never hard-coded constants.
- Prefer composition: small components (`PlayerMovement`, `PlayerJump`, `PlayerDash`)
  over one giant controller.
- Physics and movement in `FixedUpdate`; read input in `Update`.
- Every gameplay component reports what a player would notice through `Core.Telemetry`
  (position, current move, health; hits and other instants as events), so scenarios can check it.
- Anything random takes its seed from one place, so a playthrough can be repeated exactly.
- Every script and asset has a `.meta` file. Always commit them together, and never
  hand-edit GUIDs. Unity writes the `.meta`; a headless playtest run brings new ones back.
- Do not edit `.unity`, `.prefab` or `.asset` YAML by hand unless the change is trivial
  and you have said so. Use the Unity MCP (or ask Guilherme) for scene/prefab changes. With the
  editor closed, `python Tools/playtest.py edit <method>` runs an editor script that makes them.
- Never touch `Game/Library`, `Temp`, `Logs`, `UserSettings` (generated, ignored).

## Design workflow

- New ideas start as a concept in `Design/Concepts/` using `_TEMPLATE.md`
  (the `design-concept` skill does this).
- When a concept is accepted, record it in `Design/Decisions/` (one short file per decision,
  numbered `0001-...md`) and update `Design/GDD.md`.
- Code should trace back to the GDD: if you implement something the GDD does not describe,
  add it to the GDD in the same change.
- Feel targets live in `Design/Feel/`, one file per character or system.

## Tools available (see README for setup)

- **Playtest command** (`python Tools/playtest.py`): works for every agent, with the editor open
  or closed. This is how you compile, test and play. It starts Unity, which cannot work inside a
  sandboxed terminal: run it outside your sandbox, asking for that permission if you need to.
- **Unity MCP** (`unity` in Claude Code, `unityMCP` in Codex and Antigravity): read console
  errors, inspect/edit scenes, create GameObjects, run tests in the open editor. Requires Unity
  open with MCP for Unity running. Needed for scene and prefab changes; not needed for the loop.
- **Blender MCP** (`blender`): build or tweak models/scenes in a running Blender.
  Runs in safe mode. Save the `.blend` before asking it to run code.
- If an MCP server is not connected, say so and continue with file edits; don't guess
  editor state.
- **Skills** are in `.claude/skills/` for Claude Code and `.agents/skills/` for Codex and
  Antigravity. Keep the two folders identical.

## Working rules

- Small, focused PRs. Branch names: `feature/...`, `fix/...`, `design/...`.
- After C# changes, run `python Tools/playtest.py check` before calling it done. It reports
  compile errors, failed tests and failed scenarios. With the editor open you can also read the
  Unity console through the MCP.
- Write EditMode/PlayMode tests for logic that isn't pure feel (inventory, save data,
  ability unlocks). What the player does and sees gets a scenario. Whether it feels right is
  judged by Guilherme playing, then recorded as a feel target.
- Binary assets go through Git LFS (`.gitattributes`). Don't commit binaries that aren't covered.
