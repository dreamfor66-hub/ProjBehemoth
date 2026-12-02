# HitFx Inspector 정리 — 2026-11-07

사용자 첨부의 13열 압축·긴 nested row 문제를 수정했다. 기존 Odin TableList를 유지하면서 목록은 타입/강조 요약/편집 3열, 최대190px 내부 스크롤로 표시한다. 선택한 한 항목만 별도 상세 편집 영역에서 카메라·슬로우 / 충돌·베기 / 원화 탭으로 편집한다. 제목·단위는 한글로 표시하고 카메라·슬로우 내부를 용도별로 나눈다.

반복 데이터용 custom table/list drawer는 작성하지 않았다. 기존 필드·리소스·수치를 유지하고 Odin attribute와 Editor 전용 비직렬화 선택 상태만 추가했다. 선택 상태는 게임 데이터에 저장하지 않는다. 상세 항목은 원래 entry 객체를 직접 편집한다.

검증: 현재 Unity에서 컴파일, Heavy 행 편집 버튼→상세 선택 전환, 유지 시간0.52→0.53 실제 편집 후 포커스 이동 및 Ctrl+Z→0.52 복원, bounded 표 하단 MonsterStrike/MonsterHeavy 전체 이름 표시와 스크롤, 원화 탭의 6개 필드, 카메라 탭을 직접 확인했다. HitFxTable.asset 파일 SHA256은 작업 전후 동일(F98621113F0ACFA89D99F84771CCB42CCA32B4B9BF667A9046173219421E48DC). 실행 중인 Play 세션을 종료하지 않았다. 전투 회귀·밸런스 테스트는 이 Inspector 배치 변경의 범위가 아니다.

After-Inspector.png는 실제 Unity 창 캡처에서 Inspector 영역만 자른 결과다.
