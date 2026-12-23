# Enemies: Courage Starter Pack (Milestone 1)

- **Type:** enemy
- **Status:** Accepted
- **Pillars served:** Kinetic Space-Time Combat, Personal Vengeance, Layered Truth

## One-liner
Three Japanese-cyberpunk Courage enemies—**Street Enforcers**, **Heavy Riot Troopers**, and **Elevated Marksmen / Drones**—built to teach Ren's melee, thread-tagging, reactive Block, Thread Teleport, and Brief Time Freeze before Rui.

## How it plays
Every enemy is tuned to reinforce aggressive martial-arts flow and teach one specific piece of Ren's kit before the Rui boss fight. **Combat rule:** Enemies deal **no passive contact/touch damage** while walking or stunned—only active attacks hurt, keeping point-blank martial arts and Thread Teleports snappy and fair.

### 1. Street Enforcer *(Melee Brawler — Abandoned Sector & City)*
- **Role:** Baseline Courage thug/enforcer under Rui's command (dispatched by **Tokage**, who commands Rui's lower enforcers, during his Abandoned Sector test).
- **Moveset:**
  - *Advancing Jab Combo (2-hit):* Readable wind-up that lets Ren practice spacing and filling his secondary healing bar.
  - *Heavy Overhead Baton / Haymaker:* Bright flash/audio tell that triggers Ren's **reactive random-button Block** window—rewarding a clean parry with a high-damage counter-kick.
- **Thread Interaction:** Easy first target to punch-tag with a thread, step back, and **Thread Teleport** straight back into for a sped-up combo finish.

### 2. Heavy Riot Trooper *(Armored Bruiser — Tokage's Test & Security District)*
- **Role:** Frontline threat first introduced during **Tokage's test** at the end of the Abandoned Sector, then paired with security hazards in the Neon District.
- **Moveset:**
  - *Front Shield Guard:* Blocks frontal light punches unless staggered by a parry counter, attacked from behind, or hit with **Thread Connection Strike** later.
  - *Bull Charge:* Lowers shoulder/riot shield and charges across the lane (parryable at impact, or dodgeable with **Thread Teleport** i-frames).
  - *Ground Shock Slam:* Close-range punish if Ren lingers in front.
- **Thread Interaction:** Teaches **Thread Teleport** flank-behind maneuvers (tag → teleport behind → sped-up back combo) and later shines as a prime **Brief Time Freeze** target (freeze mid-charge to circle behind safely).

### 3. Elevated Marksman / Security Drone *(Ranged — Neon District)*
- **Role:** Cyber-trooper or hovering security drone stationed on upper catwalks and across neon gaps in the City of Courage.
- **Moveset:**
  - *Laser Sight Lock → Burst Shot:* Clear red/cyan aiming beam locks onto Ren before firing (dodged cleanly via **Thread Teleport** i-frames or interrupted by closing distance).
  - *Backstep / Reposition:* Tries to keep range if Ren only runs on foot.
- **Thread Interaction:** Specifically teaches **mouse-aimed Thread Teleport** upward onto ambient threads near ledges to close distance instantaneously (*Ultrakill*-style vertical aggression) and delete ranged threats with sped-up post-teleport punches/kicks.

## Metroidvania fit
- **Gates / unlocks:** Tokage's combat trial (**Street Enforcers + Heavy Riot Troopers**) gates the exit of the **Abandoned Sector** and unlocks **Tokage** as Ren's shadow guide into the City of Courage.
- **First encountered:** Street Enforcers early in Abandoned Sector → Heavy Riot Troopers in Tokage's Abandoned Sector gauntlet → Elevated Marksmen/Drones in Neon District.
- **Effect on backtracking:** Once Ren gains **Thread Connection Strike** (mid-Rui), returning through Courage lets him chain shockwaves through tagged groups of Enforcers and shatter Heavy Riot Trooper fronts effortlessly, showcasing his power growth.

## Art & audio notes
- **Visual pipeline:** Blender 3D-to-2D painterly NPR sprites (`512×512` @ `256 PPU` + `_n.png` normal maps) with strong silhouette contrast under heavy directional URP 2D lighting:
  - *Street Enforcer:* Lean cyberpunk street jacket + glowing shock-baton/knuckles.
  - *Heavy Riot Trooper:* Bulky shoulder plates + wide glowing riot shield (immediately readable "don't punch blindly from front").
  - *Elevated Marksman / Drone:* Sleek visor/chassis with crisp laser-sight telegraph line cutting through dark rain.
- **Audio:** Distinct metallic/servo wind-up cues for Heavy Riot Troopers and rising pitch lock-on tone for Marksmen so players can react cleanly during fast mouse-aimed combat.

## Open questions
- None blocking Milestone 1 *(exact HP, damage, and attack wind-up timings will be tuned via `ScriptableObject` configs during greybox playtesting)*.

## Implementation notes (optional)
- **Street Enforcer, first playable:** `AbandonedSector_Greybox.unity`, tuned in `StreetEnforcerConfig.asset`.
  Starting values, not yet approved: 160 health; jabs 7 (head) and 9 (stomach) damage; heavy 25, with a warning of about
  0.7 s and a block window in its last 0.25 s. A blocked swing leaves him open for 1.1 s and makes Ren's next
  attack a spinning counter-kick at 2.5 times damage. Hits do not interrupt his heavy swing.
  He reacts to every hit by where it lands: head, stomach or body. After about 0.8 s of being held in a
  combo he shoves clear, waits 0.3 s, and swings back without flinching for 1.2 s. Between attacks he backs off
  if Ren is too close. Health went from 90 to 160 because Ren's combo became almost twice as fast.
- Base classes / components under `Game/Assets/_Project/Scripts/Enemies/`: `EnemyHealth`, `EnemyThreadTagReceiver`, `EnemyAttackTelegraph` (integrates with `PlayerReactiveBlock`), `TimeFreezableEnemy`, plus per-enemy `ScriptableObject` configs (`StreetEnforcerConfig`, `HeavyRiotTrooperConfig`, `MarksmanConfig`).
