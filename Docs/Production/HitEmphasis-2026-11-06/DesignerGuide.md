# HitFx 타격 강조

`Assets/Data/Combat/Resources/HitFxTable.asset`의 `entries`에서 해당 타입의 `emphasis`를 편집한다.

- `enabled`: 이 타입의 새 강조 연출 전체 켜기/끄기. 기존 충돌 그림·플래시·흔들림 값은 그대로다.
- `zoomEnabled / zoomMultiplier`: 확대 사용 여부와 배율.
- `rollEnabled / rollDegrees`: 기울임 사용 여부와 각도. 부호로 방향을 정한다.
- `zoomInSeconds / holdSeconds / recoverySeconds`: 빠른 진입 → 유지 → 복귀의 실제 시간(초).
- `slowEnabled / slowScale / slowSeconds`: 전투 감속 사용 여부, 속도 배율, 실제 지속시간. 0은 정지, 1은 정상 속도다.

공격별 선택은 기존 `HitData.hitFxType`으로 한다. 플레이어 데이터의 `normalHit/chargeHit`, 몬스터 공격 데이터의 `hit`, 스킬의 `hits`가 모두 같은 테이블을 사용한다. 피해량이나 공격 이름에 따른 코드 분기는 없다.

초기값은 일반 타격 `Weak` 비강조, 플레이어 강공격 `Strong/Heavy` 강조, 몬스터 일반 공격 `MonsterStrike`, 몬스터 충전 공격 `MonsterHeavy` 강조다. 다른 속성/지원 타입은 기본 비강조이며 원하는 행에서 직접 켤 수 있다. `None`은 모든 HitFx 피드백을 생략한다. 기존 피드백을 남기고 새 강조만 끄려면 해당 행의 `emphasis.enabled`를 끈다.

초기 연결은 버전이 기록되는 1회 마이그레이션이다. 이후 타입을 `None`으로 바꾸거나 강조를 꺼도 프로젝트를 열 때 되돌리지 않는다. 84개 현행 몬스터 공격의 HitFx 선택을 연결했고, 실제로 참조되던 구형 공격 82개도 저장된 피해·가드 값을 새 HitData에 옮겨 연결했다. 플레이어 6종의 일반/강공격도 Weak/Strong에 연결했다. 피해·가드·발동/회복 시간의 저작값은 보존했다.

카메라는 배경·배우·월드 충돌 레이어에만 적용한다. HUD/메뉴는 고정된다. 슬로우는 전투 시계와 공격 원화 유지시간에 적용하고 전역 `Time.timeScale`은 바꾸지 않는다. 화면의 확대·기울임을 입력 좌표에서 역변환한다. 화면 움직임 자체가 스와이프로 해석되지 않도록 접촉별 이전 화면 위치를 보정한다.

원본 GIF의 긴 유지(약 1.1–1.5초)는 턴제 연출이다. 초기 전투 유지시간은 약 0.32–0.52초로 짧게 적용했으며, 원본처럼 길게 만들려면 `holdSeconds`와 `slowSeconds`를 함께 늘린다.
