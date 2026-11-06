# Latest correction: one RIGHT hand downward cut

> Later user rejection: these installed poses are too gentle. Ready resembles casually calling a waiter and Attack lacks full-body weight. Grip/wiring review below remains history; it does not establish the latest maximum-effort requirement. Corrective production and new evidence are in `../PowerDown/Review.md`.

This supersedes the earlier two-handed downward artwork acceptance in ../Review.md. Earlier runtime passes verify input/wiring only and do not establish accepted grip/blade/action artwork.

Required: one right hand; left remains on shield; normal grip continuously from preparation to finish; forward/back vertical cutting plane without sideward sweep; edge-on blade; low downward follow-through rather than forward thrust. Preserve all other states and sprite metadata.

## Candidate review

- Ready exec-b7a0091f: one right hand, thumb/index at guard, little finger at lower pommel and natural bent elbow. Rejected before installation for short blade: guard-to-tip is only about 1.5 helmet heights while the installed sword is about 2.5. Requested restored length and additional transparent canvas above, without changing the grip.
- Attack exec-3039afc7: rejected before installation. The hand/forearm/hilt form a hanging vertical line; thumb-side read near the pommel and exposed outboard fist make this read as reverse grip/idle knife at side. Need the elbow and forearm forward, hand low in front of hip and correct normal grip, allowing natural rear-view occlusion.
- Attack exec-a10acc12: rejected before installation for remaining outboard hanging grip. The partial elbow change did not establish a correct low forward grip.
- Ready exec-1fcc991f: restored long edge-on blade, normal thumb/index-at-guard and pinky-at-pommel grip. Full alpha-composited review confirms the apparent raw-RGB glow is transparent; no glow appears over gray. Retains matching plain iron kite/slim armor/scarf/palette; source length approximately 2.6 helmet heights, comparable to installed sword at common body scale.
- Attack exec-dc5ae10b: low right elbow/forearm and hand correctly placed on far/front side of lower torso, small pommel and narrow blade sliver below cloth. Additional correction requested for visible sideways spine tilt, since the vertical movement requirement must also remain clear in the whole silhouette.

## Actual references inspected

- User DD WarriorKnight/02 and /03: actual selective bold drawn ink, large interior black areas, mature closed knight and restricted material palette; supplied to generation.
- Installed repaired Idle exec-8e799c40: current identity, helmet direction, equipment, color and left shield connection.
- Arms & Armor normal right grip photo: https://www.arms-n-armor.com/blogs/news/why-is-this-sword-grip-so-small ; https://cdn.shopify.com/s/files/1/0226/6487/2010/files/Fornovo_grip_480x480.jpg?v=1616702571 . Anatomy only.
- Freelance Academy Press, Meyer interior p63: https://www.freelanceacademypress.com/images/products/detail/MeyerRappierInterior5.jpg . Inspected low finish mechanics only. Its lateral rotation/sweep is specifically excluded from the requested forward vertical action.

## Installed revision and actual whole-result review

Installed Ready exec-1fcc991f and Attack exec-918e9679. Editable source PNGs are copied into `Sources`; `Selection.json` / `Packing.json` record uniform body-scale/canvas preparation. Production PNGs remain 2896 x 2704, with existing GUIDs, pivot, PPU and import settings. No painting, masks, alpha cleanup or nonuniform deformation were performed by the packer.

The latest Attack removes the lateral spine tilt. Rear helmet/spine/belt are aligned; right elbow is low, and forearm and sword hand finish on the far/front side of lower torso. The closed grip is naturally occluded, with a small pommel glimpse at the hip and a thin dark trace below the cloth. The visible right-hand preparation clearly puts thumb/index at guard and pinky at pommel. The finish no longer shows the rejected hanging outboard reverse fist or chest-high forward-thrust arm.

Compared actual DD 01/02/03 and the whole selected images at common body scale in `WholeReview.jpg`, plus full source, grip detail and real Game captures:

- Drawing: retained selective heavy painted contours and substantial interior connected blacks, with broad quiet cloth/steel planes. No fine noise or added detail used as a style substitute.
- Design/character: same slim closed rear knight, weighty short scarf, original armor, straight sword and plain iron kite. A single right sword arm distinguishes preparation and low follow-through; left remains on shield.
- Palette/value: preserved current slate blue-gray, bone-gray, brown leather and iron with deep ink shadows. Gray-matte review has no visible external glow; misleading raw transparent-RGB colors are not background paint.
- Geometry/action: natural connected right shoulder/elbow/forearm; normal visible grip at preparation; upright long edge-on blade, no broad flat. Low forward hand/forearm are naturally occluded in finish, no exposed sideways sword or raised thrust. Rear head and body have no lateral twist/lean. Shield plane, left wrapped forearm and closed crosswise grip remain coherent.

This is a recorded manual comparison, not a claim of user approval. Prior rejected versions and their earlier pass language are superseded.

## Scoped runtime result

The already-open Unity Editor synchronously imported the two replacement PNGs and the saved animation library before Play. Existing production `Begin/Move/End` input paths ran normal and charged downward strokes, captured actual Game frames and returned automatically to Edit mode: **17 PASS, 0 FAIL**. See `Assets/Editor/Verification/Results/WarriorOneHandDown-2026-11-05/Runtime.txt` and the adjacent actual screenshots.

The screenshots visibly show the new single right hand and thin long blade in Ready, then lowered arms in Attack; they are not cached two-handed images. The normal gameplay camera crops the lower torso, so the low hand/edge were inspected separately in the complete painting comparison. Synthetic contacts in the live Editor verify input semantics and sprite swaps, not physical touch-device feel; real touch-device feel remains untested. No balance/DPS or full-system suite was run.

`Preservation.json`: all other 8 Warrior paintings, all 10 existing sprite metadata and the animation library are unchanged from this correction's before hashes. Only the two downward PNGs were installed. Earlier corrected Idle, upward thrust and horizontal/Guard artwork remain intact.

Exact selected built-in image generation prompts: `Final-Prompts.json`.
