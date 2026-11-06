# DD design with original head/shield angles — 2026-11-03

## Latest exact requirement

User: 투구 모양과 전체적인 비주얼을 DD처럼 하되, 수정 전 게임 워리어가 가진 방패의 각도 / 머리의 방향만 따오란말이야.

Previous FirstDirection interpretation retained the angular original helmet itself; that is explicitly superseded. Neither the old pointed helmet design nor the original vector/faceted rendering is an invariant. Original files govern ONLY head yaw/pitch and shield plane/angle/occlusion. Existing sword geometry/length, slim body and distinct authored pose timing remain accumulated constraints.

- [x] Read current guidance and actual DD user 03/04, previous full production board, original Idle and Guard.
- [x] Search `darkestDungeon crusader armor helmet rear scarf`; supplied actual DD images remain stronger direct references than search fan art/mods.
- [x] Snapshot all twelve current production PNG/meta files and data/code hashes before work.
- [x] Create DD helmet/armor/garment with original shield/head angles in six authored combat poses.
- [x] Apply same character to portrait/HUD/button and existing camp selection composition.
- [x] Inspect actual DD 03/04 against all new poses for drawing, mood/design, palette/values and shape health; this is an internal comparison, not user approval.
- [x] Install twelve editable PNGs; all twelve metadata/canvas checks and 61 snapshotted gameplay/data hashes pass.
- [x] Import into existing Unity; combat/navigation 27 checks and outgame-start 32 checks, zero failures. Actual newly captured images inspected and copied into Runtime/.

## Reference roles

01–04 user actual DD images: design, helmet/cloth construction, selective hand ink and material/value authority. 04 shows the substantial ochre neck wrapping integrated with plates and tabard. 03 shows rear-side skull/hinge orientation and the back of the surcoat; do not transplant a front visor onto the back.

Original game pose PNGs: head direction and shield angle/occlusion only; original sword retained as accumulated equipment constraint. They do NOT dictate helmet shape, olive cloth, polygon planes, armor style or illustration aesthetics. For Guard the shield lies forward of the skull/chest, with the body and head overlapping its right edge and hiding the braced forward arm. Side-hung shield poses may show the exterior; no universal inner-face exhibition.

Current camp composition: preserve seated watchful attitude, existing scenery, placement and local fire lighting; replace original wedge/point helmet with DD coherent closed bascinet and matching armor/cloth. Avoid changing into a front-facing mannequin. Neck wrap is integrated into armor/cloth design with weighted broad folds, not an isolated orange square patch.

Built-in image_gen only; Python performs only uniform scale/padding/crops and review boards, never repaints or procedurally creates poses. Sources/prompts will be in Generation.json and installation hashes/transforms in Installed.json. All generation and installation scope is Warrior only.

## Corrections actually performed

The initial regenerated Idle/Guard still turned their visor toward image-right. Those two files were rejected, then their helmets were repainted as occipital rear views with no front visor, slit, vents or face silhouette. Four attack/ready sources were generated from the corrected rear identity and actual DD reference. The Guard head remains tucked forward beside the forward shield, with the braced left arm hidden by shoulder/shield rather than displayed overhead.

Attack and front portrait initially put the scarf tail on the wrong anatomical shoulder. Local image edits moved the single short ochre end back to anatomical LEFT across every image; front portraits display that end at image-right. Exact follow-up prompts are in Tail-Correction-Prompts.json.

Sword silhouette template registration enlarged Idle/Guard and lowered Attack. This framing was rejected before installation. Each entire sprite now uses only one uniform scale and translation, anchored at the original nape/neck; Framing-Review.jpg compares all original/new paintings on identical canvases. The DD helmet is shorter than the old pointed peak by design. No local scaling, mirroring, body warping, head rotation or procedural animation was introduced.

Comparison beside actual DD 03/04: retained muted violet/aged beige tabard, wrapped ochre neck cloth, cold iron with selective edges, irregular hand ink and connected dark joints. Rounded fitted plates replace the old planar costume. Shape review covered rear-only helmet construction, left shoulder/arm/shield occlusion, rigid shield rim/wood plane, straight sword/guard/grip connection and narrow waist. Camp selection retains its seated watchful composition and localized fire light. Prepared-Review.jpg is a static asset board, not runtime evidence.

Installed.json records all twelve production paths, exact sources, framing transforms and hashes. Ordinary PNGs remain independently editable; no GUID/importer geometry change.

## Fresh runtime evidence

Installation: 2026-11-03 00:40:35 KST. Unity acknowledged the fresh import at 00:43:09. Combat report/captures finished 00:44:41; outgame-start finished 00:45:21. These timestamps are newer than installation; previous FirstDirection captures are not used as verification. Runtime/Evidence.json stores thirteen screenshot hashes and capture timestamps.

- actors: 27 checks, zero failures; B1/B2/B3 navigation PNG binding, six authored poses including both swing directions, root unchanged during the four ordinary poses, return to original class/chapter1.
- outgame-start: 32 checks, zero failures; title/options, new Warrior portrait/button/selection painting, actual Start button enters the saved playable scene with Warrior. Tests ran serially in the existing Editor, with no extra Editor or balance/DPS suite.
- Actual captures show the rounded steel occiput and nape in all six combat poses, without a face visor appearing on the back. Guard shield remains forward-left, behind/occluded by helmet/left shoulder. Selection shows the matching DD helmet and integrated neck wrap in the retained camp composition.
- Existing combat framing places the lower actor behind the spell slots and clips the lower body at the bottom edge, as in the baseline captures. This art correction preserves that serialized framing; full lower-body combat readability is not claimed. Equipment/anatomy are additionally inspected in the full PNG and static framing boards. No physics, damage, guard timing or balance change was made or validated.
- Native desktop pipe was unavailable after resume; the existing Unity Editor capture hook supplied the actual runtime screenshots instead. Final status confirms Play mode stopped.

Final PNG, unchanged meta/canvas and sixty-one gameplay/data hash checks pass after runtime verification. Review is internal evidence of the performed correction, not a claim of user aesthetic approval.

[Production PNG paths and hashes](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/DDDesignOriginalAngles/Installed.json)

[Built-in image_gen prompt set](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/DDDesignOriginalAngles/Generation.json) · [Exact local scarf correction prompts](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/DDDesignOriginalAngles/Tail-Correction-Prompts.json)

[Actual runtime contact sheet](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/DDDesignOriginalAngles/Runtime-Review.jpg) · [Original/new static framing](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/DDDesignOriginalAngles/Framing-Review.jpg)
