# Area: Island 1 — Courage (Milestone 1 Vertical Slice)

- **Type:** area
- **Status:** Accepted
- **Pillars served:** Kinetic Space-Time Combat, Contrasting Rift-Warped Worlds, Personal Vengeance, Layered Truth

## One-liner
A ~15-minute vertical slice spanning Ren's burning mountain village prologue, the sprawling **Abandoned Sector of Courage** (where Tokage secretly tests Ren), the neon **City of Courage** guided by Tokage, and a rooftop showdown with **Rui**.

## How it plays
The Milestone 1 slice plays as **Ren-only** (Tokage joins the playable crew immediately afterward) and follows 4 distinct beats with clear pacing shifts between quiet exploration, intense combat, and active dialogue:

1. **Prologue — The Original Mountain Village (~1–2 min, illustrated cutscene, see [0008](../Decisions/0008-prologue-illustrated-cutscene.md)):**
   - Nighttime fire engulfing the traditional rural village ringed by mountains (Aethel's original village).
   - Ren tries to free **Daichi** from beneath a burning log; Daichi pushes him clear (inflicting Ren's right-neck burn scar) and dies.
   - Ren overhears two culprits state that the six island leaders ordered the rural villages purged to expand each island's central megacity for inter-island trade.
   - Knocked back into an outer field, a **Rift** manifests behind Ren; contact knocks him unconscious.
2. **Zone 1 — Abandoned Sector of Courage (Large Opening Area, ~5–6 min):**
   - Ren wakes up alone in a quiet, crumbling, rain-stained industrial/traditional fringe of Courage (carried here by Tokage).
   - **First Stabilized Rift checkpoint** (teaches save + canonical time-rewind death respawn).
   - **Combat onboarding:** Encounters **Street Enforcers** (unarmed punches/kicks, thread-tagging on punch, secondary healing bar, and reactive random-button Block).
   - **Rift #1 (`Thread Teleport`):** Blocked by a collapsed overpass/chasm; Ren merges with a Rift to master mouse-aimed **Thread Teleport** (i-frames + faster next attacks), crosses the gap, and unlocks a shortcut back.
   - **Sector Climax (Tokage's Test):** Commanding Rui's lower enforcers as Rui's ward, **Tokage** secretly dispatches waves of **Street Enforcers** and **Heavy Riot Troopers** to test Ren's strength.
   - **Meeting Tokage:** Only after completing the Abandoned Sector does Tokage step out from the shadows. Impressed by Ren's strength, he moves in the shadows as **Ren's guide** into the City of Courage (hiding that he knows Rui is a good person and intends to let Ren pass).
3. **Zone 2 — Neon City of Courage / Security District (~4–5 min):**
   - Contrast shift into towering Japanese-cyberpunk neon streets (traditional hand-painted multi-layer parallax + heavy directional rain-streaked neon lighting) with Tokage guiding from cover/rooftops via short active dialogue exchanges.
   - Introduces **Elevated Marksmen / Drones** across gaps (rewarding mouse-aim Thread Teleport + aerial/fast follow-up combos).
   - **Rift #2 (`Brief Time Freeze`):** Security corridor with high-speed laser pulses / crushing machinery and Heavy Riot Troopers. Ren merges with a second Rift to unlock **Brief Time Freeze**, freezes a rapid barrier/crusher gate, and reaches the elevator/ascent to Rui's tower. *(Second Stabilized Rift checkpoint right before Rui.)*
4. **Climax — Rui's Rooftop Arena (~3–4 min):**
   - Boss fight against **Rui** (see [boss-rui.md](boss-rui.md)). Ren awakens **Thread Connection Strike** mid-fight; Rui fakes his death and slips away.
   - **Milestone 1 Outro:** Tokage steps forward and officially joins Ren's crew, unlocking **Ren ↔ Tokage** character switching for Milestone 2 and opening the **Large Rift Gate** leading to **Island 2 (Hatred)**.

## Metroidvania fit
- **Gates / unlocks:**
  - **Thread Teleport** (Rift #1) gates wide broken overpasses, vertical neon rooftops, and locked chain-link security barriers with visible thread anchors behind them.
  - **Brief Time Freeze** (Rift #2) gates high-speed cyberpunk laser pulses, rapid crushers, and timed security shutters.
  - **Thread Connection Strike** (awakened mid-Rui) gates distant thread-linked switches and armored shutters for immediate post-boss exit / backtracking hooks.
- **First encountered:** Opens the game (`Island 1: Courage`).
- **Effect on backtracking:** Visible inert high-tier threads, locked alleys, and the sealed path back toward **Aethel's original mountain village & giant cave** tease later returns—setting up both discovering Rui's true final stand against Ryu and unlocking Aethel after Chapter 5's blackened world shift.

## Art & audio notes
- **Visual pipeline (URP 2D):** Lush hand-painted 2D living-illustration aesthetic—traditional multi-layer painted parallax backgrounds with painterly textures and heavy directional URP 2D lighting/bloom behind `512×512` painterly NPR Blender 3D-to-2D character sprites (with `_n.png` normal maps for dynamic directional lighting); hand-painted 2D illustrated character portraits for dialogue with Tokage and Rui. See [0005](../Decisions/0005-painterly-living-illustration-art-direction.md).
- **Palette progression:** Fiery amber/ash (burning village) → muted wet slate, rusted steel, and flickering dead neon (Abandoned Sector) → vibrant cyan/magenta Japanese cyberpunk rain & signage (City of Courage) → dramatic storm-lit neon dojo skyline (Rui's tower).
- **Audio:** Crackling embers & sudden silence at the first Rift; sparse ambient rain & distant city hum in the Abandoned Sector (*Hollow Knight* mood); driving cyberpunk synth/percussion escalating in combat (*Ultrakill* energy).

## Open questions
- **Room camera style (implementation tuning):** Proposal is smooth Cinemachine confiner scrolling per room/sector with crisp transitions between major Courage sub-zones—verify feel in Unity greybox.

## Implementation notes (optional)
- Target Unity scenes under `Game/Assets/_Project/Scenes/`: `Prologue_Village`, `Courage_AbandonedSector`, `Courage_NeonDistrict`, `Courage_RuiArena` (or additive room scenes managed by `World/` transition triggers).
- Core world prefabs: `StabilizedRiftCheckpoint`, `AbilityRiftShrine`, `ThreadAnchor`, `TimeFreezableHazard`, `EnemyEncounterTrigger` (for Tokage's test).
