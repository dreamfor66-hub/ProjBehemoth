# 통합 전 읽기 감사

2026-11-06. 기존 코드에서 확인한 위험과 필요한 좁은 런타임 검수다. 이 문서는 구현 통과 기록이 아니다.

## 확인한 코드와 대응

- `CombatInputController.Move`: Contact의 Start/Latest/Analyzer는 논리 좌표, 새 샘플은 현재 화면에서 매번 역변환한다. 카메라만 움직여도 고정 손가락이 가상 이동할 수 있다. 손가락의 화면 위치를 유지하며 이전 샘플을 재투영하거나 카메라 변화량을 보정해야 한다. 일괄 CancelAll은 지속 가드와 두 손가락 입력을 깨뜨릴 수 있다.
- `PlayerView.PlayPose/Bind`, `MonsterView.PlayAttack/Bind`: 공격 유지 시간은 기존에 `Time.time`을 사용했다. `CompanionView.Update`의 공격 pulse는 `Time.unscaledDeltaTime`이다. 전투 시뮬레이션만 감속하면 타격 포즈가 먼저 풀리므로 포즈 시간도 같은 전투 시간으로 진행해야 한다.
- `CombatController.ExecuteAttackSequence`, `SkillCombatRuntime.ExecuteIndicators`, `CombatExpansion`의 지연 루프: 전투 로컬 감속을 적용한다면 연타·인디케이터·후속 효과의 경과 시간에도 같은 delta를 사용해야 한다. 전체 `Time.timeScale` 변경은 UI와 기타 시스템까지 영향을 주므로 피하는 편이 안전하다.
- `SkillActorPainting.Contains/VisibleBounds`: 논리 plane↔월드↔실제 Image 역변환과 CombatSpriteAnimator의 FramePoint를 이미 사용한다. 동일한 월드 카메라 변환을 적용하면 Self/Companion 선택은 기존 구조로 유지된다. 별도 저작 hotspot은 필요 없다.
- `CompanionView.LateUpdate`: 배경 stage를 기준으로 월드 위치를 다시 지정한다. PlayerPaintingFrame은 이미지 WorldCorners를 stage 안에서 AABB로 바꾼다. 배경·플레이어·동료에 효과를 중복 적용하거나 각기 다른 pivot을 사용하면 상대 배치·크기가 흔들릴 수 있다. 공통 변환을 한 번만 적용하고 카메라 변환을 제거한 좌표에서 동료 배치를 계산해야 한다.
- `CombatSceneView.MonsterSafeBounds`: 별도 safeArea 모서리 두 개를 논리 plane으로 바꾼다. 카메라 중간에 몬스터를 소환한다면 safeArea와 논리 plane의 상대 변환이 달라지지 않는지 확인한다.
- `HitPipeline.Attack`: HitResolved는 수신자마다 발생하며 full guard의 피해 0에도 발생한다. 광역 중복 강조를 억제하되 같은 프레임에 약한 HitFx 다음 강한 HitFx가 오면 강한 것을 승격할 수 있어야 한다. SupportBurst는 기본 비강조가 자연스럽다.

## 범위 내 플레이테스트 매트릭스

| 테스트 | 확인할 결과 |
|---|---|
| 몬스터 일반/강타 | 각 HitFx 설정으로 확대·기울임·슬로우 발동, Attack 원화 유지 |
| 플레이어 일반/강공격 | 일반은 비강조, 강공격은 강조, 기존 피해/공속 데이터 보존 |
| 확대/회전/슬로우 개별 해제 | 해당 요소만 사라지고 다른 요소 정상 |
| 동일 타격의 다수 피격 | 피격 대상 수만큼 확대·슬로우 누적되지 않음 |
| 연타/인디케이터 순차 공격 | 감속 중 간격 일관, 강한 효과가 약한 효과로 잘리지 않음 |
| 고정 포인터+카메라 진입/복귀 | 스와이프/가드의 오인식 없음 |
| 가드 지속+공격 손가락 overlap/lift/repress | 한 접촉 종료가 다른 접촉을 해제하지 않음 |
| 강조 중 스킬 Self/Companion 선택 | 보이는 실제 원화와 선택/범위 일치 |
| 강조 중 포션 대상/약점 조작 | 표시 위치와 입력 판정 일치 |
| 강조 중 일시정지/장면 이탈/마지막 타격 | 일시정지 UI 정상, 확대·회전·로컬 속도 복원, 다음 전투 정상 |
| 화면 비율/최대 허용 회전 | 빈 모서리·배경 틈·HUD 확대 없음 |

광범위 DPS/밸런스 회귀는 이 변경의 기본 검증 범위에 포함하지 않는다.
