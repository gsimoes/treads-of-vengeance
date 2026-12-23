# Visual Concept Log — Ren (Protagonist)

- **Design Doc:** [story-characters.md](../../Concepts/story-characters.md)
- **Art Pipeline:** Lush hand-painted 2D living-illustration aesthetic—Blender 3D-to-2D painterly NPR sprites (`512×512` @ `256 PPU` + `_n.png` normal maps) + hand-painted 2D illustrated dialogue portraits ([0005](../../Decisions/0005-painterly-living-illustration-art-direction.md))
- **Canon Anchors:** Age 18–20, stoic & quiet with fierce sense of justice, distinct **burn scar on the right side of his neck** from the village fire, unarmed martial arts (punches & kicks), solidifies invisible space-time threads on contact.

---

## Iterations

### `v01` — [v01-matheus-initial-draft.jpg](iterations/v01-matheus-initial-draft.jpg)
- **Date:** 2026-12-19
- **Source / Base:** Original hand-drawn concept by Matheus (Master of Story)
- **Intent / Core Design Established:**
  - Messy, medium-length spiky **white/silver hair** and sharp, stoic **crimson-red eyes**.
  - Oversized, relaxed **deep purple hoodie** with a bold asymmetrical **neon-green accent running down the right shoulder and right sleeve**.
  - Baggy, wide-leg **dark crimson pants** with **black torn patches at the knees** and subtle dark teal-green shadow highlights; sturdy dark boots.
- **Notes / Next Evolution Goals:**
  - Strong, instantly readable anime-cyberpunk silhouette (wide-leg pants will read great during martial-arts kicks in 2D sprites!).
  - Next evolutions (`v02`+) preserve Matheus's core silhouette and palette while adding the **canon burn scar on the right side of his neck**, refining proportion/fabric detail for Blender modeling + 2D dialogue portraits, and exploring subtle brawler/thread-wielder accents.
- **Status:** `Superseded` *(Original baseline hand-drawn concept; evolved into approved `v04`)*

### `v02` — [v02-faithful-polished.jpg](iterations/v02-faithful-polished.jpg)
- **Date:** 2026-12-19
- **Source / Base:** Evolved directly from `v01`
- **Intent / Changes:**
  - Production-polished 2D anime concept sheet staying strictly faithful to Matheus's `v01` relaxed, slouchy silhouette, palette, and proportions.
  - Added full **3/4 front + 3/4 back view** (clean asymmetrical neon-green right sleeve alignment for Blender modeling) and a crisp **2D dialogue bust portrait**.
  - Wove in the canon **burn scar on the right side of his neck** (cleanly isolated on character's right side).
- **Notes / Feedback:**
  - Selected for **upper body** (`v04` hybrid): relaxed purple/neon-green hoodie, bare hands, hair/face, and clean right-neck burn scar.
- **Status:** `Superseded` *(Upper body carried forward into `v04`)*

### `v03` — [v03-cyberpunk-brawler.jpg](iterations/v03-cyberpunk-brawler.jpg)
- **Date:** 2026-12-19
- **Source / Base:** Evolved from `v01` toward Japanese-cyberpunk martial arts & Thread combat
- **Intent / Changes:**
  - Kept Matheus's exact white spiky hair, red eyes, purple + neon-green right-sleeve hoodie, and crimson torn-knee pants while introducing combat-focused details: **dark brawler hand wraps**, slightly pushed-up hoodie sleeves, tactical seam accents, and pants tucked cleanly into rugged combat boots (easier to read high kicks in 2D sprites).
  - Showcases a **dynamic unarmed brawler stance** solidifying glowing cyan-white **space-time threads** on fist contact, alongside a neutral front view and a moody 2D portrait.
- **Notes / Feedback:**
  - Selected for **lower body** (`v04` hybrid): tactical torn-knee crimson pants with teal outer trim tucked into strapped combat boots.
- **Status:** `Superseded` *(Lower body carried forward into `v04`)*

### `v04` — [v04-hybrid-turnaround.jpg](iterations/v04-hybrid-turnaround.jpg)
- **Date:** 2026-12-19
- **Source / Base:** Hybrid combining **`v02` upper body** + **`v03` lower body** (per review feedback)
- **Intent / Changes:**
  - Combines `v02`'s exact head, messy spiky white hair, crimson eyes, strict **right-side neck burn scar**, relaxed deep purple hoodie with drawstrings, kangaroo pocket, asymmetrical **neon-green right shoulder/sleeve stripe**, and bare hands with `v03`'s tactical baggy crimson pants (black torn knee cutouts, dark teal outer seam trim) tucked into strapped dark combat boots.
  - Formatted as an aligned **Front + Right-Side Profile + Back** turnaround sheet ready for Blender orthographic reference planes, paired with a clean **2D dialogue bust portrait**.
- **Notes / Feedback:**
  - Approved as Ren's canonical design and promoted to [approved/ren-turnaround.jpg](approved/ren-turnaround.jpg).
  - Strict cross-view consistency across Front, Right-Side, Back, and Portrait views; identical ground line and proportions across all 3 full-body views.
- **Status:** `Approved`

---

## Locked Production Spec (Blender & 2D Portraits)
- **Canonical Ref:** [approved/ren-turnaround.jpg](approved/ren-turnaround.jpg)
- **Silhouette & Proportions:** Lean 18–20 build; messy spiky medium-length white/silver hair; relaxed oversized hoodie over baggy tactical pants tucked into mid-calf strapped combat boots.
- **Locked Palette:**
  - Hair: Cool silver-white (`#E6E9EE` base, cool slate shadows)
  - Eyes: Sharp crimson-red
  - Burn Scar: Strictly on **character's right neck** above hoodie collar
  - Hoodie: Deep violet-purple with drawstrings & kangaroo pocket; **asymmetrical bright neon-green stripe strictly along right shoulder & outer right sleeve**; bare hands
  - Pants: Dark crimson/burgundy baggy tactical pants with black torn/reinforced knee cutouts and subtle dark teal-green outer seam stripes
  - Boots: Dark charcoal strapped combat boots

## Production rig, 19 December 2026

The [Blender model](../../../ArtSource/Blender/character-ren/ren.blend) uses the approved softer sleeves.
The shoulders round into tapered elbows and ribbed cuffs. The lime stripe follows the right sleeve through the bend.
Silver locks, a crimson iris with catchlights, the right-side burn, finger joints, frayed knee seams and worn boots
carry the close-up detail. Check the [detail sheet](../../../ArtSource/Blender/character-ren/ren_details.png)
and [motion reel](../../../ArtSource/Blender/character-ren/ren_motion.mp4) against the locked turnaround above.

The profile uses a continuous bridge, nose tip, lips and tapered chin. Preserve the narrow
crimson eye and curved lash at full blink. In idle, the right wrist turns slightly inward.
The ring and little fingers curl farther than the index and settle a little later. Keep
the left hand in a loose guard. The right fist closes for the jab and the index finger
extends for the time pluck. The thumb now grows out of the palm with a curved web
to the index finger. Check the [idle close-up](../../../ArtSource/Blender/character-ren/ren_idle_detail.mp4)
for the transition from the wrist into the thumb.

The sleeve slopes under the collar with a soft edge at the shoulder. Both sleeves
taper into narrower forearms. Keep the elbow folds, fitted ribbed cuffs and
continuous right stripe. Leave the trousers roomy through the
thigh, taper below the torn knee and keep a small fold over the top of each boot.

## Closer to the turnaround, 23 December 2026

Guilherme found the Street Enforcer "much better and more natural" than Ren. The approved design was not the problem:
the model had drifted from the turnaround. They approved this rework of the model after comparing pictures.

- **Proportions:** smaller head and hands, longer legs and forearms, a slightly shorter torso. Ren is about six heads
  tall, as on the turnaround, and about as tall overall as before.
- **Cloth:** folds are modelled into the hoodie, sleeves and trousers. Forearms taper to the cuff with one long twist
  and no stacked rings, after their note that "the forearm looks odd". The painted scratch marks and loose knee threads are gone.
- **Colour:** deeper violet, crimson and lime with calmer brushwork, kept light enough to read in the Abandoned Sector.
- **Idle:** he leans forward a little with both arms hanging relaxed. This replaces the raised left guard described above.

The bone names, hierarchy and Actions are unchanged. Rest positions moved with the new proportions.
