# Six fixes — scoped verification

## Environment and method
Existing Unity6000.0.59f2 MainGameScene, no additional Unity instance or background DPS/full-run suite. Production GameFlow debug inspection builds real room graphs. Actual Button pointerClick events and production CombatInputController.Begin/Move/End run across real frames. Practice monsters are runtime clones; production monster tuning is unchanged. Captures are actual1920×1080 Unity renders, not composites.

## Matrix
| Requirement | Evidence |
|---|---|
| Warrior starts only 열참, three slots | Live run Spellbook count1, selected skill, slot capacity; HUD capture |
| Simple slash + major impact | Right stroke past target: damage/MP, heavy2.4× visual ribbon, shake14/0.2s, single9% fading flash; ends/restores; miss has no impact flash/shake |
| Merchant prices5× | All typed categories, stable revisit stock,126G cannot buy175G perk, exact displayed charge, sold-out/no second buy; Shop-5x.png |
| Growth expectation preserved as assumptions | Act budgets compute10 perks/2 relics with reduced merchant and increased independent loot; no guaranteed makeup reward or full-run economy claim |
| Wall doors and attachment geometry | All3acts×3doors×3views plus18 side floorline checks; native aspect side paintings, original front regression, root left/right orientation |
| Secret search pacing | Real hidden passage: first/second/third flavor texts, repeated12 clicks+direct callbacks cannot advance early,2.6s gap, real fragments, exact wall restoration, final discovery |
| Lighting without material-color pollution | Achromatic RGB exposure in every tested door view; warm/cold room mood remains authored; no surrounding material RGB tint |
| Inward NPC orientation | Original issue3subjects plus3opposite-rear exceptions,4views each; independent authored rear facing and preserved rear-approach semantics |

## Iteration record
- First84/0 functional checks did not establish art quality.40-degree side paintings failed composed review as broad freestanding portals; rejected.
- Second87/0: stronger68–72degree authored side paintings preserve actual3D emblems; root orientation saved on loaded asset. Further all18-side review found B3 floating thresholds.
- Third105/0: common wall-floor perspective recomputes y when aperture x differs from authored support x. Latest B3 supports receive an intentional.32→.30 footing correction in existing editable FloorArtwork data.
- Rear-source audit found unfolded-book wizard/priest/spined-beast rear paintings turn LEFT while side/front turn RIGHT. Independent rear-facing metadata added; no gameplay item-name branch.
- Final117-check matrix:117 PASS,0 FAIL. Actual final B3 six-side-door captures show corrected footing; all3 opposite-rear captures face inward with rear semantics intact. Original issue NPC views, root left/right, ordinary/elite/boss door fronts and sides, shop and secret clues/particles were reviewed in composed renders against the actual references. Top navigation now reads localized 스킬.
- Final editor status:playing=False, scene=Assets/Scenes/MainGameScene.unity, dirty=False, legacySpellbookLabels=0. No pending verification request or extra Unity instance. Scoped diff whitespace check passes; Unity compile succeeds (preexisting RewardPopupView.animation warning remains).

## Limits
These are targeted live runtime checks, not physical-device input certification, broad DPS comparisons, or measured full-run merchant/loot statistics. Growth purchase/route assumptions remain intentionally visible in ActGrowthBudget. Prior user edits and original front art preserved. No claim that every preexisting illustration has newly passed DD art acceptance.

## Art provenance
See ArtAndBalance.md for built-in imagegen inputs, final prompt set, saved editable PNG paths and actual DD/approved B1 references. Initial failed candidate outputs are not bound to the game.
