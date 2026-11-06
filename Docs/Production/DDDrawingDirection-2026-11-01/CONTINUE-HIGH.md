# 현재 이어가기 — Warrior 단독 / DD NPC

현재 사용자 범위는 Warrior 한 직업 운영이다. 다른 다섯 직업의 그림과 데이터는 수정하지 않는다. `FrozenOtherCharacters.json`의 보호 대상 200개는 이번 작업 후에도 변경 0이다. 선택 명단은 GameContent.playableCharacters에 Warrior 하나를 저장했고, 실제 선택 화면에서 시작 버튼으로 MainGameScene 진입까지 검증했다.

승인 원본은 `Assets/Art/References/DarkestDungeonVisual/ApprovedDirection/B1-Approved-InkAndPalette.png`로 불변 보존. 정리본 v2는 기존 노출·큰 먹을 유지하면서 작은 얼룩만 줄인 실제 설치본이다. v4/v5 및 이전 palette-only 평가는 권위가 아니다.

현재 새 DD 단계 실제 설치: Foundation4 + Backgrounds37 + Warrior10 + NPC36 + Related4 + Dog9 + Cutpurse8 + WorldCore14 + Banner9 = 131 PNG. 각각 폴더의 Installed.json이 실제 생산 파일의 권위이며, Selected JSON은 사용한 builtin imagegen 원본을 가리킨다. 원래 PNG 캔버스/GUID/meta는 보존했다. `InstalledIntegrity.json` 참조.

NPC는 얼굴의 성숙한 형태·큰 내부 검정·선택적인 굵은 먹·방향별 색 연결까지 새로 제작했다. NPC 분류 밖의 회수꾼 도적, 상인 변이, 동료/적 회수견과 아이콘도 포함한다. 동료는 Warrior와 같은 뒤쪽 카메라와 전방 시선으로 교정했다.

현재 단계의 제작과 검수는 완료했다. 세 막 배경 42, 세계 오브젝트 267, 이벤트 111, 관련 몬스터 41개 확인에서 실패 0이다. 반투명 문 그림 뒤로 벽이 비치는 문제를 RoomApertureShadow로 수정했다. 세 방향 가림은 MainGameScene에 자동 저장되고, 이미지에서 계산한 열린 부분만 검게 가린다. CanvasRenderer를 반드시 포함한다. `Final-WarriorNPC-Review.md`와 FinalRuntimeChecks.json에 실제 결과를 기록했다. 큰 native-frame 짐승의 이름이 HUD에 가리는 문제도 MonsterView의 공통 상단 경계로 수정 후 3종×4자세를 재검수했다. 오래된 스크린샷을 새 검수 증거로 혼용하지 않는다.

전체 아트 개편은 별도 남은 범위가 있다: 일반 몬스터 전 종과 나머지 이벤트 사물/아이콘/UI의 DD 그림체 최종 통일을 이번 NPC 단계 완료와 혼동하지 않는다. 이전 몬스터39/후속 후보74의 palette-only 상태를 새 DD 합격으로 부르지 않는다. 다른 다섯 플레이어는 사용자 재지시 전까지 동결한다.

CUA는 제작을 모두 끝낸 뒤 검사에만 허용하며, 이번 단계는 기존 Unity Editor 하나와 범위가 제한된 실제 Canvas/입력 검수 훅을 사용했다. 추가 Editor/DPS/밸런스 회귀는 실행하지 않는다. 하위 에이전트는 새로 시작하지 않는다.
