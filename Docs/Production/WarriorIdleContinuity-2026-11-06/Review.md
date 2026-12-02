# Warrior Idle continuity correction — 2026-11-06

Only the two editable Warrior Idle PNGs were replaced. Production GUIDs,
importers, animation library, camera framing and other pose paintings remain
unchanged. This is a correction for continuity with the existing Warrior set,
not approval of a new character style.

## Cause and correction

The prior pose edit made the existing Warrior paintings secondary inputs.
The resulting Idle acquired a taller, flatter-rendered helmet and different
material rendering. The preceding color-only change did not repair those
differences. Before/After Play captures and the original PNGs show this.

One built-in imagegen edit restored the body's rendering from the pre-edit
Idle and current Ready painting, retaining the supplied rear pose. [Exact
prompt](Prompt.txt); raw output: [Generated-Body.png](Generated-Body.png).
Input roles are specified in the prompt. Original user pose images and actual
DD Crusader art were supporting inputs, not replacements for the existing
Warrior identity, proportions or palette.

The generated helmet was discarded. The original pre-task helmet RGBA pixels
were restored at native size, translated 40 source pixels downward to meet the
current pose's neckline. No resampling of the restored helmet occurred.
A short scarf material join connects the original head to the edited body.
The accepted arms/equipment silhouette is preserved from the preceding Idle.
The source body received a restrained material RGB correction; this happens
before native helmet restoration. See prepare.ps1 and PreserveNative.cs.

## Visual review

Compared the whole result with the original Idle, existing Ready/Attack/Guard,
the supplied rear pose and actual DD `WarriorKnight/03-User-Knight.webp`.
The corrected helmet uses the original drawing, physical size and colors.
The body again has broad matte gray planes, slate-blue cloth, ivory scarf and
brown leather rather than the preceding smoother, differently colored facets.
Large ink shapes and separate material planes remain readable. The wrists,
closed shield grip and oblique shield retain the supplied pose. No limb warp,
pose tween, per-state tint or per-state scale adjustment was added.

## Existing Unity Editor Play check

Before and After both ran through actual production Begin/Move/End input:
Idle, Guard, return to Idle, and Ready/Attack/return for all four directions.
Both completed with zero functional assignment/frame-check failures. These
checks alone are not an art-quality verdict; saved frames were also opened
and compared visually.

- [Actual Play comparison](Play-Comparison.png): fixed identical screen crop,
  no head-size normalization or actor repositioning.
- [Other directions](Play-Directions.png).
- [After runtime log](After/Runtime.txt), [rendering values](After/Rendering.txt).
- [Full Idle raster frame](After/Idle.png).

Raster captures omit the separate TMP text overlay. The normal skill panels
remain visible and occlude part of the player; source-art review additionally
covers the entire drawing. No HUD or camera changes were saved for inspection.
All states use image size 960×1020, local scale 1, tint white and framing zoom
1.5. The restored Idle helmet now shares the source set's size and painted
surface treatment; pose-specific head position/yaw remain distinct.

[Verification.json](Verification.json) confirms original helmet pixel equality,
body/equipment alpha preservation below the neck, unchanged other World pose
paintings/importers, and final PNG dimensions/hashes. Combat preview importer
hash remains 893bd47b406b2142247b2168f0aef89ebe2bad6d0442de1d5c504c48ca1bf4e4.

Final installed assets:

- Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png
- Assets/Art/Characters/Combat/Warrior/T_Sprite_Character_Warrior_Idle.png

No balance or full-system suite was run; neither was in scope.
