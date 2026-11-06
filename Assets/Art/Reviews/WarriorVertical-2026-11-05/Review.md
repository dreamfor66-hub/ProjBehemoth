# Warrior vertical poses / Idle shield correction — 2026-11-05

> Latest maximum-effort correction: previous one-hand Ready/Attack were rejected as too gentle. See `PowerDown/Review.md`; older art acceptance and 17/0 input results do not prove power or satisfy this latest direction.

> Superseded downward-art acceptance: user rejected the blade flat, thrust-like finish and reversed hands, then changed the downward stroke to ONE RIGHT HAND. The old checked items and final art statements below are historical, not acceptance of the current downward replacement. See `OneHandDown/Review.md` for the corrective work and fresh verification. Prior runtime passes establish wiring/input only.

## Requested acceptance checklist

- [x] Latest downward requirement installed: distinct one-RIGHT-handed vertical Ready and low downward-cut Attack, normal visible grip and edge-on blade. New review and 17/0 scoped runtime evidence are in `OneHandDown/Review.md`; old two-handed conclusions below are historical.
- [x] Distinct low-to-high forward thrust Ready and Attack paintings.
- [x] Latest user correction: BOTH vertical attacks travel FORWARD in the central sagittal plane toward the enemy. Sideward torso yaw/extended sword-arm candidates replaced. Natural rear-view occlusion/foreshortening takes precedence over exposing a whole blade.
- [x] Idle: good elbow retained; neutral forearm/wrist/fist; crosswise grip; narrow shield plane agrees with opened arm.
- [x] Current lean identity, rear helmet direction, blue-gray/bone/brown palette, straight sword and plain iron kite retained in the reviewed paintings.
- [x] Editable PNG sprites assigned in saved Warrior animation, common actor scale/crop baseline, valid fallback.
- [x] Actual DD and complete results reviewed together at full and game size: ink/style, emotional design, palette/values, anatomy/equipment geometry.
- [x] Final reimported Unity matrix completed with zero failures; final captures visibly use the centered forward paintings. Real touch-device feel remains pending.

## References inspected before production

- Actual user DD originals: `Art/References/DarkestDungeonVisual/WarriorKnight/01–04-User-Knight.webp`.
- Actual DD Holy Lance: `Art/References/DarkestDungeonVisual/WarriorKnight/Web/DD1-Crusader-HolyLance.png` (pose mechanism only; rear camera remains project-specific).
- Actual installed Warrior Idle and both horizontal Ready/Attack pairs; user-attached defective Idle closeup.
- Search: `darkestDungeon crusader smite attack sprite sword overhead`; `kite shield inside straps hand grip forearm`.
- Mechanical photo: [MedievalUA shield interior grip](https://medievalua.com/products/kite-shield-with-red-white-pattern), image `https://medievalua.com/cdn/shop/files/MG_0857.jpg?v=1683387092&width=1000`. Viewed before correction and supplied as anatomy-only generation input; not a color/material authority.

## Candidate review history

- Idle v1 rejected internally: neutral cross grip improved, but displayed rear shield plane was broad and new metal forearm plate changed equipment. Regenerated from installed original plus actual DD references; not used as sole style source.
- Candidate acceptance below supersedes earlier pending notes. A prompt or saved PNG does not establish acceptance.
- User rejected the initially installed sideward attack motion: full vertical blade beside the body and rightward sword-arm extension failed the forward attack requirement. Those images are NOT final/approved. The overhead Ready and repaired Idle remain valid separate work.
- Forward revision also redraws upward Ready: low centered hilt/hand naturally occluded by torso, loaded close elbow; Attack advances arm into depth on helmet/spine centerline. Downward follow-through is reworked with lowered forward-reaching arms rather than another raised Ready.
- Additional mechanics-only reference inspected: [Terrasylvae longsword beginner course](https://terrasylvae.com/iron-thorn/iron-thorn-courses/longsword-beginner-course-iron-thorn-manual-1st-edition/), image `https://terrasylvae.com/wp-content/uploads/2020/07/long-stance.png`. Supplied as guard mechanics only, never camera/style authority.

Current selected built-in generation prompts are recorded in `Final-Prompts.json`; `Prompts.json` is earlier candidate history. Before-art hashes are in `Before.json`; reversible original backups are under the OS temporary Behemoth-WarriorVertical folder. No balance/DPS suite requested.

## Final artwork review

Reviewed the actual DD 01–04 references, installed prior identity, complete final paintings, alpha-composited `Final-ReferenceReview.jpg`, and the reimported live captures together.

- Drawing: selective heavy drawn contours, connected solid interior blacks and broad quiet cloth/steel planes. No fine material modeling or distress added to disguise a different style.
- Emotional/design character: mature closed-helmet knight, existing slim torso, heavy shoulder scarf, straight sword/plain iron kite. Helmet stays rear-facing; the two new attack directions no longer use the rejected sideward twist.
- Palette/values: approved slate blue-gray, bone gray, brown leather and iron preserved; large cloth/shadow blacks remain. Alpha-composited QA has no visible external glow. Transparent RGB preview artifacts are not painted background.
- Geometry: Idle wrist continues the wrapped forearm and closes around a short crosswise grip; shield is narrow/edge-on. Downward Ready has right hand nearest guard and left at pommel; follow-through lowers both arms into forward depth, naturally occluding hands/blade. Thrust loads low on centerline and extends into depth within the helmet's projected width. Hidden parts were not moved sideways for display.

Current artwork selection (all produced with built-in `image_gen`): `Final-Prompts.json` records the exact selected prompt per state; `Packing.json` records source hashes and uniform canvas preparation. Rejected sideward candidates are history, not selected sources.

Existing horizontal Ready/Attack pairs and Guard have byte-identical painted RGBA regions after transparent padding. Existing sprite GUIDs/import metadata are unchanged; see `Preservation.json`.

## Runtime evidence

First synthetic upward press landed on the skill HUD and was correctly blocked. The probe now chooses a verified battle-surface start point; the failed first attempt is retained as `Runtime-FirstAttempt.txt`.

A later pass still rendered cached pre-correction textures despite passing sprite-reference checks. It is retained as `Runtime-CachedArt.txt` and does NOT verify final artwork. The verification entry point now synchronously forces imports of the five changed Warrior paintings and library before entering Play. Final captures after that forced import visibly show centered forward poses.

The scoped matrix uses production Begin/Move/End with independent synthetic finger IDs in the already-open Unity Editor, runtime-only practice clones and automatic return to Edit mode. It covers four directions, charged vertical attacks, cancellation/contact ownership, three sustained guard overlap/lift/repress cycles, return to Idle, unchanged actor transforms, unconfigured actor fallback and missing Ready safety. See `Assets/Editor/Verification/Results/WarriorVertical-2026-11-05/Runtime.txt` and adjacent PNGs.

Real touch-device feel remains untested. No DPS/balance or whole-system suite was run.

## Installed editable PNGs

`Assets/Art/World/Angular/States/Heroes/`:

- `T_Sprite_Character_Warrior_Idle.png`
- `T_Sprite_Character_Warrior_ReadyTopToBottom.png`
- `T_Sprite_Character_Warrior_AttackTopToBottom.png`
- `T_Sprite_Character_Warrior_ReadyBottomToTop.png`
- `T_Sprite_Character_Warrior_AttackBottomToTop.png`

Saved library: `Assets/Data/Presentation/Angular/Animations/Hero-Warrior.asset`. The existing small Idle preview is derived from the repaired Idle source; portraits/selection artwork are outside this change.
