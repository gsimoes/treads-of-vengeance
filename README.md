# Threads of Vengeance

A metroidvania made with Unity.

## Repository layout

```
.
├── AGENTS.md          # the brief every coding agent reads (CLAUDE.md imports it)
├── .mcp.json          # MCP servers for Claude Code (Unity, Blender)
├── .claude/skills/    # project skills for Claude Code
├── .agents/           # the same skills, plus plugins, for Codex and Antigravity
├── .codex/            # Codex project config
├── Design/            # GDD, concepts, decisions, references, feel targets
├── Playtests/         # scripted playthroughs and how the agent loop works
├── ArtSource/         # .blend / .psd / .aseprite / raw audio sources
├── Tools/             # helper scripts, not shipped
└── Game/              # Unity project (open in Unity Hub)
```

## First-time setup

1. **Git LFS:** install it, then run `git lfs install` once.
2. **Unity:** install Unity **`6000.6.0f1`** via Unity Hub and open `Game/` (already initialized with Universal 2D / URP 2D).
3. **Smart merge for scenes/prefabs** (optional but recommended), in `.git/config`:
   ```
   [merge "unityyamlmerge"]
       name = Unity SmartMerge
       driver = "<path-to-Unity>/Editor/Data/Tools/UnityYAMLMerge" merge -p %O %B %A %A
   ```
4. In Unity: **Edit → Project Settings → Editor**, check *Version Control: Visible Meta Files*
   and *Asset Serialization: Force Text* (both are defaults in Unity 6).

## Playing the game without a person

Agents (and you) can play the game headless and get a report:

```
python Tools/playtest.py run      # play every scenario
python Tools/playtest.py check    # unit tests and scenarios; run before a pull request
```

It needs Python 3.9+ and the Unity version above, and no MCP server. It works with the editor
open or closed, and with any agent. [`Playtests/README.md`](Playtests/README.md) explains the loop, the report, and how to
write a scenario. [`Design/Feel/`](Design/Feel/README.md) explains how feel feedback is recorded
so later work stays consistent with it.

## Agent setup

Every agent reads the same brief, [`AGENTS.md`](AGENTS.md). Codex and Antigravity read it
directly; Claude Code reads `CLAUDE.md`, which imports it. Skills are kept identical in
`.claude/skills/` (Claude Code) and `.agents/skills/` (Codex, Antigravity).

| Agent | Brief | Skills | Unity MCP | Blender MCP |
|---|---|---|---|---|
| Claude Code | `CLAUDE.md` → `AGENTS.md` | `.claude/skills/` | `unity` in `.mcp.json` | `blender` in `.mcp.json` |
| Codex | `AGENTS.md` | `.agents/skills/` | `unityMCP`, added to your user config by the MCP for Unity window | `blender` in `.codex/config.toml` |
| Antigravity | `AGENTS.md` | `.agents/skills/` | `unityMCP`, added to your user config by the MCP for Unity window | `.agents/plugins/blender-mcp/` |

The playtest command needs no MCP server. The Unity MCP is for scene and prefab work in the open editor.

### Running an agent unattended

The playtest command starts Unity, and Unity cannot work inside an agent's terminal sandbox: it
has to reach its licensing service. Each agent gets out of its sandbox differently. Both of these
were run on Windows with the task *"Playtest the game and fix what the run turns up"*, and both
found and fixed two planted bugs without being told what was wrong:

| Agent | Command | What happens |
|---|---|---|
| Codex 0.179 | `codex exec --approve-for-me "<task>"` | Commands that must leave the sandbox go through Codex's automatic review. On a machine where the Windows *Secondary Logon* service is disabled, Codex's sandbox cannot start at all, and without this flag no command runs. |
| Antigravity 1.6 | `agy --mode auto -p "<task>"` | `auto` mode runs commands in a sandbox. The first playtest run reports `BLOCKED` after about a minute; the agent then runs it again outside the sandbox. |

In an interactive session the agent asks you before leaving its sandbox. Allow it for
`python Tools/playtest.py`.

### Claude Code

Install [Claude Code](https://docs.claude.com/en/docs/claude-code) and run `claude` in the repo
root. It reads `CLAUDE.md` automatically and asks once to approve the servers in `.mcp.json`.

Both MCP servers need **Python 3.10+** and **[uv](https://docs.astral.sh/uv/)** installed.

### Unity MCP — [MCP for Unity](https://github.com/CoplayDev/unity-mcp) (MIT)

1. The package (`com.coplaydev.unity-mcp`) is already installed in `Game/Packages/manifest.json`.
2. Open its window (**Window → MCP for Unity**) and start the server. It listens on
   `http://localhost:8080/mcp`, which is what `.mcp.json` points to.
3. In Claude Code, `/mcp` should show `unity` as connected while Unity is open.
4. For Codex and Antigravity, use the window's client setup once. It adds the same server to
   each agent's user config under the name `unityMCP`.

Alternative: Unity's official MCP (`com.unity.ai.assistant`, Unity 6+, part of Unity AI,
still pre-release). Its relay path is machine-specific, so configure it in your user
config rather than `.mcp.json`.
[Docs](https://docs.unity3d.com/Packages/com.unity.ai.assistant@2.6/manual/integration/unity-mcp-get-started.html)

### Blender MCP — [mcp-for-blender](https://github.com/ahujasid/blender-mcp)

Useful for 3D props, 2.5D backgrounds, or rendering sprite sheets from 3D models.

1. `uvx mcp-for-blender install-addon`
2. Blender → **Edit → Preferences → Add-ons**, enable *MCP for Blender*.
3. In the 3D viewport press **N**, open the *MCP for Blender* tab, click **Start MCP Server**.

`.mcp.json` runs it with `BLENDER_MCP_SAFE_MODE=1` (blocks file/network/process access from
generated scripts) and telemetry off. The addon's socket has no authentication, so keep it on
localhost.

### Project skills

- `design-concept`: drafts a new concept doc in `Design/Concepts/` from a rough idea.
  Try: *"make a design concept for a grappling hook ability"*.
- `visual-concept`: manages versioned visual concepts (`v01`, `v02`, `LOG.md`, `approved/`) under `Design/References/`.
- `playtest`: plays the game headless, reads the run, and fixes what it shows.
  Try: *"playtest the game and fix what you find"*.
- `feel-feedback`: turns feedback on how the game feels into a recorded target and a check.
  Try: *"the jump feels floaty"*.

Other helpful built-ins: `/init` (refresh CLAUDE.md later), `/code-review`, `/security-review`.
