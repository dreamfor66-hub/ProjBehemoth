# High에서 이어갈 확정 기준과 현재 상태

## 사용자 직접 선택

최신 첨부는 `B1-InkMassStudy-v3.json`의 `exec-5f689cb1-7ddf-41e3-a920-3c198d909f88.png`와 같다. 불변 원본은 `Assets/Art/References/DarkestDungeonVisual/ApprovedDirection/B1-Approved-InkAndPalette.png`. SHA256 `b2af631c27da673dad8edd855bf399c095eeafc1498fee91cde7544be02a5f53`.

“기본적으로 빡 어둡고 밝은곳만 밝은데 DD같음”, “DD후속작에 나오는 배경이라고 했을 때 믿을만한 수준의 색상”, “먹선이 큼직하게 들어간것도 좋긴함”이 선택 이유다. **원본의 색감/기본 노출/국소 빛/먹선/큰 먹면은 고정. 작은 색면 얼룩만 제거한다.** 후속 v4/v5의 매끈해진 선과 명암 변경은 채택하지 않는다. 일반적인 단순화 규칙으로 이 승인된 먹선을 또 바꾸지 않는다. High로 낮춰 개발을 이어가겠다는 사용자 전환 의도에 따라 이 기준과 상태를 저장한다.

## 얼룩 정리 첫 시도

`B1-Approved-SurfaceCleanup.json/png`는 built-in imagegen으로 만든 **미설치 후보**다. 같은 1672×941 캔버스와 주요 먹 구도는 유지되고 얼룩은 줄었다. 그러나 원본과 실제 나란히 열어보면 일부 돌 면/횃불 면이 조금 밝아졌다. 전체 평균 linear Y는 0.01206→0.01433. 이 수치만으로 합격/불합격을 결정하지 않지만, 사용자 선택의 기본 어둠을 그대로 지키는지 추가 교정·검수가 필요하다. 이를 완성본이나 다음 자산의 스타일 권위로 자동 승격하지 않는다. `ApprovedCleanup-Comparison.jpg`, `ApprovedCleanup-ComparisonMetrics.json`에 실제 비교 기록. 검정 임계값 IoU는 아주 어두운 색면도 포함하므로 먹선 이동량으로 해석하지 않는다.

다음 작업은 **선택 원본에서 내부 색면 얼룩만 조용하게 만들되 원본 노출·색온도·먹선을 바꾸지 않는 것**이다. 그 뒤 실제 문/플레이어 포함 방 구도에서 확인하고 세 막 배경/변주/목적방/문을 먼저 마친다. 이후 캐릭터→몬스터/월드 사물·NPC·동료→유물/퍽/주문/UI 순서. 배경 미확정 상태로 하위 대량 생성을 재개하지 않는다.

## 실제 프로젝트 상태

전체 아트 작업은 미완료다. 이전 AppliedColorDirection의 palette-only 완료 판정은 DD 그림체 최종 합격이 아니다. 현재 생산 파일은 임의 원복하지 않았다. 그 단계에서 설치된 배경41, 플레이어45 변경/승인5 유지, 몬스터39, world core14+related3, NPC Front7, camp1, UI22가 그대로 있다. NPC Side/Rear14와 Dog8은 미설치. 몬스터 Ready 후보와 실제 Installed39는 같지 않을 수 있으므로 `Installed.json`의 installedSha256를 실제 상태의 권위로 삼는다. UI16의 의미별 재바인딩과 importer 교정은 실제 반영됐고 효과/튜닝은 그대로다.

v5는 임시 runtime-only preview 2장을 캡처했지만 최신 사용자 선택이 아니므로 합격 근거/생산 입력으로 쓰지 않는다. 이 preview는 생산 PNG/씬/데이터를 변경하지 않았다. Editor 검증 훅의 `dd-background`는 아직 v5 JSON을 읽으므로, 다시 실행 전 새 선택/정리본으로 명시적으로 고쳐야 한다. CUA는 사용하지 않았다. 기존 Unity Editor 하나만 사용한다.

모든 하위 에이전트 생산 중단. 현재까지 읽기 전용 새 DD 진단은 `AppliedColorDirection-2026-11-01/DDStyleActorAudit/`, 몬스터 에이전트의 후속 진단 기록에 둔다. 캐릭터 보호 조건: Rogue 정확한 승인 원본 얼굴, Samurai 승인 male Selection AS IS, 사용자 수정 Warrior 검과 실제 전투 포즈/그립/종별 스케일. DD 지향은 이 보호 조건을 자의적으로 취소하지 않는다.
