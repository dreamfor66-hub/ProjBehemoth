# Warrior Idle — restore material colors without regeneration

User correction: excessive regeneration made the resource too bright relative to the original. Scope is color/value correction of the currently installed Idle only. No pose, weapon angle, contour, detail, alpha, canvas, importer, GUID, other state or portrait changes.

The same pre-task original used throughout this work is the COLOR reference: ../WarriorIdleRelaxed-2026-11-06/Before/Idle-Tight.png. Its rejected old hand pose is not a pose reference. Actual DD Crusader 03 was opened beside the full result for the drawing/design/value/geometry review; no new stylistic repaint is performed. The immediate pre-grade pose remains exactly the same pixels spatially and is not re-evaluated as user approved.

No image generation was used for this correction. ColorRestore.cs applies a deterministic pointwise RGB material grade using reference/current material median RGB ratios, with smoothly blended color weights, protected dark ink and protected small steel speculars. analyze.py is read-only image analysis and writes only numeric JSON. prepare.ps1 writes prepared PNGs using System.Drawing; install.ps1 copies the verified prepared files without resizing/repainting. Master.png is the equally graded full-resolution master. Both existing production PNGs are graded directly, so their geometry and previous import framing cannot drift through another generation/resampling cycle.

Measured source/current RGB material medians (before correction):

| Material | Pre-task reference RGB | Brightened candidate RGB |
|---|---|---|
| Steel | 142,138,137 | 155,147,145 |
| Ivory cloth | 193,176,162 | 221,198,179 |
| Slate cloth | 64,68,78 | 80,90,102 |
| Leather | 159,107,74 | 162,111,80 |

Prepared.json records the derived channel gains and preparation; MaterialStatistics.json records full samples/quantiles. This is a material-color match, not one global exposure reduction.

Independent pixel verification in Verification.json: both production sizes unchanged, alpha identical at EVERY pixel, original ink RGB (visible pixels with max RGB <=48) identical, entire <=48 ink mask identical. 320254 World pixels and 22612 smaller-source pixels change RGB only. Install hashes match the verified prepared bytes and both original .meta files match their backups. The 18 protected Warrior files/metas still match previous hashes. Before/ contains both complete pre-grade production files and metas. Color-Comparison.png shows the unmodified color-reference pixels and before/after versions on the same background; it is a review layout, not generated evidence.

Runtime evidence: Runtime/Runtime.txt and captured existing-Editor frames. The probe imports the corrected PNG, displays Idle and checks Guard release/Ready cancellation restoring it. The translated review frame only exposes the lower arm at unchanged game scale, is restored before input checks and is not shipped framing; the camera intermediate excludes overlay TMP text. No scene/gameplay/balance changes or DPS suite.
