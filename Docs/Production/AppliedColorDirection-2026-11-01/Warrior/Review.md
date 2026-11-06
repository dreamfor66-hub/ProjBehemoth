# Warrior — applied color correction, 2026-11-01

Installed nine production PNGs listed in `Installed.json`: five remaining authored combat paintings (Ready, Attack, Guard, ReadyLeftToRight, AttackLeftToRight), WorldPortrait, Card, Selection and its derived HUD crop. Root had already installed and reviewed Idle in the actual three-act GameView before this scope began. This work did not alter Idle, other characters, native Sprite assets, import metadata, presentation/gameplay data, code, input or tuning.

## Inputs and retained design

The unchanged originals in `Before/` are the sole authority for the drawing, poses, sword length/tip/width, grips, shield position and all approved camera/occlusion relationships. Material exposure references were the newly installed Idle and B1 scene, alongside the user's actual DD screenshots 01 and 03. The original EV Ganin references 01 and 03 were opened to check broad form/ink language; their drawing was not substituted for this character.

The five combat corrections retain the right-hand sword and left-hand shield, user-authored blade projections and short shoulder mantle. The ordinary Attack still hides its sword hand behind the torso; the separate left-to-right pair retains its own original hidden Ready hand and visible extended Attack hand. Each is a distinct authored painting; no pose is simulated by code or copied from Idle.

Portrait and Card retain the front visor as a quiet single face, its original black opening, rivets and major shoulder/cape contours. Selection retains the seated warrior, bench, grounded boots, hand resting on the sword, shield, tent, palisade and twilight landscape. Its lower material/sky values keep the local fire warm without yellowing the whole image.

## Rejections and correction

- Portrait/Card v1 from the interrupted generation introduced an extra large triangular visor face. Rejected; these PNGs were never installed in this scope.
- Portrait/Card v2 removed that triangle but introduced surface mottling. Rejected before installation.
- Portrait/Card v3 returns to quiet broad surfaces and original planar divisions. This is the installed pair.
- The five recovered combat candidates and new Selection were directly compared to their originals. Retained broad color-plane structure and contour density; darker neutral steel, olive cloth and leather reduce the prior light/casual appearance. No new architecture, grime, hatching or added jagged contours were requested or accepted.

Generation prompts and selected paths are saved in `Generation-01` through `Generation-04`, `Recovered-02` through `Recovered-04`, and `Selected.json`. Built-in imagegen was used for painting edits. Python performed only uniform mechanical framing, the specified same-source HUD crop, comparisons and integrity diagnostics; it did not recolor, paint or blur the images.

## Verification and limits

`Review/Warrior-*-Compare.jpg` contains the directly inspected original/corrected comparisons. Combat comparisons include fixed-placement source compositions on the new B1 background; these are explicitly labeled as source compositions, not GameView evidence. Canvas sizes and all nine original `.meta` hashes were preserved. Combat alpha-bound alignment drift is below 0.008 of the original canvas dimensions. Bounds and alpha-IoU diagnostics do not substitute for the direct grip/occlusion review.

`Installation-Verification.json` records the actual installed production hashes, unchanged canvas/metadata and before/after broad nonblack material luminance diagnostics. The luminance summaries are descriptive, not a universal DD acceptance threshold.

Actual Unity imports, native Sprite binding, pose transition/framing, UI display and three-act scene verification remain root's serialized runtime scope. No Unity or computer-use session was launched by this agent. Do not report the overall art task as complete from this PNG installation alone.
