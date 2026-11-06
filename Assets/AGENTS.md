## Latest monster direction — 2026-11-06 (supersedes older pose/identity locks)

- **2026-11-06 먹선 재지적:** DD는 먹선/먹면의 비중이 크면서도 간결하고 묵직하며 통제된 그림이다. 검은 양을 늘리려고 얼굴·팔·천·장비에 잘게 끊긴 검은 쐐기, 잔해칭, 점 얼룩, 불규칙한 파편과 빽빽한 톱니를 뿌리지 않는다. 큰 연결 먹면, 명확한 윤곽과 꼭 필요한 소수의 내부 선으로 구조를 설명하고 넓은 조용한 색면을 남긴다. 깨끗함은 벡터처럼 매끈하게 만들거나 먹면을 줄인다는 뜻이 아니다. 실제 첨부/검색 DD 개체와 잔선의 역할·수·크기, 면 분할과 윤곽을 직접 대조한다. Goblin V1(2026-11-06)은 파편화된 먹/잔선 때문에 반려됐으며 제작 기준이나 합격본으로 쓰지 않는다.


- **2026-11-06 최신 몬스터 지시 — 구조는 우리 게임, 그림체·디자인·데포르메는 실제 Darkest Dungeon.** 몬스터는 카메라/플레이어를 정면으로 바라보며 정면으로 공격한다. DD의 측면 전투 배치는 가져오지 않는다. 기존 몬스터 컨셉·신체 비례·실루엣·배색·장비·포즈의 세부 모양은 고정하지 않으며 DD식으로 새로 설계할 수 있다. 기존 리소스를 고해상도 재도색하는 것은 요청 불충족이다. Idle/Ready/Attack/Stunned/Dead의 기능·구별, 게임의 종별 화면 점유/접지와 약점 공격의 읽힘, 디자이너 수치는 유지한다. 새 몸의 식별 가능한 부위에 약점이 오도록 검수하고 필요한 위치만 맞춘다. 아래 2026-11-05의 “기존 원화가 절대 구도/포즈/비례/정체성 기준, DD는 그리는 기법만” 지시는 이번 최신 지시로 폐기됐다. 플레이어 캐릭터의 별도 유지 조건까지 폐기하는 뜻은 아니다.

- **첨부만으로 작업하지 않는다. 인터넷 검색은 몬스터 제작의 필수 단계다.** `darkestDungeon + subject`로 실제 게임의 몬스터/행동 원화를 적극적으로 찾아 직접 열고, 지역·계열별 디자인/비례/실루엣/먹면/재질을 비교한다. 본편 Ruins/Weald/Warrens/Cove, 공통 적, 보스, DLC 괴물까지 폭넓게 조사하되 “모든 리소스를 학습 완료”라고 허위 보고하지 않는다. 매 종마다 관련 실제 DD 개체를 최소 1종 선정해 출처·개체명·직접 확인한 원본과 적용 요소를 기록하고 생성 입력으로 제공한다. 사용자 첨부 9장도 함께 사용한다. 옛 프로젝트/다른 게임 참고, 생성본, 이름만 있는 프롬프트는 DD 근거가 아니다. 네 검수 조건(그림체·DD식 디자인/데포르메·색/명암·형태 건전성)을 전체 이미지와 실제 게임 크기에서 함께 충족해야 한다.

# Spell and skill authoring

- Use Odin Inspector TableList for repeated Inspector data, with bounded scrolling. Do not replace it with custom-drawn table/list UI. Avoid vertically expanding a card for every list element; preserve standard Odin editing and Undo.
- Attack resolution requires HitData. An Indicator is optional for a directly selected target; when an area is needed, resolve its recipients first and use the same HitData Attack path. Keep buff Owner and originating RootActor distinct and propagate the root through derived buffs and damage.

- Author skill attack areas only through `SpellData.indicators` (Circle/Line/Shield); the same resolved indicators drive preview and collision. Do not add per-spell shape branches, name/ID checks, or parallel attack hitboxes.
- Execute the indicator list in authored order. Reference reusable `HitData` by `hitId`; keep damage there, receiver-applied statuses in `hitApplyBuff`/BuffData, and impact presentation in the shared HitFx table. Extend reusable primitives when necessary instead of adding one-off SpellData fields. Preserve designer-edited values and validate/migrate existing assets when changing this contract.
