# Game Design Document — Threads of Vengeance

> Living document. Short answers now, detail later. Items marked **TBD** are open.

## Pitch
Play as **Ren**, a stoic young descendant of an ancient rift-god hunting the leaders of six contrasting islands after they burn his rural village and kill his father to expand each island's central megacity. Awaken the power to see invisible space-time threads and turn them into physical objects—blending fast, aggressive unarmed martial arts and time/space manipulation across an atmospheric, interconnected world.

## Pillars
Three things every feature should serve. *(proposals — confirm or refine)*
1. **Kinetic Space-Time Combat** — Fast, aggressive martial arts paired with freezing time and snapping across physicalized threads (*Ultrakill* momentum × *Hollow Knight* crispness).
2. **Contrasting Rift-Warped Worlds** — Six distinct islands (Japanese cyberpunk outskirts & core, radioactive desert, gothic castle, floating city, and a normal city hiding an underground gang) linked by one coherent space-time mythology.
3. **Personal Vengeance, Layered Truth** — Active rivalries and morally varied island leaders hiding a deeper bloodline conflict and a secret true ending.

## Core loop
Explore → find obstacle → awaken/master a Thread ability → return → open new path → clash with rivals & Island Leaders → repeat.

## Player
- **Lead Character:** Ren (18–20), stoic, quiet, fierce sense of justice, right-neck burn scar.
- **Playable Crew (Mid-Combat Switching):** Unlocks **after Milestone 1** (following Rui's defeat). Allies join across chapters to help Ren hunt the Island Leaders—starting with **Tokage** (post-Chapter 1; extractable heatproof scales), followed by **Kards** (Chapter 2), **Kageto** (Chapter 3), and **Mokin** (Chapter 4), before meeting **Suta** in Chapter 5.
- **Base moveset (Ren):** run, jump (variable height, coyote time, jump buffer), **unarmed melee (punches and kicks)**, **jump attacks** (flying kick, a second press for a heel drop, down + attack for a dive that bounces off its target), **reactive Timed Block/Parry** (press a prompted random button at the right timing to block and empower the next attack).
- **Abilities (gates):** Mouse-aimed physicalization of space-time threads—in **Milestone 1**, Ren unlocks **Thread Teleport** (1st; cooldown; ambient anchors + punch-tagged enemies, i-frames + faster follow-up attacks), **brief Time Freeze** (2nd; cooldown), and awakens **Thread Connection Strike** mid-boss against Rui (spends secondary reserve bar; shockwave traveling through threads like *Vengeful Spirit*). See [ability-thread-manipulation.md](Concepts/ability-thread-manipulation.md).
- **Health / resources:** **Main HP bar** + **secondary reserve bar** filled by landing attacks/dealing damage (spent to heal main HP or cast **Thread Connection Strike**; max capacity expandable via upgrades).

## World
- **Visual perspective & art pipeline (URP 2D):** **Lush, hand-painted 2D living-illustration aesthetic**—**Blender 3D-to-2D painterly NPR character sprite sheets** (`512×512` @ `256 PPU`, Ren at `24 fps` across 17 Actions, smooth anti-aliased `Bilinear`, facing-right `flipX`, paired linear tangent-space `_n.png` normal maps, shared `sprite_render_rig.blend` + `Tools/render_sprites.py` CLI export) over **traditional hand-painted multi-layer parallax environments** with painterly textures and **heavy directional URP 2D lighting**, paired with **hand-painted 2D illustrated character portraits** for active conversations and boss rivalries. See [art-sprite-pipeline.md](Concepts/art-sprite-pipeline.md), [0004](Decisions/0004-blender-sprite-pipeline.md), [0005](Decisions/0005-painterly-living-illustration-art-direction.md), and [0006](Decisions/0006-ren-animation-and-thread-effects.md).
- **Aesthetic anchor:** Japanese cyberpunk city & rural outskirts bookending contrasting biomes.
- **Six Main Islands** *(named after each leader's pre-fight feeling)*:
  1. **Courage** — Japanese cyberpunk city + rural villages (Leader: **Rui**)
  2. **Hatred** — Radioactive desert (Leader: **Taika**)
  3. **Desire** — Gothic castle (Leader: **Chiyo**)
  4. **Virtue** — Floating city (Leader: **Arashi**)
  5. **Spite** — Normal city + underground gang (Leader: **Koji**; encounter **Suta**)
  6. **Thrill** — Japanese cyberpunk (Ruler: **Suta**; Standard Final Boss: **Ryu**)
  - *Secret Final Boss:* **Aethel** (unlocked via specific criteria, *Hollow Knight* Radiance-style).
- **Inter-island travel:** **Large Rift Gates** connect the six islands (starting with the Large Rift Gate behind Rui's tower on Courage leading to Island 2: Hatred).
- **Map and save points:** **Stabilized Rifts** throughout each island act as checkpoints—dying canonically pulls Ren back to that point in time. *(Map/minimap details TBD.)*

## Combat
- **Inspirations:** *Ultrakill* (kinetic aggression, style, momentum) and *Hollow Knight* (tight spacing, readable tells, intense boss encounters).
- **Early feel:** Mouse-aimed, aggressive unarmed martial arts with **no passive enemy contact damage** (only active attacks hurt)—punch to tag enemies with threads, **Thread Teleport** with i-frames into faster follow-up combos, land **reactive random-button Blocks** for empowered counters, and unleash **Thread Connection Strike** shockwaves through threads. Expands post-M1 into **mid-fight character switching** as allies (**Tokage**, **Kards**, **Kageto**, **Mokin**) join Ren's crew.
- **Boss philosophy:** Distinct Rift+DNA abilities per Island Leader (harm escalation—briefly leaking through Rui's restraint during big M1 combos—gas transmutation, self-blood manipulation, solid wind, battlefield chains, space-time mastery).

## Story & tone
- **Threads:** Literal string-theory threads of space and time that Ren can see and turn into physical objects on contact.
- **Premise & Lore:** Long ago, a curious villager merged with a giant mountain rift to become **Aethel**, scattering rifts that merge with DNA to grant abilities. Ren (descendant of Aethel's immortal heir **Suta**) hunts the six Island Leaders after they burn his village and kill his father **Daichi**.
- **Delivery:** Active conversations and recurring rivalries alongside quiet exploration and intense boss encounters.
- **Full docs:** [story-world-and-premise.md](Concepts/story-world-and-premise.md), [story-characters.md](Concepts/story-characters.md), [story-m1-dialogue.md](Concepts/story-m1-dialogue.md), [art-sprite-pipeline.md](Concepts/art-sprite-pipeline.md), [0001](Decisions/0001-core-story-world-and-cast.md), [0002](Decisions/0002-combat-abilities-checkpoints-and-art-pipeline.md), [0003](Decisions/0003-milestone-1-courage.md), [0004](Decisions/0004-blender-sprite-pipeline.md), [0005](Decisions/0005-painterly-living-illustration-art-direction.md), [0006](Decisions/0006-ren-animation-and-thread-effects.md), [0007](Decisions/0007-milestone-1-dialogue.md), [story-prologue-storyboard.md](Concepts/story-prologue-storyboard.md), [0008](Decisions/0008-prologue-illustrated-cutscene.md).

## Scope target
- **First milestone (Accepted — see [0003-milestone-1-courage.md](Decisions/0003-milestone-1-courage.md)):** Island 1 (**Courage** — Ren-only playable slice: burning village prologue as an illustrated cutscene ([0008](Decisions/0008-prologue-illustrated-cutscene.md)) → large Abandoned Sector with Tokage's enforcer test → **Thread Teleport** & **brief Time Freeze** → **Stabilized Rift** checkpoints → boss fight with cold, mocking **Rui** holding back with Harm Escalation leaks, ~45% HP **Thread Connection Strike** awakening, Rui faking his death → **Large Rift Gate** to Island 2), ~15 min of play. **Tokage** switching unlocks immediately after Milestone 1. See [area-courage-m1.md](Concepts/area-courage-m1.md), [enemy-courage-enforcers.md](Concepts/enemy-courage-enforcers.md), [boss-rui.md](Concepts/boss-rui.md), and [story-m1-dialogue.md](Concepts/story-m1-dialogue.md).
