# Ability: Thread Manipulation (Starter Kit)

- **Type:** ability
- **Status:** Accepted
- **Pillars served:** Kinetic Space-Time Combat, Contrasting Rift-Warped Worlds *(proposals in GDD)*

## One-liner
Ren perceives invisible strings of space and time and turns them into physical objects on contact—pairing fast punches and kicks with mouse-aimed **Thread Teleport** (including enemy tagging), **Thread Connection Strike**, and **brief Time Freeze**.

## How it plays
- **Base Combat (Unarmed):** Fast close-range punches and kicks inspired by *Ultrakill* momentum and *Hollow Knight* crispness.
- **Health & Healing Loop:** Ren has a **main HP bar** and a **secondary reserve bar** filled by landing attacks and dealing damage; he spends the secondary bar to heal his main HP bar. The secondary bar's max capacity can be upgraded later.
- **Defense & Timed Block (Parry):** Alongside running, jumping, and teleport i-frames, Ren can perform a **reactive Block/Parry** by pressing a **prompted random button at the exact impact timing**—negating the hit and boosting the damage of his **next attack**.
- **Seeing, Tagging & Aiming Threads:**
  - Ambient space-time threads span rooms and arenas; additionally, **punching an enemy tags them with a thread**.
  - **Targeting & Teleportation are mouse-aimed** (*Ultrakill*-style free cursor targeting).
- **Ability 1 — Thread Teleport (First Primary Unlock — Cooldown):**
  - Aim with the mouse and snap from thread to thread (or onto a **thread-tagged enemy**).
  - Grants **invincibility frames (i-frames)** during the teleport and makes Ren's **next attacks faster**, creating a high-aggression punch → tag → teleport-dodge → burst-combo loop.
  - Runs on a short, crisp **cooldown** so combat mobility stays responsive.
- **Ability 2 — Time Freeze (Brief, Second M1 Unlock — Cooldown):**
  - Solidifying/snapping a temporal thread briefly freezes time in a localized pocket or across nearby hazards/enemies (proposal: `~0.5–1.5s`, tunable via `ScriptableObject`) for combo setups or crossing rapid hazards.
  - Runs on a **cooldown** independent of healing.
- **Ability 3 — Thread Connection Strike (Awakened Mid-Rui Fight, Climax of M1 — Secondary Bar):**
  - Unleashes a high-impact strike that sends a **shockwave racing along connected/nearby threads**, damaging enemies along the line like *Hollow Knight*'s **Vengeful Spirit**.
  - Spends energy from Ren's **secondary damage-filled bar**—creating direct risk/reward tension between healing main HP vs. casting an offensive shockwave.

## Metroidvania fit
- **Gates / unlocks:**
  - **Thread Teleport** gates wide chasms, vertical shafts, locked barriers with visible thread anchors on the far side, and high-ground shortcuts.
  - **Thread Connection Strike** gates distant switches, shielded/armored barriers, or thread-linked obstacles reachable only by firing a shockwave down a thread line.
  - **Brief Time Freeze** gates rapid crushers, cyberpunk security pulses, crumbling platforms, and fast-closing doors.
- **First encountered:** Unlocked during the opening arc on **Island 1 (Courage)** after Ren touches his first rift in the field behind his burning village; discovering and merging with **additional rifts** across Courage and the other islands strengthens Ren's Thread power and unlocks new Thread-based abilities (**Thread Connection Strike** awakens mid-fight against **Rui**).
- **Effect on backtracking:** Earlier Courage screens can feature visible inert threads, far thread-linked switches, or fast hazards that become traversable once Ren merges with new rifts to strengthen his Thread control, and later Thread evolutions recontextualize rooms across all six islands (even across the blackened, emptied natural ruins of Islands 1–4 after Chapter 5).

## Art & audio notes
- **Visuals:** Threads shimmer faintly as translucent space-time filaments until Ren gets close or touches them, snapping into crisp, glowing physical cords with a sharp visual flash. Time Freeze desaturates/tints frozen objects with subtle clockwork/string-vibration distortion; Thread Teleport leaves a taut luminous snap-line between origin and destination.
- Ren's [24 fps animations](art-sprite-pipeline.md#ren-actions) use silver-white for resting threads, cyan for active strands, violet clock fragments for Time Freeze and a near-white core for Connection Strike. The block weaves a guard and healing stitches loop around the body. Keep the crimson and gold power accents for Rui.
- Ren's sprite contains the local flash, trail and dissolve. Unity needs to span the distance between teleport endpoints and apply the frozen palette to affected scenery. The Blender lighting studies illustrate the intended result.
- **Audio:** Subtle harmonic string hum when near threads; crisp plucked-string/snap transient on solidification; deep bass-drop hush during Time Freeze; sharp whip-crack/zip on teleport.

## Open questions
- **Timed Block button pool (tuning):** Which small ergonomic key set near WASD (e.g., `Q / E / R / F`) feels best for the random-button parry prompt alongside mouse aiming? *(To verify by playtesting in M1.)*

## Implementation notes (optional)
- Likely components under `Game/Assets/_Project/Scripts/Abilities/`: `ThreadSense`, `ThreadTag`, `ThreadTeleport`, `ThreadConnectionStrike`, `ThreadTimeFreeze` + `ScriptableObject` tuning configs (`ThreadAbilityConfig`).
- Combat & player components under `Scripts/Player/`: `PlayerHealth` (main + secondary reserve bar), `PlayerUnarmedCombat`, `PlayerReactiveBlock`.
- World interaction: `ThreadAnchor`, `ThreadConductiveTarget`, `TimeFreezable` components under `Scripts/World/`.
