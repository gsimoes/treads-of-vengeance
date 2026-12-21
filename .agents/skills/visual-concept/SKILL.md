---
name: visual-concept
description: >-
  Manage versioned visual concepts (characters, portraits, enemies, bosses, areas,
  moodboards) under Design/References/. Use when creating, evolving, reviewing,
  comparing, or approving concept art and visual references.
---

# Visual Concept Versioning Workflow

Use this skill whenever creating, iterating on, reviewing, or approving visual concepts for *Threads of Vengeance*.

## Folder Structure

All visual concepts live under `Design/References/<concept-slug>/`:

```text
Design/References/
├── README.md                        # Master index of all visual concepts
└── <concept-slug>/                  # e.g. character-ren, character-tokage, boss-rui, area-courage
    ├── LOG.md                       # Version history, intent, feedback, and verdicts
    ├── iterations/                  # Numbered explorations (NEVER overwrite prior versions)
    │   ├── v01-<short-tag>.jpg
    │   └── v02-<short-tag>.png
    └── approved/                    # Locked canonical reference(s) for Blender & Unity UI
        └── <concept-slug>-sheet.png
```

Naming conventions for `<concept-slug>`:
- `character-<name>` (playable crew & NPCs, e.g. `character-ren`, `character-tokage`)
- `boss-<name>` (e.g. `boss-rui`)
- `enemy-<name>` (e.g. `enemy-courage-enforcers`)
- `area-<name>` (e.g. `area-courage`)
- `ability-<name>` (e.g. `ability-threads`)

## Step-by-Step Procedure

### 1. Check Existing Context First
1. Read `Design/References/README.md` and `Design/References/<concept-slug>/LOG.md` (if it exists) to see the latest version number (`vXX`) and prior feedback.
2. Read the matching design doc in `Design/Concepts/` (e.g., `story-characters.md`, `boss-rui.md`, `area-courage-m1.md`) so visual details stay faithful to canon (scars, outfits, palettes, abilities, biome mood).

### 2. Saving a New Iteration (`vXX`)
1. **Never overwrite** an existing file in `iterations/`. Always increment to the next two-digit version (`v01`, `v02`, `v03`, …) with a short kebab-case descriptor (e.g., `v02-faithful-polished.png`).
2. **Keep Git LFS lean:** Only save meaningful versions worth comparing or preserving (user sketches, intentional evolutions, palette/silhouette studies). Discard broken or glitched raw outputs without committing them.
3. Verify the image extension (`.png`, `.jpg`, `.jpeg`) is tracked by Git LFS in `.gitattributes`.
4. Append a new entry to `Design/References/<concept-slug>/LOG.md` with:
   - **Version & filename** (relative markdown link)
   - **Date** (`YYYY-MM-DD`)
   - **Source / Base:** e.g. `Hand-drawn by Matheus` or `Evolved from v01`
   - **Intent / Changes:** What this iteration tests or refines
   - **Notes / Feedback:** What works, what to adjust next
   - **Status:** `Exploring` | `Superseded` | `Rejected` | `Approved`
5. Ensure the concept has an up-to-date row in `Design/References/README.md`.

### 3. Presenting Iterations for Review
- When presenting new iterations to the user, show them clearly (embedding copies in a visual review artifact if helpful for side-by-side comparison, plus clickable `file://` links to the repo files) and highlight concrete differences so feedback is fast and specific.

### 4. Approving & Promoting a Version
When the user approves a visual concept:
1. Copy the winning image(s) into `Design/References/<concept-slug>/approved/` using clean canonical filenames (e.g., `ren-concept-sheet.png`, `ren-portrait.png`).
2. Update `LOG.md`: mark the winning version `Approved`, mark earlier drafts `Superseded` or `Rejected` with a one-line *why*, and record the final locked palette/silhouette notes for Blender & 2D portrait production.
3. Update `Design/References/README.md` status to `Approved` with the link to `approved/`.
4. Link `../References/<concept-slug>/approved/` in the `Art & audio notes` section of the matching `Design/Concepts/*.md` doc.
5. For major art-direction locks (e.g., locking a main protagonist's visual identity or an island's full palette/look), log a short decision record in `Design/Decisions/` if warranted—keep minor visual tweaks inside `LOG.md` to avoid cluttering `Design/Decisions/`.

### 5. Do Not Touch `Game/`
- Concept art lives strictly under `Design/References/`. Production Blender rigs go in `ArtSource/Blender/`, and exported game sprites/portraits go into `Game/Assets/_Project/Art/` once approved.
