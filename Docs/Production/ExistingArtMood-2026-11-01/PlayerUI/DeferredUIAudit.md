# 유물·퍽 UI 읽기 전용 검토 — 배경 확정 후 작업 대기

현재 상태: **제작/교체 보류, 최종 통과 없음.** 사용자 최신 순서는 배경의 분위기 확정 → 배우 → 환경 사물 → 유물·퍽 UI다. 이 문서는 마지막 단계의 위험을 잊지 않도록 남긴 읽기 전용 검토다. 새 이미지를 생성하거나 PNG·메타·게임 데이터·씬을 수정하지 않았다. Unity도 실행하지 않았다.

## 실제로 확인한 자료

- `UIOther-Before-1.jpg`부터 `8.jpg`를 모두 열었다. 이 보드는 과거 원본 모음이므로 현재 UI 전체 통과의 근거로 쓰지 않는다.
- 사용자 실제 DD 원본 `Art/References/DarkestDungeonVisual/Images/04-ProvisionerDD1.png`, `05-ProvisionerDD2.png`를 열어 UI 위계·소품 재질·밝은 면의 양을 대조했다. DD 물품도 필요한 색은 선명하지만, 다수의 항목에 같은 금속 테두리·가시·섬광을 붙이지 않는다. 어두운 물품 안의 한 재료/기호가 주된 읽힘을 만든다. 단순 노출 저하나 모든 물품의 동일 갈색화는 이 차이를 해결하지 못한다.
- 현재 실제 PNG12개를 읽어 `DeferredUI-SourceScale.jpg`에 76/96/176 크기로 균등 축소·투명 합성했다. `SpellEcho`, `StarterWarrior`, `Vitality`, `TomeEnchantFire`는 개별 원본도 열었다. 색/그림 수정 및 alpha-tight crop 없이 현재 전체 source canvas를 사용했다. 원본 해시·알파 bounds·Sprite mode·pivot·filter는 `DeferredUI-SourceEvidence.json`에 기록했다.
- 위 크기 보드는 **소스 축소 비교판이며 Unity 캡처가 아니다.** import 압축, 실제 Canvas scaler, GPU sampling, 선택색/배경, 마우스 호버 상태는 아직 검증하지 않았다. 141개를 개별 최종 검수한 문서가 아니다.

## 실제 소비 표면과 크기 근거

|표면|현재 직렬값/코드|읽기 전용 판단 범위|
|---|---|---|
|탐험 퀵 인벤토리 유물|`Prefabs/UI/LargeQuickInventoryIcon.prefab` Icon Rect 76×76, root72×72, preserveAspect1. `HudItemLayoutPreparation.cs:58–60`와 일치|그림의 source canvas 전체를 유지하는 축소. 슬롯을 늘리거나 그림 crop을 바꾸지 않음|
|RunHud 아이콘|`Prefabs/UI/RunHudIconView.prefab` Icon96×96, `MainGameScene.unity:68612–68615`에서 현재 prefab/그리드 참조|해당 화면 활성 여부와 실제 최종 pixel 크기는 Runtime에서 재확인 필요|
|퍽/유물 보상 선택|기본 `PerkChoiceItem.prefab` Icon58×58이지만 **MainGameScene 인스턴스 override는176×176**, 소스 Rect fileID9218602950055163531. `MainGameScene.unity:7242–7248`, `CombatUxPreparation.cs:91`|기본 prefab58만 보고 축소 품질을 통과시키면 오판. 현재 씬 override176을 비교판에 포함|
|상점/확장 선택|`ShopItemView.Bind`/`BindCompact`, `RunExpansionView.DrawChoices`는 Data.icon을 Image에 그대로 넣고 Color.white로 표시|단일 공통 dark tint가 적용된다고 가정할 수 없음. 실제 상점의 배치/선택/hover 상태 합성은 뒤 단계에서 확인|
|캐릭터 시작 유물|`IllustratedOutgamePreparation.cs:109` 50×50, `OutGameView`가 startingRelic.icon 사용|배경 확정 뒤 실제 선택 화면에서도 의미/명암 확인. 현 단계 미검수|

`RunHudIconView.cs`, `PerkChoiceItem.cs`, `ShopItemView.cs` 모두 바인딩 시 icon Color.white다. 현재의 높은 금색/흰색/네온 면을 게임에서 자연스럽게 어둡게 해준다고 추정하지 않았다. 76/96/176은 논리 Rect 크기이며 현재 GameView 출력 해상도의 물리 픽셀과 동일하다고 주장하지 않는다.

## 구체적 위험과 후속 교정 후보

|대표 현재 PNG|직접 보인 문제|나중에 확인/교정할 방향|현재 판정|
|---|---|---|---|
|`Relics/T_UI_Icon_AegisBattery.png`|작은 크기에서도 흰 수정·금색 띠·금색 외곽 전격이 동시에 밝아, 낡은 도구보다 고등급 보상 배지처럼 보임. 주체가 작은 면들의 덩어리로 뭉침|수정의 중요한 면 하나만 남기고 금속 아래/띠 안쪽을 큰 먹으로 묶는 방식 검토. 외곽 이펙트를 무조건 두르지 않기|교정 우선 후보, 배경 후 대기|
|`Relics/T_UI_Icon_SpellEcho.png`|두 고리+수정+여러 노란 궤적+부유 파편이 동등한 강도로 읽힘. 76에서 대상보다 금빛 복잡성이 먼저 남고,176에선 매끈한 정밀 facet가 크게 보임|핵심 형태/작동 의미부터 재정리. 장식 수 감소와 두 고리의 큰 가림 검정, 제한된 작동광. 단순 어둡게만 하지 않기|구성/밀도 교정 우선 후보|
|`Relics/T_UI_Icon_LongDragon.png`|용머리·비늘/잎·돌고리·금색 회전선이 한 실루엣에 과밀. 작은 크기에서 무엇을 소지한 물건인지 흐림|착용/운반할 법한 단일 유물 실체를 먼저 정하고 금빛 회전선과 반복 teeth 축소 검토|의미/밀도 재검토 필요|
|`Relics/T_UI_Icon_IronFortress.png`|성곽의 작은 블록·못·방패 면이 반복돼,76에서 회백색 파편집합처럼 읽힘|성곽 의미를 남길 수 있는 큰3–4면과 깊은 문/방패 가림 중심으로 압축 검토|밀도 교정 후보|
|`Relics/T_UI_Icon_TomeEnchantFire.png`|책이라는 물체는 읽힘. 하지만 금색 모서리4개·리벳·날카로운 띠·밝은 문양이 모두 반복되어 새 게임 아이템 패널 같은 표면. 다른12권과 동일 구성이 겹침|책 소재의 거친 큰 면과 접힌 검은 가림, 문양1개가 초점. 동일 금테 template 반복 여부를 전체 책군으로 검토|현재 그대로 최종 승인하지 않음|
|`Perks/T_UI_Icon_Vitality.png`|심장+잎의 단순 심벌. 밝은 코랄빨강과 반듯한 다면체 광택이 상쾌하고 캐주얼한 badge 느낌. 큰 검정은 외곽선에 편중|소박한 퍽 기호의 읽힘은 지키되 내부 먹과 눌린 재료 면을 검토. 작은 크기에서 식별을 잃는 저노출 금지|무드 교정 후보|
|`Perks/T_UI_Icon_ManaFlow.png`|수정 둘의 균일 cyan 하이라이트와 푸른 고리 효과가 네온 액세서리처럼 보임. 주변 UI보다 계속 빛날 위험|에너지라는 이유가 있는 빛은 유지 가능하나 발광 영역·광량·주변 금속의 큰 어둠 위계를 재설계|광량/재질 교정 후보|
|`Perks/T_UI_Icon_ThreeElements.png`|삼속성 의미는 색3개로 즉시 읽힘. 동시에 세 펜던트가 모두 날카롭고 빛나 UI 컬러 배지 비중이 큼|세 색 식별은 유지하고 무광 걸쇠/어두운 연결부와 명도 순서 검토|읽힘 장점 보존하며 무드 재검토|
|`Perks/T_UI_Icon_BoilingBlood.png`|장기 형상과 내부 검정으로 Vitality보다 위협적. 다만 작은 혈관/불꽃 갈래가 많아176에서 가시가 늘어난 인상|실제 배경 잠금 후 큰 심장/검정 구멍의 위계를 확인하고 가장 작은 갈래만 제거할지 판단|유지 후보도 최종 미승인|
|`Relics/T_UI_Icon_StarterWarrior.png`|하나의 나무 방패/끈이라는 물체성은 명확. 그러나 모든 판·철테·리벳의 일정한 facet 반사와 매끈한 마감이 새 장비 인상|원래 형태/역할은 지키고 큰 낡음/가림 면을 검토. 무조건 흠집을 뿌리지 않기|읽힘 유지 후보, 표면 재검토|
|`Relics/T_UI_Icon_GuardianBell.png`|내부 큰 검정과 단일 실루엣은 좋은 점. 긴 밝은 금속 띠가 아주 깨끗해 보이는 한계|승인된 배경/배우 옆 실제 HUD에서 금속 노출/마모가 맞는지 판단|비교용 단순 형태 후보, 통과 아님|
|`Perks/T_UI_Icon_HeavyWeapon.png`|단일 도끼의 의미/실루엣은 비교적 명확, 과도한 주변 이펙트 없음. 날과 손잡이가 너무 깨끗하고 모든 facet가 일정|형태의 낮은 복잡도는 보존하고 큰 먹/무광 재료만 필요한지 확인|비교용 단순 형태 후보, 통과 아님|

각 경로 prefix는 `Assets/Art/UI/Items2D/`다. 위 대표들의 문제를 바로141개 전체의 동일 처방으로 확대하지 않는다. 유물93/퍽41/포션7은 **최종 상태 전부 pending**이다. 원본이 크고 검은 외곽선이 있다는 이유로 통과시키지 않으며, 기존 퍽/유물 역할·데이터 효과를 바꾸는 작업도 아니다.

## 후속 단계의 통과 근거

배경을 먼저 확정한 뒤 그 실제 장면과 플레이어를 함께 둔 HUD, 보상 선택176, 상점/인벤토리, 시작 유물50을 본다. 아이콘마다 대상 식별/소재/큰 먹/허용되는 빛/작은 반복 장식 수를 판단한다. 비교적 단순한 방패·도끼를 품질 대조군으로 쓰되 지금부터 정답 스타일로 고정하지 않는다. DD04/05 UI도 병행한다. 소품이 배경과 같은 픽셀 노출이어야 한다는 규칙이 아니라 **다수 아이콘이 동등하게 눈부시고 복잡해서 분위기를 덮는가**를 실제 화면에서 확인해야 한다.

이번 읽기 전용 검토로 확인한 것은 후속 교정 위험과 실제 source/consumer 근거뿐이다. 사용자에게 기존141개가 이미 현행 분위기에 적합하다고 보고하면 안 된다.
