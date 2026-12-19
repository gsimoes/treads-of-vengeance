# 0004 Blender 3D-to-2D sprite sheet pipeline
Date: 2026-12-19
Decision: Locked the technical Blender-to-Unity sprite-sheet spec so all characters, bosses, and enemies share consistent framing, proportions, lighting, and export paths.
- **Resolution & Scale:** Uniform `128×128 px` square cells @ `64 PPU` (`2.0 × 2.0` Unity units; bottom-center pivot `6 px` up; Ren standing `~88–96 px`, Tokage `~80–86 px`, Rui `~96–104 px`), crisp pixelated cel-shaded look (no anti-aliasing, Unity `Point` filter, dark silhouette outline) with 2-band Eevee cel shading. Optional normal-map pass (`_n.png`) deferred post-M1.
- **Orientation & Asymmetry:** Orthographic side camera in a shared template (`ArtSource/Blender/templates/sprite_render_rig.blend`); characters face **Right (`+X`)** with a slight `10°–15°` 3/4 torso angle and mirror left via Unity `SpriteRenderer.flipX`.
- **Phased Rollout (`12 fps`):** Phase 1 builds the shared render rig + rigged `ren.blend` + 6 core clips (`idle`, `run`, `jump_rise`, `jump_fall`, `punch_1`, `kick_3`) for visual verification in Unity before animating Phase 2's remaining 11 Milestone 1 clips.
- **Safe-Mode Export:** Automated horizontal strip rendering lives in `Tools/render_sprites.py` (run via Blender CLI) so `BLENDER_MCP_SAFE_MODE=1` stays enabled. Exports go to `Game/Assets/_Project/Art/Characters/<Name>/` and `Portraits/<Name>/`.
Why: Prevents scale drift, frame clipping during high kicks/tail attacks, and wasted full-animation passes before confirming visual look in Unity; keeps Blender MCP safe mode intact while enabling fast, repeatable batch re-renders across Ren, Tokage, Rui, and all Courage Enforcers. Rejected rendering separate left/right asymmetric animation sets in M1 (2× animation cost) and rejected relying on ad-hoc manual Blender exports.
Concepts:
- [art-sprite-pipeline.md](../Concepts/art-sprite-pipeline.md)
