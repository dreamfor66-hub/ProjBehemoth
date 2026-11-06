# B1 installed runtime art review — 2026-11-05

Reviewed **11 species × all five authored states**, plus all charge views (Sphinx has two). Skeleton is root-owned. Seven species were inspected by skill_poses; four small species independently by fx_runtime. Actual DD subject images and the frozen original state paintings were opened for comparison. **DD supplies drawing style only; each original state remains the pose, camera, gaze, anatomy and composition authority.**

Initial actual Editor captures are from 15:49–15:50 KST. Affected UI/weakpoint cases were reopened after the 20:46 fix. The runtime log records `COMPLETE failures=0`; this was a scoped presentation matrix, not a DPS/balance suite.

| Species | Original five-state pose / installed drawing | Charge anatomy and final observation |
|---|---|---|
| 고블린사냥꾼 | Pass: upright/raised-back spear, viewer-facing thrust, bowed stun and prone corpse | Chest target lies on torso; equipment and spear grip retained |
| 경종사냥개 | Pass: frontal stalk/crouch, forward bite/paws, drooped stun and belly-prone corpse | Bell/underjaw chest target identifiable |
| 거미 | Pass: frontal eight legs, raised Ready, forward Attack and low belly-down stun/death | Face/core target identifiable |
| 흡혈박쥐 | Pass: original unequal high wings, frontal downstroke, head-tilted stun and low folded death | 20:46: both centers inside bright wing membranes; old lower-border ambiguity resolved |
| 움직이는갑옷 | Pass: frontal helmet, overhead Ready, upper-left sword projection, kneeling stun, seated death | 20:46: both target centers on knee plates; old off-body outer centers resolved |
| 쌍두문지기 | Pass: shoulder club, one-hand overhead Ready, two-hand foreground strike, knee-down stun, seated death | 20:46: both targets on the two heads; old left-background target resolved |
| 철갑사마귀 | Pass: two low blades, high spread Ready, asymmetric sweep, bowed kneeling stun/death | Both centers on knee/shin plates |
| 납골당의종 | Pass: frontal eye, lifted claws/right-swinging clapper, foreground claw strike, slumped stun/death | 20:46: eye/claw/clapper targets visible; panel no longer hides clapper |
| 실인형 | Pass: bar/strings, forward skull-mask, reaching claw, tilted stun and prone death | Small orbiting-support scale is authored and unchanged in groups |
| 실짜는공작부인 | Pass: original raised/foreshortened thread hands, drooped stun, pooled-thread death | Two forward spider-leg targets; 20:46 panel no longer hides right puppet |
| 미궁스핑크스 | Pass: broad frontal lion/wings, foreground paws, bowed stun and original Idle-like Dead | Both charge sets on visible wings/paws/face/amulet; all exposed after UI move |

All eleven were compared on drawing, mature original character identity, restrained material/value structure and connected undistorted anatomy together. Large interior blacks, selective hand ink and quiet material masses remain readable in the actual room. No missing source limbs/equipment, opaque halo or PNG clipping was found in the reviewed captures.

The Sphinx source retains 89.16%/87.34% original alpha width in Ready/Attack at original height; the actual scene still has substantial close body volume and complete wing tips. Its original Dead is the same open-eyed crouch as Idle and was deliberately preserved. The small marionette is an existing orbiting support (`useOrbit=1`, `diesWithLeader=1`), not a boss whose size was reduced by the installer.

The shared UI correction was verified in [bell Ready](Screens/납골당의종-Ready.png), [Duchess Ready](Screens/실짜는공작부인-Ready.png), [Sphinx charge](Screens/미궁스핑크스-WeakPoints-1.png) and [three simultaneous charges](Screens/Caption-ThreeCharges.png). Name/countdown panels occupy the clear right gameplay column; directional guard sits below current action rows. The three actual runtime enemies have readable TMP captions/timers in separate rows. [Training Ready](Screens/균형훈련인형-Ready.png) also confirms name/HP now above the painting rather than through the face/chest.

Current code and static geometry/input provenance are separate evidence: `B1-InstalledGeometry.json`, `B1-SourceAudit.json`, `ReferenceAudit.json`. Detailed per-species runtime notes and capture hashes are in `B1-RuntimeReview.json`; the four-species independent notes are in `RuntimeReview-FxAgent-B1Small4.json` and `RuntimeReview-FxAgent-2046Recheck.json`.

Cyan circles and 120-second charge holds are probe-only evidence. This review does not assert exact body-silhouette collision or balance. The detached shield/key seen in some captures was traced by root to exploration fixture paintings; root removed these QA-only leftovers. The clean 21:03 three-charge and three directional-guard Ready captures were reopened: the stray shield/key are gone, and readable captions/guard rows remain clear of all creatures. No remaining B1 art/pose/weakpoint/UI failure was found in the reviewed cases.

