# References

Versioned visual concepts, character sheets, portraits, and moodboards—one folder per subject (`<type>-<slug>/`). Images are stored with Git LFS (`.gitattributes`).

## Folder Convention
Each visual concept folder contains:
- `LOG.md` — version history (`v01`, `v02`, …), intent, review feedback, and decision verdicts.
- `iterations/` — numbered explorations (never overwritten; keep only meaningful versions).
- `approved/` — locked canonical reference(s) used for Blender modeling, sprite rendering, and 2D dialogue portraits.

Workflow managed by the `visual-concept` skill (`.agents/skills/visual-concept/SKILL.md` and `.claude/skills/visual-concept/SKILL.md`).

## Index

| Concept | Subject | Latest | Status | Approved Ref |
|---|---|---|---|---|
| [character-ren](character-ren/LOG.md) | Protagonist — Ren | `v04` | **Approved** | [ren-turnaround.jpg](character-ren/approved/ren-turnaround.jpg) |
| [character-tokage](character-tokage/LOG.md) | Playable Partner — Tokage | `v05` | **Approved** | [tokage-turnaround.jpg](character-tokage/approved/tokage-turnaround.jpg) |
| [boss-rui](boss-rui/LOG.md) | Island 1 Boss — Rui (Courage) | `v04` | **Approved** | [rui-turnaround.jpg](boss-rui/approved/rui-turnaround.jpg) |
| [character-daichi](character-daichi/LOG.md) | Prologue / Ren's Father — Daichi | `v05` | **Approved** | [daichi-turnaround.png](character-daichi/approved/daichi-turnaround.png) |
| [enemy-street-enforcer](enemy-street-enforcer/LOG.md) | Courage — Street Enforcer | [`v02`](enemy-street-enforcer/iterations/v02-hostile-glare.png) | Exploring | — |
