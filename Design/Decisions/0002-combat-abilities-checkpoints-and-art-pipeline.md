# 0002 Combat loop, starter Thread kit, checkpoints, and art pipeline
Date: 2026-12-18
Decision: Locked Milestone 1 combat mechanics, ability economy, checkpoint lore, and visual pipeline within Unity URP 2D.
- **Combat & Controls:** Mouse-aimed targeting/teleportation; fast unarmed punches and kicks (punching tags enemies with threads); reactive random-button Timed Block/Parry that boosts next-attack damage; main HP bar + damage-filled secondary bar (upgradable max) used to heal main HP.
- **Milestone 1 Thread Progression & Costs:** `Thread Teleport` (1st unlock, cooldown, grants i-frames + faster next attacks) → `Brief Time Freeze` (2nd unlock, cooldown) → `Thread Connection Strike` (awakened mid-Rui fight, spends secondary damage-filled bar like *Vengeful Spirit*). Playable crew switching (`Tokage` → `Kards` → `Kageto` → `Mokin`) unlocks after Milestone 1.
- **Checkpoints:** **Stabilized Rifts** throughout each island—dying canonically pulls Ren back in time to the last stabilized Rift.
- **Art Pipeline (URP 2D):** **Blender 3D-to-2D rendered stylized/pixelated character sprite sheets** (*Dead Cells*-style, with optional normal maps for 2D lighting) over **2.5D multi-layer parallax backgrounds** (Blender-rendered/layered depth planes + URP 2D neon lighting/bloom), paired with **2D illustrated character portraits** for active conversations and boss rivalries. *(Art style & resolution superseded by [0005](0005-painterly-living-illustration-art-direction.md): lush hand-painted 2D living-illustration aesthetic at `512×512` @ `256 PPU` with required normal maps and traditional painted parallax.)*
Why: Keeps Milestone 1 Ren-only and tightly scoped while validating the core *Ultrakill* × *Hollow Knight* combat loop; leverages Blender MCP for repeatable martial-arts animation across 5 playable crew members and 6 humanoid bosses without fighting Unity's URP 2D renderer; ties save/respawn directly into space-time Rift mythology. Rejected putting playable Tokage switching inside M1 (deferred to M2) and rejected full 3D URP backgrounds in favor of URP 2D multi-layer 2.5D parallax.
Concepts:
- [ability-thread-manipulation.md](../Concepts/ability-thread-manipulation.md)
- [story-world-and-premise.md](../Concepts/story-world-and-premise.md)
- [story-characters.md](../Concepts/story-characters.md)
