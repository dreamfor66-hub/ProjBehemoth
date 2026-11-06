# Placed-room audit — scoped correction complete

Previous visual acceptance is superseded. 117/0 described code-rule checks, not whether an object belongs in the room. No new approval is inferred from compilation, native sprite ratio or neutral RGB assertions.

## Evidence and failures before correction
Opened actual DD `Images/01-DarkDungeonCombat.jpg`, selected `ApprovedDirection/B1-Approved-InkAndPalette.png`, and complete previous Unity captures in `../SixFixes-2026-11-02/`. Three independent read-only audits plus root review agree:
- Side entrance paintings float/proud of the wall, replacing directional masonry with freestanding rectangular portals. Frontal pointed openings and side rectangular architecture do not depict one structure.
- B2 side jambs retain warm ochre baked highlights against cyan-lit room masonry. Achromatic multiplication alone cannot correct source-material lighting.
- Side facades add tiny repeated bevel/rivet/crack detail and thin outlines against the room's broad selected ink masses. Repainting more isolated doors is not the correction.
- Root fixture's detached stone slab/rubble does not establish wall growth.
- Suspended lever receives a floor-level support because the existing Switch placement helper was never used.
- Wizard-first and dog Side sources face LEFT while their Front sources face RIGHT. The shared front/side gaze field and self-referential tests concealed this.

## Implemented correction
- Preserve actual installed directional masonry; fit authored front leaf UV regions inside its derived aperture. No replacement stone-frame PNGs or background repaint.
- Derived neutral exposure follows the actually displayed room painting and screen-side masonry region; never multiply neighboring material RGB into objects.
- Author side gaze independently; preserve compass/rear semantics and inward mirroring.
- Raise suspended attachments using the shared existing Switch rule.
- Replace root slab/rubble with registered normal/harvested root-only reliefs projected onto actual masonry.

## Actual final review coverage
Actual Unity captures, not pixel mockups: B1/B2/B3 × base/both ordinary variants × front/left/right doors; B1 attachment variants and all living views; all-three-act normal/harvested root in its actual event theme. Changed guard/wizard three-view drawings and mechanism front additionally received99actual contexts across all acts and ordinary variants. Perspective/junctions/grounding AND light/material identity AND selective ink/detail scale were compared in complete rooms against actual DD04/03 and approvedB1. Structural assertions are explicitly not the visual verdict.

## Correction and second composed review
- Door leaves now occupy the existing room aperture. All replacement stone facades are bypassed; original directional stone silhouette, color and ink scale remain in the room. No background PNG was repainted. Front leaf crop preserves crossed swords/double-lion hardware/ordinary lock identity.
- Independent audit opened all81 door compositions (nine actual-capture contact sheets plus full-resolution checks). It found a further composition failure: navigation plaque covered the frontal lion/crossed-sword emblems. Corrected the shared navigation layout to move plaques outside actual door bounds, not a per-door authored offset. Actual second-pass front and side captures expose the emblem without widening or moving the wall opening.
- B1's right aperture remains physically narrow in the unchanged room drawing. Do not widen a wall leaf independently to fake a frontal emblem. Existing door hover and new navigation hover use localized explicit elite/boss context for decision readability.
- All15 living subjects'45 authored front/side/rear sources were opened. Two side directions differ from their front direction; independent side authoring corrects those cases. Fifteen living subjects ×4 actual composed views captured. Rear semantics remain rear, not a forced frontal repaint.
- Root slab and rubble removed in new editable normal/harvested front relief images. Shared projective mesh follows the wall's vanishing lines. Actual first composed review found lower root tips intruding onto floor; corrected shared non-suspended relief support by+.04 room height. Second captures show tips above wall/floor junction, with actual wall visible through gaps; harvested geometry remains registered.
- Wall mechanism uses front relief projected onto the actual side-wall plane and the existing suspended mounting rule, rather than a differently angled freestanding side plaque. Debug fixture now removes its false passage before capturing it on an intact wall.
- Neutral local exposure is derived from actual installed room painting and left/center/right masonry midtones, including event themes/interiors. Door frame exposure uses the ratio to base wall exposure; wood/red/gold are not painted with neighboring stone RGB. This removes incompatible warm replacement jambs under B2 cyan lighting, not merely a gray-RGB assertion.

## Verification history (not art approval)
First pass:1521 checks,0 failures,186 actual Game captures. Visual review still failed plaque occlusion and root support. Second pass:1602 checks,0 failures,186 captures after corrections. An independent code review found the plaque assertion excluded all actual prefab buttons (`arcade:1`); that assertion is not valid evidence. Subsequent1791 removes the exclusion and verifies actual inspectedCount>0 and elite/boss hover enter/exit. Drawing rerun935/99 passed source mapping but a visual audit still found the rear wizard map clipped by navigation. Final shared navigation correction protects opaque living artwork/props with minimum horizontal movement inside the screen, avoiding other door/living artwork; the original door-only behavior remains. Final live runs:1911/0/186 and1079/0/99. All9post-correction rear wizard frames were reopened full-size and show the complete map/compass. No full DPS/balance suite, no second Unity instance.

## Final scoped visual findings
- Perspective/composition: original directional masonry forms the door opening; leaf imagery stays inset, not a freestanding replacement portal. Wall reliefs follow the room vanishing lines, roots terminate above the seam, suspended iron attaches above ground. Living feet/props retain appropriate support and depth scale. Navigation no longer covers door emblems or NPC-held maps.
- Light/material color: cold B2 masonry no longer receives a mismatched ochre replacement frame. Door red/gold/black and mechanism charcoal/leather remain their own materials under neutral local exposure. Actual base/variation RGB and linear-luminance patch comparisons are recorded in `PlacedColorMeasurements.md`, not substituted by a neutral-tint assertion.
- Ink/detail/emotional character: the guard's white anime eye/youthful clean face is replaced by an exhausted adult face with connected brow/neck shadows. Wizard cape drawing replaces repeated small clean highlight facets with larger connected ink folds and selectively irregular edges; old-man identity, inward map-reading intent and equipment remain. The mechanism no longer brings a miniature khaki stone frame or dense small bevels into the room. At actual room size, these installed corrections do not introduce a separate fine-detail/line-weight scale against selected B1/DD references. Angular cloth ends remain; this does not claim a total redesign/approval of every preexisting NPC/player illustration.
- Geometry integrity: front/side/rear gaze and hands-to-map/compass contacts were compared against originals; rear's accidentally duplicated front neck pin was removed before final import. A raw image-view halo was traced to hidden RGB with alpha0, not falsely treated as rendered glow; final actual rooms have no halo. Original PNGs/meta are backed up and production sprites remain independently editable PNGs with the original GUIDs.

No known failure from this scoped review is left uncorrected. Coverage is the declared matrix, not all possible event/prop combinations, real-device aspect ratios or aggregate run balance. The existing Editor returns to MainGameScene/edit/clean with no queued capture.
