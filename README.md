# Threads of Vengeance

A metroidvania made with Unity.

## Repository layout

```
.
├── CLAUDE.md          # instructions for Claude Code
├── .mcp.json          # MCP servers shared by the team (Unity, Blender)
├── .claude/skills/    # project skills for Claude Code
├── Design/            # GDD, concepts, decisions, references
├── ArtSource/         # .blend / .psd / .aseprite / raw audio sources
├── Tools/             # helper scripts, not shipped
└── Game/              # Unity project (created in Unity Hub, see below)
```

## First-time setup

1. **Git LFS:** install it, then run `git lfs install` once.
2. **Unity:** install Unity 6 LTS via Unity Hub. Create a new project with the
   **Universal 2D** template, location = this repo folder, project name = `Game`.
   (Unity Hub creates `Game/`; it must not exist beforehand.)
3. **Smart merge for scenes/prefabs** (optional but recommended), in `.git/config`:
   ```
   [merge "unityyamlmerge"]
       name = Unity SmartMerge
       driver = "<path-to-Unity>/Editor/Data/Tools/UnityYAMLMerge" merge -p %O %B %A %A
   ```
4. In Unity: **Edit → Project Settings → Editor**, check *Version Control: Visible Meta Files*
   and *Asset Serialization: Force Text* (both are defaults in Unity 6).

## Claude Code setup

Install [Claude Code](https://docs.claude.com/en/docs/claude-code) and run `claude` in the repo
root. It reads `CLAUDE.md` automatically and asks once to approve the servers in `.mcp.json`.

Both MCP servers need **Python 3.10+** and **[uv](https://docs.astral.sh/uv/)** installed.

### Unity MCP — [MCP for Unity](https://github.com/CoplayDev/unity-mcp) (MIT)

1. Unity → **Window → Package Manager → + → Add package from git URL**:
   `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main`
2. Open its window (**Window → MCP for Unity**) and start the server. It listens on
   `http://localhost:8080/mcp`, which is what `.mcp.json` points to.
3. In Claude Code, `/mcp` should show `unity` as connected while Unity is open.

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

Other helpful built-ins: `/init` (refresh CLAUDE.md later), `/code-review`, `/security-review`.
