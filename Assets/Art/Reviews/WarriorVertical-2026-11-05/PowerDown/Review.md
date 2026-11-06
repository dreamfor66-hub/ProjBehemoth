# Maximum-effort one-handed vertical downward cut

Latest user correction supersedes OneHandDown's art acceptance. The earlier Ready looks like casually calling a waiter; Attack is too upright/passive. Prior input-test passes do not establish expressive force.

## Required result

- One RIGHT hand, normal hammer grip; left remains on iron kite shield.
- Fully raised shoulder/upper arm/high elbow and backward-loaded rib cage in Ready.
- Deeply hinged forward/down torso, dropped head/shoulders, compressed abdomen and low right-hand finish in Attack. Actual painted anatomical pose changes, not procedural motion or scale manipulation.
- Pure forward/back vertical blade path; no sideward yaw/sweep; edge-on original long sword, no broad flat, no forward/up thrust.
- Preserve current slim identity, closed rear helmet, armor, scarf, palette, sword and plain iron kite, all other states and sprite metadata.

## Actual references inspected

- Actual DD user references WarriorKnight/02 and /03, plus installed original identity and previous rejected pair.
- https://posemy.art/sword-swinging-poses/female-both-hands-swinging-pose/2557/ : inspected `2557_trimmed.png` high elbow, side/chest extension, overhead load. Mechanics only; two hands, side angle, female form, legs and blade-flat orientation excluded. Supplied as generation input along with actual DD and current identity.
- https://posemy.art/sword-fighting-poses/power-slash-attack-pose/4807/ : inspected, rejected as finish direction input because its sword remains above a chest-high hand and would reproduce a thrust-like finish.
- https://setpose.com/poses/sword-poses : inspected `sword-highblow.png` overhead load. Two hands and different camera excluded; not the equipment/style authority.

## Packing principle

Preserve common anatomical scale using helmet width and common hip/belt baseline. Do NOT normalize helmet apex-to-hem height: that would artificially enlarge a bent body and erase the intended painted contraction/head drop. Only uniform resampling and transparent padding are allowed. Existing Unity actor transforms, canvas geometry and animation timing stay unchanged.

Final whole-result DD style/design/palette/geometry review and fresh scoped runtime capture are recorded below.

## First candidate review

- Ready exec-92398edf: much higher hand and stronger stretched side, but lateral body lean and near-straight arm still need correction. Preserve increased load; raise elbow above crown and fold forearm back without rotating/swaying torso sideways.
- Attack exec-880b8028: forward fold/head drop is substantially more forceful, but the head/shoulders tilt to the right and exposed outboard hand violate the earlier straight-forward vertical action. Reject before installation; preserve deep forward hinge while centering rear-view helmet/shoulders over the hips and hiding the low hand naturally in front.

## Selected second pair: whole-result manual review

Ready exec-163d5a7a / Attack exec-227aeb94. Compared full actual source paintings, common anatomical-scale gray-matte `WholeReview.jpg`, current Idle and actual DD 01/02/03 together.

- Force/action: Ready raises shoulder/upper arm far higher; forearm folds over/behind crown and fist rises substantially above helmet; extended taut torso loads the stroke. Attack keeps square rear camera but contracts the torso into a forward hip hinge, rounded driven-down shoulders, compressed abdomen and lowered forward-pitched helmet. The silhouette genuinely contracts vertically; no rescaling back to upright body height.
- Previous constraints: one RIGHT normal grip in Ready (thumb/index at upper guard, pinky at lower pommel), left on shield; rear-facing head/spine without sideward yaw/sway. Attack hand is low on front/far side, naturally occluded, not chest-high thrust or dangling exposed reverse grip. No broad blade face or sideways sword presentation.
- Drawing/design: same mature slim closed knight and armor/scarf/kite identity; selective broad painted ink, connected substantial shadow masses and restrained large material planes remain coherent with actual DD. Force is in the pose rather than extra clutter, body bulk or effects.
- Palette/geometry: retained current blue-gray/bone/brown/iron, deep black cloth/armor overlaps, no external glow in alpha-composited review. Shoulder/elbow/wrist/grip and left shield plane/hand support remain connected; no stretched/sheared equipment. Uniform helmet-width scale and hip baseline preserve the drawn extension/compression.

This records internal visual review, not user approval. Force is assessed from the actual drawings and game view, not from input-test pass counts.

## First live capture: framing correction required

Fresh normal/charged production input completed 17/0 and rendered the new paintings, but the common hip baseline puts the deeply lowered head behind the existing skill HUD. This is a FAILED visual framing result, retained in `Runtime-TooLow`; input passes do not excuse it. Keep the exact painted forward hinge and anatomical scale, applying only a fixed -180 px transparent-canvas framing offset to Attack so the head/shoulders remain readable. This is static framing compensation allowed by the project rule, not keyed transform motion, resizing to stand upright, or a gameplay timing change. Reimport and recheck actual Game view after the correction.

## Final installed / live result

Final atomic replacements are the two production downward PNGs only. A fresh synchronous import and normal/charged downward run in the existing Unity Editor completed **17 PASS / 0 FAIL**, then stopped Play. `Runtime/` contains actual final Game captures and log; `BeforeRuntime/` is the rejected gentle pair's evidence, while `Runtime-TooLow/` is the first new-pair framing failure.

Actual final Ready visibly has the right fist and folded forearm high over the rear helmet, loaded elevated shoulder and stretched torso. Actual final Attack shows the forward-pitched helmet and compressed rounded upper back at the bottom of the combat view, with sword arm fallen low; the head no longer vanishes entirely behind HUD. Existing close gameplay framing still crops the lower body, so the complete body hinge/low grip geometry was also inspected in the full paintings. The art and actual reimported frames were compared again beside actual DD originals for all four criteria after the static framing correction. No broad blade-flat presentation, lateral body sway/sweep, exposed reversed fist or chest-high thrust was introduced.

All other 8 Warrior paintings, all 10 sprite metadata and the animation library/timing remain hash-identical to the start of this correction. Actor transforms remain fixed during pose swaps. No gameplay code, attack pacing, balance or effects changed. Real touch-device feel remains untested; no balance/DPS or broad regression suite ran.

`Final-Prompts.json` records selected built-in image_gen prompts; source PNGs, packing records, final PNG hashes and preservation checks are adjacent. `Installed-Preview.jpg` is an alpha-composited review of actual installed PNGs, not a game capture.
