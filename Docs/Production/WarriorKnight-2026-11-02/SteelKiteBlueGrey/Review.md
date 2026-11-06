# 철제 카이트 방패 · 의상 배색 · 전방 가드 — 2026-11-03

## 요구와 유지 조건

- [x] 목재 방패를 장식 없는 철제 카이트 방패로 전 자세와 선택 그림에 교체.
- [x] 기존 서코트/목천의 형태·주름·짧은 왼쪽 드레이프를 보존하고 색만 짙은 청회색/빛바랜 회백색으로 변경. 기존 아이보리 띠와 갈색 가죽은 보존.
- [x] Guard 방패를 얼굴/가슴 앞 중심선으로 이동. 후방 카메라에서 몸/머리가 방패 중앙을 가리고, 상단과 양옆의 안쪽 철판이 보이는 구조. 왼팔은 전방에 접어 지지하고 검/오른팔/투구 방향은 보존.
- [x] 투구 디자인/정후두부 방향·날렵한 몸·검 디자인/길이·여섯 자세의 구별 유지. 절차적 포즈 운동 없음.
- [x] 전투 6장, 초상/HUD/버튼, 선택 그림, 프리뷰 총 12 PNG 적용. GUID/캔버스/임포터 기하 유지.
- [x] 실제 DD와 그림체 AND 감성/디자인 AND 색/명암 AND 형태/원근 동시 검수.
- [x] 기존 Unity에서 새 이미지 임포트 후 실제 전투/선택/시작 경로를 순차 확인. 시작 장비 아이콘 수정 후에는 그 표시 경로만 추가 확인.

## 실제 참고와 입력 역할

사용자 DD `04-User-Knight.webp`, `03-User-Knight.webp`를 직접 열어 목천/갑옷/투구와 큰 먹면/한정된 금속 하이라이트를 비교했다. 이번 색상 변경은 새 명시 요청이며 DD의 보라/황토색 자체는 고정하지 않는다. 투구와 의복 구조는 현재 생산 이미지가 편집 대상이다.

검색어: `darkestDungeon man at arms defender shield guard`.

[DD 중보병 실제 아트](https://www.millenium.org/guide/221003.html) / [확인한 원본 이미지](https://static1.millenium.org/articles/3/22/10/03/%40/121087-homme-darmes-article_cover_bd-2.jpg). `DD-ManAtArms-Reference.jpg`를 실제로 열고 Guard 생성 입력으로 전달했다. 방패의 상체 전면 보호와 금속/먹면 참고다. 정면 참고의 얼굴/카메라/철퇴/개별 장식은 복사하지 않는다. 이 자료는 출시 게임에 바인딩하지 않는다.

## 제작과 검수

Built-in image_gen 편집. `Prompts-Initial.json`은 Idle/Guard, `Prompts-Rollout.json`은 나머지 전투·초상·선택 그림의 정확한 입력과 프롬프트다. Python은 입력 crop, 전체 이미지의 동일 배율/패딩, 독립 초상 크롭 및 비교 보드에만 사용하며 그림을 다시 칠하지 않는다.

작업 전 PNG 12개와 메타파일 및 게임플레이/데이터 102개 해시를 보존했다. 미술 검수와 런타임은 최종 실제 결과 확보 후 아래에 기록한다.

### 정적 실물 비교

Prepared-Review.jpg 전체 8원화와 DD 기사/중보병 원본을 직접 비교했다. 기본 포즈와 양방향 공격은 전후 동일 캔버스의 Framing-Review.jpg로 확인했다. 투구/검/몸과 의복 주름이 유지되고, 서코트의 보라/목천의 황토색만 청회색/회백색으로 바뀌었다. 검날/가드/손잡이의 연속축, 원래 칼끝 위치/길이, 좁은 허리와 어깨폭을 유지했다. 전체 스프라이트에 한 번의 동일 배율과 정적 여백 보정만 사용하며 국부 변형하지 않았다.

방패는 넓고 둥근 상부에서 길게 좁아지는 철제 카이트로 변경했다. 목재 판재/외부 원형 보스/문양을 제거하고 같은 냉철색 재료·미세한 중앙 능선·얇은 금속 테두리를 자세 간 통일했다. Guard는 방패 안쪽을 앞으로 향한 머리/흉부 앞에 세웠으며, 양 어깨 바깥과 후두부 위로 이어지는 상단의 겹침으로 전방 보호를 드러낸다. 왼팔이 옆으로 방패를 전시하던 구도를 실제로 변경했다. 방패의 앞면 능선을 Guard 안쪽에 복제하지 않았다.

선택 그림의 앉은 자세/표정 대신 투구의 방향/캠프/밤하늘/검/불 위치는 유지했다. 회색 목천과 철제 방패에 닿는 불빛만 국소적으로 따뜻하다. 실제 DD와 대조한 큰 먹면·절제된 금속 가장자리 빛·성숙한 기사 비례를 유지하며, 과도한 흠집이나 장식을 추가하지 않았다. 내부 검수이며 사용자 미적 승인을 대신하지 않는다.

PNG 12개 해시/메타/캔버스 및 게임플레이/데이터 102개 해시 검사를 통과했다. 실제 런타임 결과는 아래에 기록한다.

### 시작 장비 아이콘 일관성

첫 실행 화면에서 캐릭터/선택 원화는 철제로 바뀌었지만, `Data_Relic_수호자의_방패.asset`이 가리키는 전용 시작 장비 아이콘에 목재 그림이 남은 것을 발견했다. 이 유물만 사용하는 GUID를 추적한 뒤 `Art/UI/Items2D/Relics/T_UI_Icon_StarterWarrior.png`도 같은 철제 카이트로 편집했다. 슬롯의 실제 그림과 캐릭터 방패의 종류가 일치하도록 총 13개 PNG를 수정했다. 장비 데이터/효과/수치와 GUID는 바꾸지 않았다. 추가 편집 프롬프트는 Prompt-StarterIcon.json, 백업/해시는 StarterIcon-Scope.json 및 StarterIcon-Installed.json에 기록한다.

### 실제 Unity 검수

최초 12개 설치 07:51:33 KST → 새 임포트 확인 07:52:37 → 전투 캡처 07:53:12 → 선택/시작 07:53:40. 설치 전의 이전 실행 결과를 사용하지 않았다.

전투 27 checks / 0 failures: B1/B2/B3 탐험 이미지, 여섯 실제 전투 포즈/양방향 공격의 PNG 바인딩, 일반 포즈 중 루트 이동 없음, 원래 직업/B1 복귀. 실제 Guard 화면에서 방패 테두리가 후두부의 양쪽으로 이어지는 전방 보호 구도가 확인됐다. 선택/시작 32 checks / 0 failures: 새 배색/철제 방패 선택 원화·초상·버튼과 실제 시작 입력의 Warrior 씬 진입 확인. 기존 Unity 한 인스턴스에서 순차 실행했으며 밸런스/전체 회귀 검사는 수행하지 않았다.

장비 아이콘 수정은 별도 설치 기록을 사용한다. 전투 배우는 이 추가 수정으로 변경되지 않으므로 여섯 자세 검사를 반복하지 않고, 아이콘을 표시하는 선택/실제 시작 경로만 재확인한다. 새 아이콘 설치 뒤 캡처는 Runtime/outgame-start/에 보존한다.

아이콘 설치 07:55:40 → 임포트 07:56:32 → 선택/실제 시작 재검수 07:56:44, 32 checks / 0 failures. 선택 화면의 ‘수호자의 방패’ 실제 아이콘이 철제 카이트로 바뀐 것을 캡처에서 확인했다. 마지막 시작 화면은 튜토리얼 안내가 일부 HUD를 가리므로 그 한 캡처만으로 HUD 전체가 보인다고 주장하지 않는다. EquipmentData의 기존 icon GUID를 유지해 같은 장비 아이콘을 소비하는 HUD에도 변경이 전파된다. 데이터 파일의 SHA-256까지 유지했다.

기존 HUD의 주문 슬롯이 하단 인물 일부를 가리는 구도와 하단 클리핑은 이번 아트 작업에서 유지했다. 전체 방패/팔/검의 형태 검수는 온전한 PNG와 동일 캔버스 전후 비교도 함께 사용했다. 새 가드의 인게임 읽힘과 기존 UI 배치 자체의 개선을 혼동하지 않는다. 이 작업은 게임 수치·방어 판정·공격 속도를 변경하지 않는다.

생성은 built-in image_gen. 정확한 프롬프트와 입력은 Generation.json 및 Prompt-StarterIcon.json, 최종 생산 경로는 Installed.json 및 StarterIcon-Installed.json에 있다. Runtime-Review.jpg는 실제 실행 캡처, Prepared-Review.jpg/Framing-Review.jpg는 정적 PNG 검수 보드다.

최종 상태: Play/compiling/updating 모두 false. 최종 검증에서 13개 PNG/메타/캔버스, 게임플레이/데이터 102개, 시작 장비 데이터의 해시가 유지됐다. 다른 직업/밸런스 변경 없음.

[생산 PNG 12개 경로](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/SteelKiteBlueGrey/Installed.json) · [철제 방패 아이콘 경로](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/SteelKiteBlueGrey/StarterIcon-Installed.json)

[image_gen 프롬프트](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/SteelKiteBlueGrey/Generation.json) · [아이콘 프롬프트](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/SteelKiteBlueGrey/Prompt-StarterIcon.json)

[실제 실행 캡처 모음](E:/Github/Proj_Behemoth/Docs/Production/WarriorKnight-2026-11-02/SteelKiteBlueGrey/Runtime-Review.jpg)
