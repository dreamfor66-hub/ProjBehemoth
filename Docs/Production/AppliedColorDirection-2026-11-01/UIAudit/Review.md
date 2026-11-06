# 현재 UI 원본 감사 — 2026-11-01

이 문서는 새로운 읽기 전용 감사다. 이전 반려본이나 DeferredUIAudit의 통과/반려 판정을 재사용하지 않았다. 실제 카탈로그와 현재 PNG로 만든 source board 14장(유물7/퍽3/포션1/주문2/추가장비1), 기타 GUI source board 2장을 모두 열었다. 사용자 DD 원본01~07을 실제로 열었고, 새 실제 GameView Backgrounds3막, actors Contact-1/4, outgame Contact-1/2와 비교했다. source 축소판은 Unity 캡처가 아니며 실제 GPU sampling/hover를 검증했다고 주장하지 않는다.

## 현재 소비 범위

- 카탈로그 현대 아이콘141개: Relics93 / Perks41 / Potions7.
- 추가 장비 아이콘3개: AmberSeed, MirrorShard, StrayDog. 이들은 현대141개 합계에 포함되지 않았다. 현재 이름/효과로 보면 MirrorShard는 거울 그림이 아니라 **반격 태엽**이므로 기계 그림 자체를 잘못된 바인딩으로 판정하지 않았다.
- SpellData16개 아이콘. 모두 현재 손그림 UI와 다른 픽셀 원본이며 9개는 효과와 그림의 의미도 어긋난다.
- 현재 두 씬과 카탈로그에서 보수적으로 도달 가능한 Art/UI PNG190개. 여기에 비활성 옛 로고, 초기 placeholder, 코드로 표시를 끄는 fallback도 포함된다. 도달 가능하다는 이유로 모두 활성 아트 결함으로 취급하지 않는다.

실제 PNG·소비 데이터·아이콘 GUID·효과 전문·import 설정·현재 해시는 `CurrentContentInventory.json`에 있다. `CurrentUISurfaces.json`에는 현재 씬/프리팹의 UI 그림 계층과 직렬 활성 상태를 기록했다. 읽기 전용 감사 시작/종료700개 파일 해시 대조 차이0: `ReadOnly-Verified.json`.

## 실제 크기와 비교 기준

`LargeQuickInventoryIcon.prefab` Icon76×76, `RunHudIconView.prefab` Icon96×96, MainGameScene의 PerkChoiceItem override176×176(기본 prefab58을 사용한 판정 아님), 캐릭터 시작 유물50×50을 새 source board의 각 항목에 모두 포함했다. source 전체 canvas를 preserveAspect 방식으로 균등 축소했으며 alpha-tight 확대/크롭이나 명도 보정을 하지 않았다. 논리 Rect 크기와 물리 출력 픽셀이 같다고 단정하지 않는다.

RunHudIconView/PerkChoiceItem/ShopItemView는 icon을 Color.white로 표시한다. 게임이 높은 금색/백색/청색 면을 자동으로 눌러준다고 추정하지 않았다. DD04/05도 식별용 빨강·초록·금색을 쓰지만, 대다수 물품의 몸체는 어둡고 한 재료/작동색이 초점이다. 모든 아이콘을 동일 회갈색으로 만드는 것 역시 해결이 아니다.

## 우선 수정 제안 — 현대144개 전체 재생성 근거가 아님

|정확한 PNG (prefix `Assets/Art/UI/Items2D/`)|새 원본 비교에서 확인한 문제|보존할 대상/좁은 교정|
|---|---|---|
|`Relics/T_UI_Icon_AegisBattery.png`|76/96에서도 수정의 넓은 백색면, 금속 띠, 외곽 황금 전격이 동시에 떠 있다. 새 철재 배우와 같은 HUD에서 특히 보상 배지처럼 밝아질 위험.|수정+고정구라는 기존 식별 유지. 주재료/금속의 큰 명도를 먼저 낮추고 작동색만 제한. 작은 먹선/마모 추가 금지.|
|`Relics/T_UI_Icon_CorePrism.png`|백색/금색 수정이 그림 대부분을 차지하고, 밝은 모서리와 부유 조각이 중심과 동등하다.|핵심 프리즘 실루엣 유지. 넓은 재료색과 제한된 한 반사면부터 수정.|
|`Relics/T_UI_Icon_SpellEcho.png`|겹친 돌/금속 고리, 금빛 궤적과 파편이76에서 한 밝은 뭉치로 합쳐진다.176에서는 작은 각면과 금테가 지나치게 반복된다.|주문의 반복/고리 관계는 유지. 색 교정을 먼저 하고, 그래도 읽힘이 막힐 때만 주변 작은 파편을 줄이는 제한 교정.|
|`Relics/T_UI_Icon_LongDragon.png`|용머리·고리·비늘·황금 궤적이 서로 경쟁해50/76에서 주제보다 밝은 원형 톱니가 남는다.|유룡/무술 유물의 기존 인지 관계 유지. 잔먹/가시를 더하지 않고 밝은 반복면을 묶는 방향.|
|`Perks/T_UI_Icon_ManaFlow.png`|두 청색 결정과 양쪽 cyan 궤적이 모두 높은 채도로 빛나 다른 무기/천 아이콘보다 네온 장신구처럼 읽힌다.|순환의 고리와 마력의 청색은 유지. 금속 몸체와 반대편 면을 낮추고 작동색 면적을 제한.|
|`Perks/T_UI_Icon_Vitality.png`|큰 코랄색 하트와 반듯한 밝은 facet가 꽃/배지처럼 상쾌한 인상. 새 배우보다 재료가 가볍다.|단순 심장+잎 기호는 유지. 큰 어두운 적색과 기존 면의 명암만 우선 교정.|

각 항목의 실제 소비 데이터와 현재 효과는 `P1-Modern-Candidates.json`에 명시했다. 위6개도 아직 제작 권한을 이 감사에서 추론하지 않았다. root가 지정한 뒤 독립 수정한다.

다른 현대 아이콘의 관찰: ArcaneGuard/GuardNova/PerfectMending/StaffConduit/ElementFocus의 밝은 금테·전격도 후순위 비교 대상이다. LongDragon/SpellEcho와 유사한 이유로 모든 유물에 같은 재설계를 적용하지 않는다. ShadowSheath/ShadowCounter/RaggedBanner/Starter_Rogue/Starter_Samurai/GuardianBell/GoldenTooth/HunterLantern/AmberSeed는 각각 현재 암부 또는 단순한 실체가 유지되어, 지금 원본 전부를 다시 그릴 근거가 부족하다. Starter_Warrior도 목재/철테라는 주제가50에서 분명하다. 밝은 금속 띠만 있다는 이유로 재생성을 우선하지 않는다.

마도서13권은 책이라는 실체와 속성 문양을 구분할 수 있다. 같은 책 계열에 공통 제본이 있는 것은 자연스럽다. 다만176에서 반복 금속 모서리와 문양이 같은 명도로 경쟁하는 경향은 남는다. 책의 의미/기존 속성색을 유지한 재료색 비교가 다음 단계이며, 전부 다른 물체로 바꿀 사유는 아니다. 퍽의 HeavyWeapon/LongBlade/PoisonBlade/Assassination은 상대적으로 단순한 단일 무기 기호라 기존 형태를 유지할 후보다. 불·번개라는 이유로 식별색 자체를 없애지 않는다.

포션7개는 병/마개/내용물의 구분이 된다. HealingPotion의 넓은 유리 facet/밝은 빨강, FatiguePotion의 황록 내용물과 PoisonPotion의 독색 유사성은 후순위 검토 대상이다. RevivalPotion의 내부 불빛은 생환 불씨라는 효과에 이유가 있고, StoneSkinPotion의 단순 회색 돌 몸체도 현재 유지 후보다. 현재 원본만으로7개 전체 재생성을 제안하지 않는다.

## 주문16개 — 확정된 우선 문제

현재 손그림 UI 안에 픽셀 그림16개가 혼재한다. 76/96에서 계단/밝은 띠가 두드러지고176에서는 저해상도 원본이 명확하다. 또한 아래9개는 단순 이름 차이가 아니라 실제 보이는 대상이 틀렸다.

|Spell.id|현재 그림|실제 효과가 요구하는 대상|
|---|---|---|
|EnchantFire|녹색 잎|무기에 화염/화상 추가|
|EnchantIce|불붙은 검|무기에 냉기/둔화 추가|
|EnchantLightning|얼음 검|무기에 번개 및 주변 전격 추가|
|Cleanse|번개 검|해로운 효과 제거|
|LightningMark|불붙은 운석|적에게 표식, 다음 무기 피해의 주변 전격 전달|
|Meteor|보라 소용돌이|거대한 화염 운석|
|VortexLightning|고드름 비|지속하는 번개 소용돌이|
|IcicleShower|불벽|반복 고드름 낙하|
|CrimsonInferno|번개 표식|지속하는 홍염/화상 지대|

이 감사 이후 root가 **별도 주문16개 제작**을 지시했다. 그 작업은 `AppliedColorDirection/Spells/`에서 진행한다. 현재 잘못 연결된 공유 그림(Leaf 등)을 덮지 않고, `T_UI_Icon_{Spell.id}.png` 고유 intended 경로로 제작하며, root가 실제 SpellData.icon을 재결합한다. 이 문서의 읽기 전용 종료 해시는 그 별도 제작 이전 시점이다.

## Title 및 기타 GUI

현재 TitleBackdrop과 실제 outgame Title 캡처를 독립 비교했다. 넓은 석재/좌측 화면은 이미 어둡고 황색은 횃불 주변에 한정되어 있다. 전체 재생성 필요 없음. 현재 `Art/UI/Outgame/T_UI_Title_Logo.png`도 실제 타이틀에서 식별되는 큰 상아색 글자/석재 아치이며, 작은 아이템에 같은 밝기를 일반화할 근거는 아니다. 현재 유지 후보다. 과거 MortalisLogo/GrimheartLogo 두 PNG는 비활성 옛 계층으로, 활성 타이틀의 결함 목록에 넣지 않았다.

PotionBag의 낮은 갈색 큰 면/그늘은 실제 새BG 화면과 크게 벌어지지 않는다. 유지 후보. NavForward/Side/Back PNG는 밝은 cyan legacy 그림이나 현재 arcade RoomChoiceButton은 sprite를 끄고 글자 화살표를 쓴다. 사용자 보류한 화살표 아트 작업을 이 감사로 다시 시작하지 않는다. TargetSpot PNG도 legacy 노랑 조준선이지만 WeakPointView prefab에 reticle이 배정되어 body Image를 끄므로 현행 표시 결함으로 확정하지 않았다. Claw PNG는 StarterIcon 초기 직렬값이나 OutGameView.Select가 실제 startingRelic.icon으로 교체한다.

Mirror/Pilgrim popup 그림은 현재 데이터 의존성이 남는다. 특히 Mirror PNG의 거울/성당 공간은 일부 재구성 이벤트의 제목/행동과 달라질 가능성이 있어, 세계 오브젝트 감사 담당에게 현재 실제 event→worldObject→popup 선택 경로를 확인하도록 전달해야 한다. 데이터에 남은 fallback이라는 사실만으로 전부 실제로 재생된다고 단정하지 않았다. 이 그림들을 현대 아이콘16 제작에 무관하게 덮어쓰지 않는다.

## 제한

보상/상점에144개가 전부 올라간 실제 Runtime 재현을 이 감사에서 실행하지 않았다. 실제 아이콘 UI 상태 최종 검수는 root가 필요한 대표/경계 사례만 직렬로 수행한다. 이 문서는 source와 현재 소비 근거에 따른 구체적 수정 범위 제안이며 전체 UI 최종 통과 보고서가 아니다.
