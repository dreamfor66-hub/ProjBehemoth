# Scope and provenance

> SUPERSEDED VISUAL ACCEPTANCE: user rejected the placed-room review. Independent actual-image re-audit found failures that117 functional assertions did not cover. Historical production and balance facts below remain evidence, not current art approval. See ../RoomComposition-2026-11-02/.

All eight supplied screenshots inspected. Actual references opened: `Assets/Art/References/DarkestDungeonVisual/Images/01-DarkDungeonCombat.jpg` and `ApprovedDirection/B1-Approved-InkAndPalette.png`; Art/AGENTS.md and STYLE_GUIDE.md apply. These are references, not replacement release artwork.

## Door production
Built-in imagegen; three separate transparent edits. Inputs for each: its existing frontal PNG, approved B1, actual DD reference above. Original frontal textures and GUIDs preserved. New ordinary editable PNGs:
- `Assets/Art/World/Exploration/T_UI_World_엘리트입구_측면.png`
- `Assets/Art/World/Exploration/T_UI_World_보스입구_측면.png`
- `Assets/Art/World/Exploration/T_UI_World_잠긴문_측면.png`

Final prompt set: redraw ORIGINAL objects flush along a steeply receding left wall, about68–72 degrees oblique, NOT a broad freestanding portal or a squeezed/sheared frontal painting. Near jamb taller/lower, far jamb shorter/higher; lintel down-right and threshold up-right toward same room eye-level vanishing point. Actual alpha, no halo/background. Preserve crossed swords/red cloth (elite), double lion rings/red panels/dull gold (boss), plain wood/two iron bands/key plate (ordinary). Broad selective hand-ink contours, contiguous black shadows, restrained charcoal palette/original identity, sparse broad shading; no extra detail/noise. Original prompts remain in this chat's imagegen calls; output path provenance is in Progress.md. Initial broad40-degree candidates failed composed review and are not bound.

Native image aspect is preserved. Frontal leaf remains clipped into the original frontal aperture. Side complete-frame art replaces its original opening overlay and is never projectively remapped. Height derives from the front opening and the shared floor-depth rule; alpha-derived footprint defines grounding. Left/right share a mirrored physical painting, eliminating the 0.013/0.046 extracted-opening-width asymmetry.

Wall-mounted root attachment retains original side PNG; explicitly authored right-wall orientation was corrected independently of NPC gaze. NPC compass/rear semantics remain unchanged; only image mirroring follows screen-side inward orientation.

## Growth and merchant budget
Shop inventory has one designer-editable price multiplier, default5, applied to potions/perks/relics. Offers freeze the actual displayed/charged price on initial stock creation. Example Warrior perk35→175G; slot relic65→325G. Gold supply unchanged; first-shop affordability is intentionally lower.

Prior acquisition target remains an expectation, not a guarantee: per act before boss, perk6 levels+1 goddess+0.5 NPC/event+8×0.28125 loot+0.25 merchant=10; relic1 chest+0.25 NPC/event+8×0.075 loot+0.15 merchant=2. First-act boss contributes the third acquired relic, excluding starting relic. Merchant rates and route assumptions remain unmeasured. Independent loot replaces the lowered merchant expectation, not a guaranteed compensating grant. No encounter-health/DPS tuning or B2/B3 monster data changes.

## Acceptance
Second actual Unity matrix:87 checks,0 failures. Initial84/0 did not establish art acceptance; its broad door images failed composed review and were replaced. Steeper final side planes have readable physical depth instead of squeezed emblems, preserve native aspect and sit within the side-wall bay; the right door is no longer a thin sliver. Root side orientation now points into the room on both walls rather than exposing the backing toward the aisle. NPC rear paintings retain rear semantics while facing inward. Color multipliers are achromatic, so red/gold/wood identities stay intact across acts. Full base/background and authored frame paintings remain unchanged.

All18 side-door screenshots opened. Further inspection found B3 thresholds floating: the code moved a door from authored wall-support x to extracted-aperture x without updating floor y. Correct shared rule now projects y along the wall-floor line through the shared vanishing point before deriving height. B3's existing authored side supports were also corrected from(.275,.32)/(.735,.32) to(.275,.30)/(.735,.30) against the actual masonry footing. No extra duplicate editable ground coordinates.

Final117/0 matrix and actual B3 six-side recheck confirm the correction. Compared final complete scenes with actual DD and approved B1: broad black shadows and sparse large material planes, severe dungeon design, restrained local warm/cold value structure and material hues, upright/native-aspect emblem/jamb geometry checked together. Scoped placement/door acceptance only; not a new approval of every preexisting painting or a substitute for user approval. Independent rear-facing authoring corrects unfolded-book wizard/priest/spined-beast left-looking rear originals while their side/front originals remain right-looking. Final rear renders face the room interior; original paintings remain unmodified.

Screen captures are actual Unity renders, not mock composites. Physical mouse feel across hardware and full-run economy/balance remain unmeasured.
