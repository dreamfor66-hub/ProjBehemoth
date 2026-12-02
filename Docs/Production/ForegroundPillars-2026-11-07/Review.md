# Whole foreground pillars — 2026-11-07

User request: extract each entire foreground column from its installed background, retaining the identical object and pixels; use ordinary independently editable PNG Images above doors. Remove the procedural background-crop graphic. Preserve the installed backgrounds, gameplay/data tuning, and existing work.

- [x] 30 installed room paintings identified: base, variations, camp, boss and event interiors; wall-mark sprites excluded.
- [x] 60 separate transparent PNG files under Assets/Art/World/Foreground. Whole shafts and projecting plinths retained; contours reviewed on gray, surrounding wall/floor trimmed.
- [x] Original RGB copied without resampling, generation or repaint. All source background SHA256 values unchanged; see Manifest.json and PixelVerification.txt.
- [x] Removed RoomPillarOcclusion and its per-frame UV mesh / sibling-order mutation. Two ordinary saved Image children replace it in MainGameScene and Angular01_Main.
- [x] StageBackdropView chooses the pair associated with the actual visible background; hides unsupported paintings and copies the same scene tint.
- [x] Normalized placement is derived from the source crop rectangle, hidden from the designer; PNG references use the existing Odin TableList workflow.
- [x] Snapshot comparison: only the backdrop child list and StageBackdropView component changed among pre-existing scene objects; the replaced crop object was removed and two standard Images added. Other unsaved/staged work preserved.
- [x] Final runtime verification: 123 checks, 0 failures, 30 actual Unity Game captures at 2560 x 1440. Whole shaft/plinth coverage: 2,278 left + 2,536 right samples per painting, max RGB delta 0 with doors added behind. Overlay/off registration: max RGB delta 0 for every background. Editor restored after scoped testing.

Review evidence: user attachments (Temp/codex-clipboard-e840917c-d17c-4fd0-a5e9-ed0da7b0f83b.png and d4186f5b-5262-42d5-a7a3-ffc41add093f.png), actual installed room paintings, and Assets/Art/References/DarkestDungeonVisual/Images/03-ColdRuinsCombat.png opened directly. Extraction preserves the existing drawing/design, palette/value and geometry exactly; this does not re-approve unrelated existing art. Full cutouts and actual game composites reviewed separately.

Verification history: the first center-only alignment probe was insufficient. Whole-shaft/plinth checks exposed zero-sized placement from JsonUtility Rect field deserialization. Replaced the JSON boundary with explicit x/y/width/height fields converted to Rect, with nonzero validation before installation. Invalid earlier logs are retained as history and are not acceptance evidence.

Pixel registration: root HUD Canvas is pixel-perfect. Independent crop rectangles rounded their edges differently, causing up to 11 RGB levels of difference in the initial overlay/off probe. The decorative pillar container now uses a standard nested Canvas with pixel-perfect override off, and ordinary Images register to the background Image.GetPixelAdjustedRect. No mesh clipping, texture sampling, per-door crop, or input interceptor was added.

Final source/scene audit: all 60 PNGs preserve the exact source RGB, all 30 background hashes unchanged. Snapshot-based YAML comparison confirms only the existing StageBackdropView component and background child list changed; old crop object replaced by the decorative Canvas and two ordinary Images. No tuning assets or unrelated scene objects changed by this installation.
