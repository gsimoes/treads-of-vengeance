# Playtests

How an agent plays Threads of Vengeance, reads what happened, and fixes what it finds.
Everything here is shell commands and files, so it works the same for any agent, and for a person.

## The loop

1. **Play.** `python Tools/playtest.py run` plays every scenario in a headless Unity.
2. **Read.** The command prints a verdict and where the details are. Start with `summary.json`.
3. **Decide.** For each failure, work out which of three things it is:
   - **The game is wrong.** Fix the game.
   - **The scenario is wrong** (it expected something the design never promised). Fix the scenario and say why in the pull request.
   - **The loop is wrong** (a flaky wait, an unreadable message, a missing reading). Fix the loop. See [Improve the loop](#improve-the-loop).
4. **Change.** Work on a `fix/...` or `feature/...` branch. A bug fix comes with a scenario that fails without the fix.
5. **Play again.** `python Tools/playtest.py check` must pass before you open a pull request. Put the before and after verdicts in the description.

When nothing fails, look for what is not yet played: a move with no scenario, a number in
`Design/` that nothing checks, a screenshot that looks wrong. Add the scenario first, then fix what it shows.

## What you may change without asking

| You found | Do this |
|---|---|
| A bug, a crash, an error in the log, behaviour that contradicts `Design/` | Fix it and open a pull request. |
| A weakness in the loop itself | Fix it in the same pull request, or its own. |
| Something you would design differently: a mechanic, a number that changes how the game feels, a new feature | Do not change it. Write a concept in `Design/Concepts/` or open an issue, and let Guilherme decide. |
| A failing `feel/` scenario | The game drifted from an approved target. Restore the game. Never edit the target to match. |
| A problem you cannot fix now | Open a GitHub issue. See [Findings](#findings). |

Never make a run pass by weakening a check, widening a tolerance, or deleting a scenario.
If a check is wrong, say so in the pull request and fix it for that reason.

## Commands

```
python Tools/playtest.py run                play every scenario
python Tools/playtest.py run jump "feel/*"  play some: a name, the end of a name, or a pattern
python Tools/playtest.py test               unit tests only (EditMode and PlayMode)
python Tools/playtest.py check              everything; the gate before a pull request
python Tools/playtest.py list               what scenarios exist and what each proves
python Tools/playtest.py last               print the latest verdict again
python Tools/playtest.py edit METHOD        run an editor method that builds or changes assets
```

Exit code `0` means everything passed, `1` means something failed, `2` means the run could not
finish (compile error, Unity missing, sandboxed terminal, timeout).

It needs Python 3.9+ and the Unity version in `Game/ProjectSettings/ProjectVersion.txt`. It finds
Unity through Unity Hub's install folder; set `UNITY_EDITOR` to the executable if yours is elsewhere.

**It plays a copy.** Unity opens a project once at a time, and rewrites files in it as it does.
So the command never opens `Game/`: it mirrors your working tree into `.playtest/shadow/` and plays
that, uncommitted changes included. It works whether or not the editor is open, and leaves your
working tree as it was. The first run in a checkout imports every asset and takes about four
minutes; after that `run` takes about 20 seconds and `check` about 40.
If Unity writes `.meta` files for new assets there, the command copies them back and lists them.
Commit them with the assets.

**Building scenes and assets.** `edit` runs a static C# editor method in the same mirror and copies
back the files under `Assets/_Project` that it wrote, plus the layer names. While the editor has `Game`
open it leaves scenes and prefabs out, and says so. The greybox fight is built this way:
`python Tools/playtest.py edit ThreadsOfVengeance.Editor.GreyboxFightBuilder.Build`. That replaces the
scene, so once someone has edited it by hand, change it in the editor instead.

**Not in a sandbox.** Unity has to reach its licensing service and its own helper processes, and
a sandboxed terminal blocks both. If your agent runs commands in a sandbox, run this one outside
it, asking for that permission if you need to. When it does run sandboxed, the command notices
within about a minute, stops Unity, reports `BLOCKED` and says so. The README's
[agent setup](../README.md#agent-setup) has what each agent needs.

**From inside the editor.** Scenarios are ordinary PlayMode tests in the `Playtest` category, so
the Test Runner window and the Unity MCP's `run_tests` play them too and write the same files,
under `.playtest/runs/<time>-editor/`.

## Reading a run

Each run has a folder, `.playtest/runs/<time>/`. Read in this order and stop when you know enough.

| File | What it tells you |
|---|---|
| `summary.json` | The verdict, compile errors, failed unit tests, and per scenario: status, each failed check with what it expected and got, and errors the game logged. |
| `<scenario>/events.jsonl` | The timeline: every input, state change, event, check and log line, with game time `t`. Search it; do not read it whole. |
| `<scenario>/shots/*.png` | Stills of the main camera at the moments the scenario asked for. Look at them: a run can pass every check and still look wrong. |
| `unity-playmode.log`, `unity-editmode.log` | Unity's own log. Needed for crashes and import problems. |
| `results-*.xml` | NUnit results, for tools that want them. |

A timeline line looks like one of these:

```
{"t":0.0167,"kind":"input","name":"press","value":"w"}
{"t":0.0333,"kind":"state","name":"ren.move","value":"Rise","was":"Idle"}
{"t":0.5,"kind":"sample","ren.facing":1,"ren.frame":0,"ren.height":1.8996,"ren.x":0}
{"t":0.2333,"kind":"event","name":"fx.freeze"}
{"t":0.9,"kind":"expect","name":"max(ren.height) ~ 1.9 +- 0.02","value":"1.8996","ok":true}
{"t":1.2,"kind":"log","name":"Error","value":"NullReferenceException: ...","stack":"..."}
```

Text readings are logged when they change, numbers ten times a second, everything else as it happens.

## Writing a scenario

A scenario is one JSON file under `Playtests/scenarios/`. Its name is its path: `ren/jump`.
It says what it proves, which scene to load, and the steps to play.

```json
{
  "about": "A jump rises, falls, and lands on the floor it left.",
  "scene": "Assets/_Project/Scenes/RenPreview.unity",
  "steps": [
    { "tap": "w" },
    { "until": "ren.move == Land", "within": 2 },
    { "expect": "path(ren.move) == Idle>Rise>Fall>Land" },
    { "expect": "max(ren.height) ~ 1.9 +- 0.02", "note": "Design/Feel/ren.md: jump height" }
  ]
}
```

Each step does exactly one thing:

| Step | What it does |
|---|---|
| `{ "press": "d" }` | Holds a key or mouse button down until a `release`. |
| `{ "release": "d" }` | Lets it go. |
| `{ "tap": "w" }` | Presses for one frame. |
| `{ "hold": "d", "seconds": 1 }` | Presses, waits, releases. |
| `{ "aim": [0.25, 0.5] }` | Moves the mouse to a point in the view: `[0, 0]` is bottom left, `[1, 1]` top right. |
| `{ "wait": 0.5 }` | Lets the game play for that many seconds. |
| `{ "until": "<check>", "within": 2 }` | Plays until the check holds. Fails and ends the scenario if it does not hold in time (default 5 seconds). |
| `{ "expect": "<check>" }` | Checks now. A failure is recorded and the scenario carries on. |
| `{ "mark": "label" }` | Starts a new measuring window. See below. |
| `{ "shot": "name" }` | Saves a still to `shots/name.png`. |
| `{ "bot": "careful", "seed": 1, "within": 60, "film": 0.1 }` | Lets a bot play the fight to its end. Fails if it takes longer than `within`. `film` saves a still every that many seconds to `film/`. See below. |

Any step may carry a `"note"`, which is printed when it fails. Use it to say why the check matters
or where the number comes from.

**Keys** are Input System key names (`a`, `w`, `space`, `backspace`, `leftArrow`, `digit1`), or
`lmb`, `rmb`, `mmb` for the mouse. The scenario's keyboard and mouse replace the real ones for the
run, so the game's own input code is what gets played.

When the game picks the key, name the reading that says which: `{ "tap": "$ren.prompt" }` presses
whatever `ren.prompt` shows at that moment. It works for `press`, `tap` and `hold`.

**Checks** have the form `<reading> <op> <value>`:

| Reading | Meaning |
|---|---|
| `ren.x` | The current value of a reading the game reports. |
| `max(ren.height)`, `min(...)` | The highest or lowest value since the latest mark. |
| `span(ren.height)` | Highest minus lowest since the latest mark. |
| `delta(ren.x)` | Now minus the value at the latest mark. |
| `count(fx.snap)` | How many times an event fired since the latest mark. An event that never fired counts 0, so check the spelling. |
| `path(ren.move)` | Every value a text reading has had since the latest mark, joined with `>`: `Idle>Jab>Cross`. |
| `time` | Seconds of game time since the latest mark. |

| Op | Use |
|---|---|
| `==` `!=` | Numbers or text. |
| `<` `<=` `>` `>=` | Numbers. |
| `~` | Close to, and it must say how close: `~ 1.9 +- 0.05`. |
| `has` | Text contains: `path(ren.move) has Jab>Cross`. |

A scenario starts with a mark; `mark` steps move it. Put a mark before each thing you measure.

**Time is exact.** A scenario plays in fixed 60 fps frames (set `"fps"` to change it), so the same
scenario gives the same numbers on any machine and runs as fast as the machine allows. A key press
reaches the game on the next frame, so times measured from a key press include that frame.

**The view is fixed** at 16:9, whatever window the run has, so positions on screen repeat too.

`python Tools/playtest.py test` checks every scenario file is well formed without playing any,
and lists every problem in a file at once.

### Playing a whole fight

Scripted presses prove that a rule works. They do not show how a fight plays. The `play/` scenarios do:
a bot fights through the keyboard, seeing the game 0.2 s late, tapping at a human pace and mistiming
some blocks. `brawler` runs in and punches, `careful` backs off, blocks and heals, and `mobile` also
jumps in, chains air attacks and dives. The same `seed` plays the same fight.

After a change to the fight, run `play/*`, then read the timeline and look through `film/` before
showing it to anyone. `ren.free` says whether Ren would answer a new input at that moment, so long
stretches of `false` are where he feels stiff. `ren.reaction` and `enforcer.1.reaction` say which hit
reaction is showing. A bot finds stiffness, dead time and unfair hits. It cannot say whether the fight
is fun, so that stays with Guilherme.

### What makes a good scenario

- One behaviour per scenario, named for what it proves. The `about` line is what the report shows.
- Wait for state with `until`, not for time with `wait`. Waiting for time breaks when timing changes.
- Check what the player would notice: where Ren ends up, which moves played, how long it took.
- Keep tuned numbers out of behaviour scenarios. Those belong in `feel/`. See below.
- Take a `shot` at each moment worth seeing, and look at it.

## Making the game observable

A scenario can only check what the game reports. Game code reports through
`ThreadsOfVengeance.Core.Telemetry`, which costs nothing when no playtest is listening:

```csharp
private void OnEnable()
{
    Telemetry.Number("ren.x", () => transform.position.x);
    Telemetry.Text("ren.move", () => Current.ToString());
    Telemetry.Flag("ren.slowmo", () => SlowMotion);
}

private void OnDisable() => Telemetry.Forget("ren.");

// Something that happens in an instant, which a reading could miss:
Telemetry.Emit("fx.freeze");
```

Every new gameplay component reports the state a player would notice (position, current move,
health, grounded) and emits its instants (hit landed, damage taken, checkpoint reached, door opened).
Names are `owner.what`, lower case. Several of one thing take a number: `enforcer.3.hp`.
If a scenario needs a reading that does not exist, add it to the component in the same change.

Readings so far:

| Name | Kind | Meaning |
|---|---|---|
| `ren.move` | text | Current move: `Idle`, `Run`, `Jab`, `Rise`, `Fall`, `Land`, `Cross`, `Kick`, `AirAttack`, `Block`, `Stagger`, `Death`, `TeleportOut`, `TeleportIn`, `Freeze`, `Strike`, `Heal`. |
| `ren.frame` | number | Frame of the current move's animation, from 0. |
| `ren.x` | number | Horizontal position in world units. |
| `ren.height` | number | Height above the floor Ren started on. |
| `ren.facing` | number | `1` facing right, `-1` facing left. |
| `ren.slowmo`, `ren.guide` | flag | Preview tools: half speed, control guide shown. |
| `fx.frozen` | flag | Time Freeze is holding the room. |
| `fx.snap`, `fx.freeze`, `fx.strike` | event | The teleport thread, the freeze clock, the strike shockwave fired. |

The greybox fight (`AbandonedSector_Greybox.unity`) reports the `ren.` readings above, apart from the
preview tools, and these:

| Name | Kind | Meaning |
|---|---|---|
| `ren.hp`, `ren.reserve` | number | Health, and the reserve that hits fill and healing spends. |
| `ren.grounded` | flag | Ren is standing on something. |
| `ren.block` | text | The timed block: `None`, `Waiting` for a press, `Guarding`, `Missed`. |
| `ren.prompt` | text | The key the block asks for, or `none`. |
| `ren.blockwindow` | flag | A press would count now. |
| `ren.counter` | flag | The next attack is boosted. |
| `ren.jump`, `ren.hit`, `ren.hurt`, `ren.blocked`, `ren.heal`, `ren.died` | event | What it says, at the moment it happens. |
| `enforcer.1.move` | text | `Idle`, `Walk`, `Jab1`, `Jab2`, `Windup`, `Swing`, `Stagger`, `Death`. |
| `enforcer.1.hp`, `.x`, `.facing`, `.frame`, `.distance` | number | Health, position, and how far away Ren is. |
| `enforcer.1.warning`, `.hurt`, `.defeated` | event | The heavy swing's warning starts, he is hit, he is beaten. |
| `fight.state` | text | `Fighting`, `Won`, `Lost`. |
| `fight.rewind` | event | The fight started over. |

## Feel

Whether the game feels right is Guilherme's call, made by playing. What agents do is make each
call stick. When he says how something should feel, it becomes a number in `Design/Feel/` and a
scenario in `Playtests/scenarios/feel/` that fails if the game drifts from it.
[`Design/Feel/README.md`](../Design/Feel/README.md) has the steps.

## Findings

A problem you found and did not fix goes to GitHub, so the next agent or person sees it:

```
gh issue create --label playtest --title "<what is wrong, in the player's words>" --body-file <file>
```

Say what you played (the scenario, or the steps), what you expected and where that expectation
comes from, what happened instead, and paste the failing lines from `summary.json`. Attach or
describe the screenshot if there is one. Use the label `loop` instead when the problem is in the
playtest tooling. Search open issues first, and add to an existing one rather than opening a duplicate.

## Improve the loop

The loop is part of the game's code and every agent is expected to leave it better. Whenever you
notice one of these, fix it, in the same pull request if it is small:

- A bug got past the scenarios. Add the scenario that would have caught it.
- A failure message did not tell you what was wrong. Rewrite the message.
- You needed something the game does not report. Add the reading.
- You could not express a check. Extend the checks in `Expression.cs`, with a unit test.
- A step was slow, manual, or needed knowledge that is not written here. Automate it or write it down.

The pieces, all small enough to read:

| Where | What |
|---|---|
| `Tools/playtest.py` | Finds Unity, mirrors the working tree, runs, assembles the report. |
| `Game/Assets/_Project/Tests/PlayMode/Playtest/` | Plays scenarios inside Unity: inputs, readings, checks, timeline, screenshots. |
| `Game/Assets/_Project/Tests/EditMode/` | Unit tests for the above and the scenario file check. |
| `Game/Assets/_Project/Scripts/Core/Telemetry.cs` | How the game reports readings and events. |

## Limits

- Agents play by script, not by reflex. A scenario cannot yet react to what it sees beyond `until`.
  Enemies and bosses will need helpers that play toward a goal ("attack the nearest enemy").
- Screenshots show what the main camera renders. IMGUI overlays, such as the preview's control
  guide, are not in them.
- Chance comes only from `Core.GameRandom`, which starts from the same seed each time play begins.
  Several scenarios share one run, so which key the block asks for depends on what played before:
  read it with `$ren.prompt` instead of assuming it.
- Objects that survive scene loads would leak state from one scenario into the next. There are
  none yet. When the game gets a bootstrap, give it a reset the player can call.
- Sound is not checked.
