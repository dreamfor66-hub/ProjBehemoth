# Current world/NPC/popup art audit — 2026-11-01

**Gameplay-path correction:** 18 events are eligible and 8 excluded. Explicit Exploration settings + eligible events + their used forms resolve to 33 gameplay RoomObjectData assets. Of the 152 audited PNGs, 110 have an eligible gameplay path, 6 are active camp cutouts hidden by the current room interior, 26 are serialized/catalog references only, and 10 have no scene-root path. All five mismatched Mirror/Pilgrim consumers are excluded events, so they are retired evidence rather than a production queue. Pixel AdventurerCamp is independently active through the Camp facility, not through RandomEventData. See Activity.json for exact paths.


Read-only production audit. All 152 current PNGs were opened through 13 newly generated source boards. Actual new three-act background captures, DD01/DD03 and root Runtime/objects/Contact-1..6.jpg were also opened. No production painting, metadata, data or code was changed by the audit. Originals and original meta files are backed up under Before/.

Current inventory: 40 RoomObjectData assets, 38 scene-root reachable; 151 Exploration-folder PNGs, 12 room backgrounds excluded from this object audit, leaving 139 world-source PNGs. Event and scene popup consumers resolve to 28 unique PNGs. Companion/merchant dependencies bring the unique audited scope to 152 PNGs, 142 scene-root reachable. Source B1-Walls is also referenced as the hidden wall; it is background context already handled upstream, not a separate object repaint. Graph reachability is a conservative serialized-use indication, not a guarantee of event eligibility or rendering visibility.

## Immediate priorities

- **P1 — Core Goddess stone** (099, 100): Source stone is yellow-green/beige; actual B1/B3 GameView confirms warm mismatch against neutral wall. Color/value retouch of original large stone planes; preserve drawing, bowl, face abstraction, silhouette and camera.
- **P1 — Core Fountain stone and water** (089, 090, 091, 092, 129, 130): Actual GameView confirms warm brown basin/pedestal and dense alternating small stone contrast; source water has high white/cyan contrast. Neutral charcoal stone/material value edit; retain local cool water, no new chips/facets/noise. Keep six independent camera/state paintings and matching support.
- **P1 — Core Chest metal and wood** (079, 080, 081, 082, 083, 084): Broad uniform pale metal bands and warm wood read as an isolated inventory button. Source/RGB/linear composites show residual contrast. Subdued charcoal-brown wood and broad unlit gunmetal; preserve six independent camera/open-state paintings, hinge and base size.
- **P1 — Recovery hound world/combat/icon** (002, 003, 004, 005, 013, 029, 030, 031): World/combat identity is consistent adult hound, but pale fur/black spines compete with the new quiet scene; navigation camera and stale derived geometry must be checked before repaint. Hold until root actual camera test; synchronize all roles as one adult recovery hound. Reduce broad fur value/chroma contrast without adding strands. Derive icon from matching identity.
- **P1 — Camp popup** (010): Active MainGameScene.campIllustration is still a pixel illustration; current ink room/actors cannot match it through a color retouch. New matching ink illustration required after room/object anchors; retain camp narrative/content. Do not re-install an older rejected painting.
- **KEEP-RETIRED — Retired popup content mismatch** (011, 012): The ink paintings themselves are coherent, but all five serialized event consumers depict unrelated reconstructed encounters. All five events are excludedFromRandomPool:1; no active call path was found. Record stale retired bindings only; do not generate replacement art or treat scene/catalog references as active gameplay. See PopupMismatch.json and Activity.json.
- **P1-CROSSSCOPE — Related merchant combat variant** (006, 007, 008, 009): Hood/pack links to merchant, but bright green body, broad ivory mouth/tongue and comic collapsed pose remain more casual than the NPC/world mood. Coordinate with monster owner. Original world merchant must remain identifiable. Do not duplicate simultaneous editing in this object scope.
- **P1-CROSSSCOPE — Related banner beast world variant** (059, 060, 061, 062): World creature must track its actual combat creature; pale spikes/claws and segmented body are more contrasted than the new scene. Coordinate with monster owner before repaint; no extra spikes, chips or tiny armor facets.
- **KEEP-INACTIVE — Inactive legacy portraits and objects** (001, 026, 027, 028, 050, 051, 052, 138, 139, 140): No MainGameScene/OutGameScene asset-reference path found. Includes unused realistic dog portrait, old seated scholar/sleeping guard and old cursed-safe used chest art. Do not regenerate/install/delete during active production without a separate dynamic-use check.
- **KEEP — Merchant existing hood** (053, 054, 055): Dark hood conceals face, large internal blacks and restrained mantle/bags remain coherent on raw and RGB/linear three-act compositions. Keep after root new neutral-cast check. Do not turn merchant into an old unhooded kind man or add costume detail.
- **KEEP — Recovery bandit** (063, 064, 065, 066): Dark clothing and hood, broad muted leather, spare blade/rope read clearly without high chroma or excessive surface detail. Keep original form/palette, synchronize only if the corresponding combat identity changes.
- **KEEP — Organic fruit wall** (093, 094, 095, 096, 097, 098): Low-chroma root/stone mass and limited red focal fruit are coherent. Material wood warmth has a cause; no bright artificial pot. Keep subject and large planes, verify adjacent wall after neutral cast. Do not add root teeth or tiny rubble.
- **KEEP — Drain aftermath and dark iron safe** (119, 120, 121, 135, 136, 137): Current reconstructed dark iron safe/drain uses broad quiet dark surfaces, distinct meaningful aftermath and restrained stone highlights. Keep current original source; do not revive the orphan older chest with the money bag.
- **KEEP-HIDDEN — World camp cutouts** (073, 074, 075, 076, 077, 078): These sprites are scene-root referenced, but RoomObjectData.roomInterior and existing Floor.campInterior make RoomObjectSlot.UseInteriorPainting hide them in normal navigation. Do not spend a repaint batch on hidden cutouts; active room backgrounds were handled upstream. The active camp popup remains P1.
- **KEEP — Small key** (107): Small low-area gold key can retain a readable material highlight; a universal dark filter would erase its discovery affordance. Keep unless actual current-size GameView shows a glow/halo problem. No new icon-like flare.

## Tint and runtime caveats

ExplorationView.Add passes Floor.objectIllumination into RoomObjectSlot.Bind, which multiplies Image.color. At audit capture the derived values were B1=(.667,.625,.552), B2=(.621,.671,.713), B3=(.630,.567,.518). B1/B3 can move an otherwise neutral object toward warm brown/yellow. Root is revising chroma while retaining derived exposure; this is separate from fixing intrinsically yellow source stone. Shared front PNGs are also used untinted in event popups, so a PNG that only looks acceptable under a dark colored multiplier does not finish the job.

22 QA-only local-context boards show raw source, direct RGB product and linear-light product on each new act background. Project ActiveColorSpace=1. The two products bracket the Canvas/material transfer; neither is claimed as an exact Unity screenshot. Root actual GameView is authoritative. Composition scales use source geometry/displayHeight where available and approximate authored sockets; no claim of final actor occlusion, shadows or doorway mesh is made. No tinted QA pixels were written into production.

The hound had a concrete stale-geometry mismatch: actual current 길동무_Idle alpha180 bounds are [185,5,1416,1003]/1536x1024 (width≈.801,height≈.975), while the cached Data_Companion bounds width was ≈.301,height≈.975. Attack actual alpha is [8,59,1515,988], while the cached geometry was also narrower/shorter. Root refreshed automatic geometry and confirmed the actual near-ground companion presentation. No data patch was made by this audit.

## Retired popup content mismatch

Mirror is bound to 날이 아니라 버릇을 간다 (portable-anvil artisan), 내일의 한숨 (small carrier box), 두 번째 맥박 (broken medicine container/root), and 소리 나는 쪽을 받쳐라 (overturned bell cart). Pilgrim is bound to 문이 이름을 틀리게 부른다 (small stone mask). The paintings do not match these premises, but all five events are excludedFromRandomPool:1 and no active follow-up call path was found. These are stale retired bindings, not replacement-art tasks. Full exact current asset/line/role/eligibility references are in PopupMismatch.json.

Pixel camp is active: MainGameScene.campIllustration references AdventurerCamp, WorldArtwork.arcade is 1, Camp rooms call ShowCamp from GameFlowController/ExplorationPresentation, and CampPresentation passes CampArt into the choice/result modals. It is not gated by an excluded RandomEventData.

P2 includes eligible NPC ivory/purple/blue/mustard materials and remaining eligible pedestal/table/paper/prop families. It is a contextual correction queue, not an art pass or an instruction to redraw every source. Faces, meaningful equipment, object teeth and distinct event silhouettes must not be changed to invent darkness.

## Complete per-PNG checklist

| ID | Priority | Actual use | Current PNG | Direct / story consumers |
|---:|---|---|---|---|
| 001 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/Characters/Companions/T_Sprite_Character_TrailDog_Portrait.png |  |
| 002 | P1 | eligible-gameplay-path | Assets/Art/Combat/Lore01/T_Sprite_Character_길동무_Attack.png | Assets/Data/Characters/Companions/Data_Companion_회수견.asset; Assets/Data/Presentation/Animations/CompanionDog.asset |
| 003 | P1 | eligible-gameplay-path | Assets/Art/Combat/Lore01/T_Sprite_Character_길동무_Idle.png | Assets/Data/Characters/Companions/Data_Companion_회수견.asset; Assets/Data/Presentation/Animations/CompanionDog.asset |
| 004 | P1 | eligible-gameplay-path | Assets/Art/Combat/Lore01/T_Sprite_Character_회수견_좌향_Attack.png | Assets/Data/Characters/Companions/Data_Companion_회수견.asset; Assets/Data/Presentation/Animations/Data_Animation_회수견_반대시점.asset |
| 005 | P1 | eligible-gameplay-path | Assets/Art/Combat/Lore01/T_Sprite_Character_회수견_좌향_Idle.png | Assets/Data/Characters/Companions/Data_Companion_회수견.asset; Assets/Data/Presentation/Animations/Data_Animation_회수견_반대시점.asset; Assets/Prefabs/Companions/TrailDog.prefab |
| 006 | P1-CROSSSCOPE | eligible-gameplay-path | Assets/Art/Combat/Lore01/T_Sprite_Monster_후드행상변이_Attack.png | Assets/Data/Presentation/NativeMonsterFrames/Data_MonsterAnimation_금먹는두꺼비.asset |
| 007 | P1-CROSSSCOPE | eligible-gameplay-path | Assets/Art/Combat/Lore01/T_Sprite_Monster_후드행상변이_Dead.png | Assets/Data/Presentation/NativeMonsterFrames/Data_MonsterAnimation_금먹는두꺼비.asset |
| 008 | P1-CROSSSCOPE | eligible-gameplay-path | Assets/Art/Combat/Lore01/T_Sprite_Monster_후드행상변이_Idle.png | Assets/Data/Combat/Monsters/Data_Monster_Special_금먹는두꺼비.asset; Assets/Data/Presentation/NativeMonsterFrames/Data_MonsterAnimation_금먹는두꺼비.asset |
| 009 | P1-CROSSSCOPE | eligible-gameplay-path | Assets/Art/Combat/Lore01/T_Sprite_Monster_후드행상변이_Ready.png | Assets/Data/Presentation/NativeMonsterFrames/Data_MonsterAnimation_금먹는두꺼비.asset |
| 010 | P1 | eligible-gameplay-path | Assets/Art/Environments/AdventurerCamp.png | Assets/Scenes/MainGameScene.unity; Assets/Scenes/Trials/Angular01_Main.unity |
| 011 | KEEP-RETIRED | serialized-reference-only | Assets/Art/UI/Events/T_UI_Event_Mirror.png | Assets/Data/Dungeon/Events/Data_Event_날이_아니라_버릇을_간다.asset; Assets/Data/Dungeon/Events/Data_Event_내일의_한숨.asset; Assets/Data/Dungeon/Events/Data_Event_두_번째_맥박.asset; Assets/Data/Dungeon/Events/Data_Event_소리_나는_쪽을_받쳐라.asset |
| 012 | KEEP-RETIRED | serialized-reference-only | Assets/Art/UI/Events/T_UI_Event_Pilgrim.png | Assets/Data/Dungeon/Events/Data_Event_문이_이름을_틀리게_부른다.asset |
| 013 | P1 | eligible-gameplay-path | Assets/Art/UI/Icons/T_UI_Icon_회수견.png | Assets/Data/Items/Relics/Data_Relic_회수견의_목줄.asset |
| 014 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_금니의도박꾼_Front.png | Assets/Data/Dungeon/Events/Data_Event_금니패를_파는_중개인.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_금니의도박꾼.asset |
| 015 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_금니의도박꾼_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_금니의도박꾼.asset |
| 016 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_금니의도박꾼_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_금니의도박꾼.asset |
| 017 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_길위의노마법사_Front.png | Assets/Data/Dungeon/Events/Data_Event_귀환로의_측량사.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_길위의노마법사.asset |
| 018 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_길위의노마법사_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_길위의노마법사.asset |
| 019 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_길위의노마법사_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_길위의노마법사.asset |
| 020 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_노마법사의수정지팡이_Front.png | Assets/Data/Dungeon/Events/Data_Event_지팡이_끝의_수업.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_노마법사의수정지팡이.asset |
| 021 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_노마법사의수정지팡이_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_노마법사의수정지팡이.asset |
| 022 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_노마법사의수정지팡이_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_노마법사의수정지팡이.asset |
| 023 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_노마법사의펼친책_Front.png | Assets/Data/Dungeon/Events/Data_Event_성장한_제자.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_노마법사의펼친책.asset |
| 024 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_노마법사의펼친책_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_노마법사의펼친책.asset |
| 025 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_노마법사의펼친책_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_노마법사의펼친책.asset |
| 026 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/World/Exploration/T_Sprite_Character_노학자_SeatedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_학자.asset |
| 027 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/World/Exploration/T_Sprite_Character_노학자_SeatedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_학자.asset |
| 028 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/World/Exploration/T_Sprite_Character_노학자_SeatedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_학자.asset |
| 029 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_다친강아지_Front.png | Assets/Data/Dungeon/Events/Data_Event_회수표를_단_개.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_다친강아지.asset |
| 030 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_다친강아지_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_다친강아지.asset |
| 031 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_다친강아지_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_다친강아지.asset |
| 032 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_버려진호위용병_Front.png | Assets/Data/Dungeon/Events/Data_Event_끊어진_호위.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_버려진호위용병.asset |
| 033 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_버려진호위용병_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_버려진호위용병.asset |
| 034 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_버려진호위용병_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_버려진호위용병.asset |
| 035 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_번개병장수_Front.png | Assets/Data/Dungeon/Events/Data_Event_번개를_파는_행상.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_번개병장수.asset |
| 036 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_번개병장수_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_번개병장수.asset |
| 037 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_번개병장수_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_번개병장수.asset |
| 038 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_예약받는짐꾼_Front.png | Assets/Data/Dungeon/Events/Data_Event_운반틀의_저당.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_예약받는짐꾼.asset |
| 039 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_예약받는짐꾼_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_예약받는짐꾼.asset |
| 040 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_예약받는짐꾼_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_예약받는짐꾼.asset |
| 041 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_유품을찾는소년_Front.png | Assets/Data/Dungeon/Events/Data_Event_그_돌에_적힌_이름.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_유품을찾는소년.asset |
| 042 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_유품을찾는소년_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_유품을찾는소년.asset |
| 043 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_유품을찾는소년_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_유품을찾는소년.asset |
| 044 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_이름돌의순례자_Front.png | Assets/Data/Dungeon/Events/Data_Event_짐_하나만_부탁하네.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_이름돌의순례자.asset |
| 045 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_이름돌의순례자_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_이름돌의순례자.asset |
| 046 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_이름돌의순례자_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_이름돌의순례자.asset |
| 047 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_절망한성직자_SeatedFront.png | Assets/Data/Dungeon/Events/Data_Event_꺼진_기도.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_성직자.asset |
| 048 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_절망한성직자_SeatedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_성직자.asset |
| 049 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_절망한성직자_SeatedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_성직자.asset |
| 050 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/World/Exploration/T_Sprite_Character_졸고있는경비병_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_졸고있는경비병.asset |
| 051 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/World/Exploration/T_Sprite_Character_졸고있는경비병_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_졸고있는경비병.asset |
| 052 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/World/Exploration/T_Sprite_Character_졸고있는경비병_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_졸고있는경비병.asset |
| 053 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_행상_SeatedFront.png | Assets/Data/Dungeon/NpcApproaches/Data_Event_끊어진_거래.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_상인.asset; Assets/Scenes/MainGameScene.unity; Assets/Scenes/Trials/Angular01_Main.unity |
| 054 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_행상_SeatedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_상인.asset |
| 055 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_행상_SeatedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_상인.asset |
| 056 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_행상_SeatedUsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_남겨진짐.asset |
| 057 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_행상_SeatedUsedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_남겨진짐.asset |
| 058 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Character_행상_SeatedUsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_남겨진짐.asset |
| 059 | P1-CROSSSCOPE | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Monster_깃발곁의가시등짐승_Front.png | Assets/Data/Dungeon/Events/Data_Event_깃발을_지키는_짐승.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_깃발곁의가시등짐승.asset |
| 060 | P1-CROSSSCOPE | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Monster_깃발곁의가시등짐승_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_깃발곁의가시등짐승.asset |
| 061 | P1-CROSSSCOPE | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Monster_깃발곁의가시등짐승_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_깃발곁의가시등짐승.asset |
| 062 | P1-CROSSSCOPE | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Monster_깃발곁의가시등짐승_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_깃발곁의가시등짐승.asset |
| 063 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Monster_회수꾼도적_Dead.png | Assets/Data/Presentation/Exploration/Data_RoomObject_회수꾼도적.asset |
| 064 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Monster_회수꾼도적_Front.png | Assets/Data/Dungeon/Events/Data_Event_이름_없는_회수표.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_회수꾼도적.asset |
| 065 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Monster_회수꾼도적_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_회수꾼도적.asset |
| 066 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_Sprite_Monster_회수꾼도적_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_회수꾼도적.asset |
| 067 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Book_Front.png | Assets/Data/Dungeon/Events/Data_Event_봉인된_교범.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_떠있는책.asset |
| 068 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Book_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_떠있는책.asset |
| 069 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Book_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_떠있는책.asset |
| 070 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Book_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_떠있는책.asset |
| 071 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Book_UsedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_떠있는책.asset |
| 072 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Book_UsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_떠있는책.asset |
| 073 | KEEP-HIDDEN | active-content-hidden-in-navigation | Assets/Art/World/Exploration/T_UI_World_Camp_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_야영지.asset |
| 074 | KEEP-HIDDEN | active-content-hidden-in-navigation | Assets/Art/World/Exploration/T_UI_World_Camp_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_야영지.asset |
| 075 | KEEP-HIDDEN | active-content-hidden-in-navigation | Assets/Art/World/Exploration/T_UI_World_Camp_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_야영지.asset |
| 076 | KEEP-HIDDEN | active-content-hidden-in-navigation | Assets/Art/World/Exploration/T_UI_World_Camp_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_야영지.asset |
| 077 | KEEP-HIDDEN | active-content-hidden-in-navigation | Assets/Art/World/Exploration/T_UI_World_Camp_UsedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_야영지.asset |
| 078 | KEEP-HIDDEN | active-content-hidden-in-navigation | Assets/Art/World/Exploration/T_UI_World_Camp_UsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_야영지.asset |
| 079 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Chest_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_상자.asset; Assets/Scenes/MainGameScene.unity; Assets/Scenes/Trials/Angular01_Main.unity |
| 080 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Chest_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_상자.asset |
| 081 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Chest_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_상자.asset |
| 082 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Chest_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_상자.asset |
| 083 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Chest_UsedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_상자.asset |
| 084 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Chest_UsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_상자.asset |
| 085 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Crate_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_나무상자.asset |
| 086 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Crate_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_나무상자.asset |
| 087 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Crate_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_나무상자.asset |
| 088 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Door_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_잠긴문.asset |
| 089 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fountain_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_분수.asset; Assets/Scenes/MainGameScene.unity; Assets/Scenes/Trials/Angular01_Main.unity |
| 090 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fountain_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_분수.asset |
| 091 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fountain_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_분수.asset |
| 092 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fountain_UsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_분수.asset |
| 093 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fruit_Front.png | Assets/Data/Dungeon/Events/Data_Event_돌틈의_핏덩이.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_유리덮개.asset |
| 094 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fruit_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_유리덮개.asset |
| 095 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fruit_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_유리덮개.asset |
| 096 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fruit_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_유리덮개.asset |
| 097 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fruit_UsedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_유리덮개.asset |
| 098 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Fruit_UsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_유리덮개.asset |
| 099 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Goddess_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_여신상.asset; Assets/Scenes/MainGameScene.unity; Assets/Scenes/Trials/Angular01_Main.unity |
| 100 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Goddess_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_여신상.asset |
| 101 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Hourglass_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_모래시계.asset |
| 102 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Hourglass_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_모래시계.asset |
| 103 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Hourglass_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_모래시계.asset |
| 104 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Hourglass_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_모래시계.asset |
| 105 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Hourglass_UsedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_모래시계.asset |
| 106 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Hourglass_UsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_모래시계.asset |
| 107 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Key_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_열쇠.asset |
| 108 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Mechanism_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_벽장치.asset |
| 109 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_Mechanism_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_벽장치.asset |
| 110 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Mirror_Front.png | Assets/Data/Dungeon/Events/Data_Event_거울이_먼저_벤다.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_거울.asset |
| 111 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Mirror_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_거울.asset |
| 112 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Mirror_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_거울.asset |
| 113 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Seed_Front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_씨앗.asset |
| 114 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Seed_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_씨앗.asset |
| 115 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Seed_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_씨앗.asset |
| 116 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Seed_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_씨앗.asset |
| 117 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Seed_UsedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_씨앗.asset |
| 118 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_Seed_UsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_씨앗.asset |
| 119 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_급료고의빈배수구_front.png | Assets/Data/Presentation/Exploration/Data_RoomObject_급료고의빈배수구.asset |
| 120 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_급료고의빈배수구_rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_급료고의빈배수구.asset |
| 121 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_급료고의빈배수구_side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_급료고의빈배수구.asset |
| 122 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_묶인훈련인형_Front.png | Assets/Data/Dungeon/Events/Data_Event_어디까지_풀_것인가.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_묶인훈련인형.asset |
| 123 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_묶인훈련인형_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_묶인훈련인형.asset |
| 124 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_묶인훈련인형_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_묶인훈련인형.asset |
| 125 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_묶인훈련인형_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_묶인훈련인형.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_묶인훈련인형_소진.asset |
| 126 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_묶인훈련인형_UsedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_묶인훈련인형.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_묶인훈련인형_소진.asset |
| 127 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_묶인훈련인형_UsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_묶인훈련인형.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_묶인훈련인형_소진.asset |
| 128 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_보스입구.png | Assets/Data/Presentation/Exploration/Data_RoomObject_보스입구.asset |
| 129 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_분수_rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_분수.asset |
| 130 | P1 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_분수_usedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_분수.asset |
| 131 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_붉은계약서_Front.png | Assets/Data/Dungeon/Events/Data_Event_지워지지_않는_서약.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_붉은계약서.asset |
| 132 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_붉은계약서_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_붉은계약서.asset |
| 133 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_붉은계약서_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_붉은계약서.asset |
| 134 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_엘리트입구.png | Assets/Data/Presentation/Exploration/Data_RoomObject_엘리트입구.asset |
| 135 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_저주받은금고_Front.png | Assets/Data/Dungeon/Events/Data_Event_침하하는_급료고.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_저주받은금고.asset |
| 136 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_저주받은금고_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_저주받은금고.asset |
| 137 | KEEP | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_저주받은금고_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_저주받은금고.asset |
| 138 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/World/Exploration/T_UI_World_저주받은금고_UsedFront.png |  |
| 139 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/World/Exploration/T_UI_World_저주받은금고_UsedRear.png |  |
| 140 | KEEP-INACTIVE | no-scene-root-path | Assets/Art/World/Exploration/T_UI_World_저주받은금고_UsedSide.png |  |
| 141 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_표식붙은두꾸러미_Front.png | Assets/Data/Dungeon/Events/Data_Event_예약자의_표식.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_표식붙은두꾸러미.asset |
| 142 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_표식붙은두꾸러미_Rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_표식붙은두꾸러미.asset |
| 143 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_표식붙은두꾸러미_Side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_표식붙은두꾸러미.asset |
| 144 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_표식붙은두꾸러미_UsedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_표식붙은두꾸러미.asset |
| 145 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_표식붙은두꾸러미_UsedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_표식붙은두꾸러미.asset |
| 146 | P2 | eligible-gameplay-path | Assets/Art/World/Exploration/T_UI_World_표식붙은두꾸러미_UsedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_표식붙은두꾸러미.asset |
| 147 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_회수대의쇠덫_front.png | Assets/Data/Dungeon/Events/Data_Event_끊어진_회수선.asset; Assets/Data/Presentation/Exploration/Data_RoomObject_회수대의쇠덫.asset |
| 148 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_회수대의쇠덫_rear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_회수대의쇠덫.asset |
| 149 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_회수대의쇠덫_side.png | Assets/Data/Presentation/Exploration/Data_RoomObject_회수대의쇠덫.asset |
| 150 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_회수대의쇠덫_usedFront.png | Assets/Data/Presentation/Exploration/Data_RoomObject_회수대의쇠덫.asset |
| 151 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_회수대의쇠덫_usedRear.png | Assets/Data/Presentation/Exploration/Data_RoomObject_회수대의쇠덫.asset |
| 152 | KEEP-RETIRED | serialized-reference-only | Assets/Art/World/Exploration/T_UI_World_회수대의쇠덫_usedSide.png | Assets/Data/Presentation/Exploration/Data_RoomObject_회수대의쇠덫.asset |
