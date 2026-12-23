# Boss: Rui — Leader of Courage (Milestone 1 Climax)

- **Type:** boss
- **Status:** Accepted
- **Pillars served:** Kinetic Space-Time Combat, Personal Vengeance, Layered Truth

## One-liner
A high-velocity martial-arts duel atop a rain-slicked neon dojo tower where **Rui** plays the villain and holds back his true **Harm Escalation** power to temper Ren—pushing Ren to awaken **Thread Connection Strike** mid-fight before Rui stages his own death.

## How it plays

### Arena
- **Setting:** A traditional wooden dojo pavilion fused onto the roof of a neon skyscraper overlooking the City of Courage (traditional hand-painted multi-layer parallax rain-swept cyberpunk skyline + distant mountain ring under heavy directional storm/neon lighting).
- **Thread Layout:** Ambient space-time threads stretch across **high rafters/neon signs** and **mid-arena lanes**, giving Ren mouse-aimed **Thread Teleport** escape/flank routes from the start and glowing **shockwave conduits** once **Thread Connection Strike** awakens in Phase 2.

### Phase 1 — Controlled Test (100% → ~55% HP)
- Rui adopts a **cold, mocking villain persona** to stoke Ren's anger and keep his true motives hidden, fighting with crisp, disciplined unarmed martial arts that test every skill Ren learned in Courage:
  - *Three-Hit Martial Rush:* Fast advancing punches/kicks; final heavy strike opens a crisp **reactive random-button Block** window for an empowered counter.
  - *Gap-Close Dash Kick:* Forces Ren to use **Thread Teleport** i-frames (and rewards teleporting onto Rui's thread-tag for faster counter-combos).
  - *Shockwave Stomp / Sweeping Arc:* Forces verticality (jump or teleport to upper rafters).
- **Signature Foreshadowing — Harm Escalation Leaks:**
  - Whenever Ren lands a sustained aggressive combo (or swaps rapid hits with Rui), **Rui's Harm Escalation briefly leaks through**: his aura flares crimson-gold, his eyes sharpen, and he unleashes a **blistering, hyper-fast 2-hit counter flurry** far beyond his normal Phase 1 pace—before visibly exhaling, dropping his stance, and reigning his aura back in.
  - Gives the player a thrilling adrenaline spike *and* plants the subtle clue that Rui is vastly stronger than he's pretending.

### Phase 2 — Pushing Ren Past His Limit (~55% → 0% HP, Mid-Fight Awakening)
- Rui drops his casual tone—acting ruthless to force Ren's breakthrough—and ramps up pressure:
  - *Chained Feint-Rush:* Faster combo chains with tighter **Block** windows and brief **Time Freeze** punish opportunities.
  - *Extended Escalation Leak:* Rui lets more speed bleed out during heavy exchanges, cornering Ren with relentless momentum.
- **Mid-Fight Awakening — `Thread Connection Strike` (~45% HP clash prompt):**
  - At ~45% HP during a high-pressure clash where Rui drives Ren back toward taut arena threads, a dramatic slow-motion beat prompts Ren to strike the thread—awakening **Thread Connection Strike**!
  - Ren sends a surging shockwave ripping along the arena's connected threads (like *Hollow Knight*'s **Vengeful Spirit**), blasting Rui back and opening the final back-and-forth exchange where Ren weaves melee combos, secondary-bar healing vs. Thread Connection Strikes, Time Freeze, and Thread Teleports.

### Climax & Fake Death
- On the finishing blow (ideally punctuated by a final **Thread Connection Strike** or empowered counter), Rui takes the hit cleanly, collapses as though fatally struck, and delivers a brief, stoic final remark that keeps Ren convinced he just claimed his first kill of vengeance.
- As Ren turns away or leaves the rooftop, **Rui secretly slips away** (setting up his later wandering, unwitting training of Ryu's host boy, and tragic full-power death in the original mountain village).
- **Post-Fight Payoff:** **Tokage**—who knew Rui's plan all along—meets Ren after the arena and officially joins Ren's playable crew (unlocking **Ren ↔ Tokage** character switching for Milestone 2).

## Metroidvania fit
- **Gates / unlocks:**
  - Mid-fight unlock of **Thread Connection Strike** (usable immediately to finish Rui and open thread-linked switches/barriers beyond the arena).
  - Completes **Milestone 1 (Island 1: Courage)**, unlocking **Tokage** as a playable switchable crew member and opening the **Large Rift Gate** leading to **Island 2 (Hatred)**.
- **First encountered:** Summit of the City of Courage (final beat of Milestone 1).
- **Effect on backtracking:** Awakening **Thread Connection Strike** immediately recontextualizes earlier Courage rooms (distant thread-linked switches, hidden shortcuts, and armored riot fronts), and Rui's survival pays off massively later when Ren backtracks to the original mountain village and uncovers Rui's real fate.

## Art & audio notes
- **Visuals:** Blender 3D-to-2D painterly NPR martial-arts sprite sheet (`512×512` @ `256 PPU` + `_n.png` normal maps) with expressive painted smear frames; tall, imposing ivory/gold/mahogany silhouette contrasting Ren's hoodie/scar silhouette. When Harm Escalation leaks, sharp crimson-gold rim-lighting / afterimages pulse around Rui's fists and feet before extinguishing when he exhales. **Approved Rui reference:** [rui-turnaround.jpg](../References/boss-rui/approved/rui-turnaround.jpg) (log: [boss-rui/LOG.md](../References/boss-rui/LOG.md)).
- **Dialogue Portraits:** 2D illustrated portraits capturing Rui's calm, intimidating "villain" mask—with one micro-expression of quiet respect/relief when Ren awakens Thread Connection Strike.
- **Audio:** Rain + thunder under a sharp Japanese-cyberpunk percussion/shamisen-synth boss track; sudden bass-tightening hum whenever Harm Escalation leaks; resonant plucked-string thunderclap when Ren awakens Thread Connection Strike.

## Open questions
- None blocking Milestone 1 *(exact dialogue script lines and frame timings will be written/tuned during M1 greybox & narrative polish)*.

## Implementation notes (optional)
- Boss components under `Game/Assets/_Project/Scripts/Enemies/Bosses/`: `RuiBossController`, `RuiHarmLeakTracker` (tracks incoming/outgoing hit bursts to trigger brief speed/aura leaks), `RuiArenaThreadNetwork`, plus `RuiBossConfig` (`ScriptableObject` for phase HP thresholds, combo timings, and leak thresholds).
- Requires integration with `PlayerReactiveBlock`, `ThreadTeleport`, `ThreadTimeFreeze`, and mid-fight unlock event for `ThreadConnectionStrike`.
