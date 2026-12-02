# 이벤트 인물·오브젝트 교체 기록

최신 몬스터 재설계의 방향을 활성 사건 18종과 행상, 연결된 탐험/전투 후 상태에 적용했다. 사용자의 합격 판정을 뜻하지 않는다. 제작 범위는 ArtPlan.json과 ArtInstallation.json의 독립 PNG 86개다. 기존 81개의 원본 캔버스와 GUID를 유지했고, 일반 행상용 전투 5상태를 신규 추가했다. 교체 전 PNG는 BeforeArt에 보존했다.

## 실제 DD 원본 근거

- 사용자가 제공한 DD1 보급관: Assets/Art/References/DarkestDungeonVisual/Images/04-ProvisionerDD1.png. 인물의 길고 눌린 얼굴, 단순화된 손과 천, 큰 연결 먹면과 조용한 재질 면을 비교했다.
- 사용자 DD 개체 9장: MonsterDDRedesign-2026-11-06/References/User 및 이번 ArtInputs/DD-UserNine.jpg. 생성본이나 옛 게임 이미지를 DD 원본으로 취급하지 않았다.
- [DD 공식 일본 사이트 Houndmaster](https://darkestdungeon.jp/hero.html), [직접 확인한 원본](https://darkestdungeon.jp/assets/img/hero/col9_img.png): 회수견의 긴 주둥이, 무거운 가슴과 마른 몸통, 둔한 회색 털과 먹면. References/DD-Houndmaster-Official.png로 보존했다.
- [Manservant 원본](https://bogleech.com/vgmonsters/dd-manservant.png): MonsterDDRedesign-2026-11-06/References/Web/dd-manservant.png에 보존된 실제 DD 그림을 열어 확인하고 일반 행상 전투 제작 입력으로 사용했다. 큰 연결 먹면, 눌리고 과장된 인체, 소수의 내부 선과 조용한 색면을 비교했다. 이번 재확인의 웹 열람은 시간 초과였으며, 로컬 원본과 기존 CrimsonManifest.json 출처 기록을 사용했다.
- [Heirloom Chest](https://darkestsidekick.github.io/Images/Curios/All/heirloom-chest.png): 급료고의 덩어리와 금속/목재 면 분할.
- [Hooded Shrew](https://darkestsidekick.github.io/Images/Curios/Courtyard/hooded-shrew.png): 후드 인물의 실루엣과 얼굴/옷의 단순화.
- [Bookshelf](https://darkestsidekick.github.io/Images/Curios/Ruins/bookshelf.png), [Stack of Books](https://darkestsidekick.github.io/Images/Curios/All/stack-of-books.png): 떠 있는 교범의 판형·책장 먹면과 종이/가죽 구분.
- [Discarded Pack](https://darkestsidekick.github.io/Images/Curios/All/discarded-pack.png), [Suit of Armor](https://darkestsidekick.github.io/Images/Curios/Ruins/suit-of-armor.png): 남겨진 짐·운반 꾸러미·훈련 인형의 단순한 재질과 큰 그림자. 실제 다운로드 주소 전체는 References/Sources.json에 있다.

## 연결 검수

- 가시등 짐승은 설치된 가시등시련수의 얼굴, 나무 몸통·큰 손·등 가시를 탐험 정면/측면/뒷모습/쓰러진 상태에 유지했다. 깃발을 포함한 전체 실루엣으로 확인했다.
- 회수꾼 도적은 현재 전투 그림의 녹색 후드, 마른 얼굴, 큰 짐자루와 갈고리 칼을 이어 갔다.
- 행상은 후드 아래 넓은 몸, 가슴의 큰 열쇠구멍 자물쇠가 변이 두꺼비와 이어진다. 떠난 뒤 상자와 두 짐자루는 별도 그림이다.
- 일반 행상의 Idle/Ready/Attack/Stunned/Dead는 별도로 그린 정면 전투 모습이다. DD1 보급관과 실제 DD Manservant를 비교·입력으로 제공했다. 자물쇠 약점은 실제 Ready 화면에서 확인하고 맞췄으며, 단일 차지 타격으로 기절하는 것을 실행 검증했다.
- 묶인 훈련 인형은 전투 인형의 봉합 머리, 나무 몸통, 자주색 띠와 금속 고리를 유지했다. 쓰러진 상태는 별도 그림이다.
- 회수견은 사건의 세 방향과 동료 Idle/Attack의 목줄·회수표·다리 붕대를 맞췄다. 실제 forwardAnimation이 가리키는 길동무 PNG도 교체했다.
- 급료고/빈 배수구, 교범/빈 받침대, 살아 있는 혈근/채취 뒤 빈 뿌리, 꾸러미/사용 뒤 상태를 같은 물건으로 비교했다.

## 반려 및 수정

초기 행상/번개병 인물 후보는 기존 디자인이 너무 강해 새 DD 설계로 쓰지 않았다. 일부 생성 시트의 배경은 imagegen 편집으로 투명화했다. Python은 배경 제거/재채색/그림 보정에 쓰지 않았으며, 시트 분리·크기 배치·검수용 합성만 수행했다.

시트를 동일 크기로 기계적으로 나누면 상인의 다리/짐이 잘리고 인접 그림의 조각이 끼는 문제가 있었다. 실제 투명 여백과 전체 그림을 확인한 행/열 분할을 Generation-*.json에 저장해 재분리했다. 보관 원본은 그대로 두었다.

전체 결과와 실제 DD 원본을 열어 그림체, 인물·물건의 성격과 데포르메, 색/명암, 손·발·장비·원근의 네 조건을 함께 비교했다. 검수용 Installed-Art-QA.jpg는 생산 PNG의 합성 축소판이며 실행 화면이 아니다. 실제 팝업/상점/탐험 화면 확인은 Screens와 Runtime.txt에 따로 기록한다.
