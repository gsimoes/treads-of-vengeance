# Threads of Vengeance

A metroidvania built in Unity. This file is the standing brief for Claude Code
in this repo. Keep it short and current: if a rule here is wrong, fix it here.

## Where things live

| Path | What it is |
|---|---|
| `Game/` | The Unity project (open this folder in Unity Hub). |
| `Game/Assets/_Project/` | All of **our** game content. Third-party packages stay outside it. |
| `Design/` | Game design: GDD, concepts, decisions, references. Markdown first. |
| `ArtSource/` | Source art that Unity does not import directly (`.blend`, `.psd`, `.aseprite`, raw audio). Exports go into `Game/Assets/_Project/Art` or `Audio`. |
| `Tools/` | Scripts and editor utilities that are not part of the game build. |

Inside `Game/Assets/_Project/`:

```
_Project/
  Scripts/
    Core/          # bootstrapping, services, save system, input wrapper
    Player/        # controller, abilities, health
    Abilities/     # unlockable movement/combat abilities (dash, wall jump...)
    Enemies/
    World/         # rooms, doors, transitions, ability gates, checkpoints
    UI/
    Editor/        # editor-only tools (own asmdef, Editor platform only)
  Art/  Audio/  Animations/  Prefabs/  Scenes/  ScriptableObjects/  Settings/
  Tests/
    EditMode/  PlayMode/
```

## Unity conventions

- Unity 6 (`6000.6.0f1`), 2D URP, new Input System. Don't add packages without saying why.
- One `MonoBehaviour` per file; file name = class name. Namespace `ThreadsOfVengeance.<Folder>`.
- Put tunable numbers (speeds, jump heights, timings) in `ScriptableObject` configs or
  `[SerializeField]` fields, never hard-coded constants.
- Prefer composition: small components (`PlayerMovement`, `PlayerJump`, `PlayerDash`)
  over one giant controller.
- Physics and movement in `FixedUpdate`; read input in `Update`.
- Every script and asset has a `.meta` file. Always commit them together, and never
  hand-edit GUIDs.
- Do not edit `.unity`, `.prefab` or `.asset` YAML by hand unless the change is trivial
  and you have said so. Use the Unity MCP (or ask Guilherme) for scene/prefab changes.
- Never touch `Game/Library`, `Temp`, `Logs`, `UserSettings` (generated, ignored).

## Design workflow

- New ideas start as a concept in `Design/Concepts/` using `_TEMPLATE.md`
  (the `design-concept` skill does this).
- When a concept is accepted, record it in `Design/Decisions/` (one short file per decision,
  numbered `0001-...md`) and update `Design/GDD.md`.
- Code should trace back to the GDD: if you implement something the GDD does not describe,
  add it to the GDD in the same change.

## Tools available (see README for setup)

- **Unity MCP** (`unity` in `.mcp.json`): read console errors, inspect/edit scenes,
  create GameObjects, run tests in the editor. Requires Unity open with MCP for Unity running.
- **Blender MCP** (`blender`): build or tweak models/scenes in a running Blender.
  Runs in safe mode. Save the `.blend` before asking it to run code.
- If an MCP server is not connected, say so and continue with file edits; don't guess
  editor state.

## Working rules

- Small, focused PRs. Branch names: `feature/...`, `fix/...`, `design/...`.
- After C# changes, check the Unity console (via MCP) for compile errors before calling it done.
- Write EditMode/PlayMode tests for logic that isn't pure feel (inventory, save data,
  ability unlocks). Movement feel is verified by playing.
- Binary assets go through Git LFS (`.gitattributes`). Don't commit binaries that aren't covered.
