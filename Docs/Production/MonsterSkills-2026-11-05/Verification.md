# 몬스터·스킬 변경 검증

2026-11-05 후속 사용자 지적: 우상단 고정 공격 상태 UI는 위치가 잘못된 것으로 반려됐다. 아래의 오른쪽 고정 열 관련 판정은 이전 검수 이력이며 현재 배치의 승인 근거로 사용하지 않는다. 후속 인접 자동배치도 이전 크기·위치와 달라 반려됐다. 최신 수정은 변경 전 코드/프리팹을 기준으로 원래 크기·위치를 복원하며 `../MonsterCaptionFix-2026-11-05/Verification.md`를 따른다. 몬스터 자체 원화·판정·스킬 기능 검증과는 별도다.

원본 카메라·시선·상태별 포즈가 최우선이며 DD는 그림체 입력이다. 처음 만든 측면 새 동작들은 반려 이력으로 보존하고 설치 manifest에서 제외했다. 원본 상태는 `PoseOriginals.json`과 종별 PNG로 고정했다.

| 항목 | 실행 근거 | 상태 |
|---|---|---|
| 45종 실제 DD 개체 입력·원본 상태 입력·소스 해시 | ReferenceAudit.json | 통과 |
| 원본 자세 보존 재도색 45종, 편집 가능한 5상태 PNG | Install.json / Sheets/*.review.json / 종별 runtime 감사 | 설치·실화면 대조 완료 |
| 방패 공통 프리뷰/충돌 도형 | ShieldGeometry.txt | 13 검증 통과 |
| 열참 TopToBottom / 주문 General / 방패 Guard | Assets/Editor/Verification/Results/SkillPoses-2026-11-05/Runtime.txt | Unity 통과, failures=0 |
| 지속 가드 중 독립 입력 overlap/lift/repress 3회 | 같은 SkillPoses Runtime.txt | 시뮬레이션 통과 |
| 완성된 FX 첫 프레임·고정 구도·pause | Live.txt의 FX 항목 | Unity 통과 |
| 실제 스킬 시전에서 7종 FX PNG 전달 | FXDispatch/Runtime.txt / Results.json | Unity 통과, failures=0 |
| 각 막 실제 배경·45종 5상태·Charge 약점/피격 원 | History/Full45-2026-11-05/Live.txt / Screens/ | Unity 통과, failures=0 |
| UI·약점·기절 무기 수정 후 23종 재검사 | History/Subset23-2026-11-05/Live.txt | Unity 통과, failures=0 |
| 해·달 판정/프레이밍·도적·방벽 3종 최종 재검사 | Live.txt / Screens/ | Unity 통과, failures=0 |
| 3마리 동시 Charge의 이름/타이머 표시·줄맞춤·행 분리 | Live.txt / Screens/Caption-ThreeCharges.png | Unity 통과, failures=0 |

전투 수치·DPS·전체 밸런스 스위트는 실행하지 않았다. 기존 Editor의 저장된 MainGameScene에서 요청 변경만 runtime clone으로 확인했다. 실제 터치 기기는 미검증이다. 입력 중 가드 유지·스킬 overlap/lift/repress 3회는 실제 입력 컨트롤러에 독립 접촉을 전달해 확인했다.

실제 시전 FX 증거는 20:38 새 캡처로 교체하고 전체 7장을 실제 DD 전투/효과 참고와 대조했다. 이전 시전의 floating text는 제거됐으며 `FXDispatch/VisualReview.json`에 파일 해시와 함께 기록했다. 임팩트는 처음부터 완성된 한 장을 표시하고 투명도만 감소한다. 회전·이동·찌그러뜨리기·스케일 애니메이션은 없다.

원래 Idle을 공유한 일각수·대붕·용의 Dead는 원본의 동일 구도를 보존한 별도 PNG/참조로 분리했다. 기존 Idle의 GUID와 native Sprite geometry는 유지한다. 원래 없던 Stunned는 같은 카메라 안에서 추가한 자세로 구별해 기록한다.

발견 후 수정한 항목: 공격명/타이머·방벽은 몬스터 영역 바깥 오른쪽 열로 이동하고, 이름/HP는 실제 Sprite rect/pivot/PPU 기준으로 배치한다. 박쥐는 양 날개막, 쌍두문지기는 양 머리, 갑옷은 무릎판금, 두꺼비 오른쪽 표적은 전완에 둔다. 요구 타수·반지름·피해·주기·체력은 유지했다. 해·달 우상은 기존 하단 원에 얼굴 원을 추가하여 기존 footprint와 그림 위치를 유지했다. 파계기마수 Stunned의 할버드는 단일 crop.source 교정으로 복원했으며 다른 네 상태 PNG/native Sprite의 SHA는 모두 같다.

최초 전체/23종 검수 화면의 벽 방패·열쇠는 임시 무작위 탐험 방에서 남은 벽 장식/소품이었다. 선택한 각 막의 기본 배경과 다른 문맥이어서 마지막 검수 fixture에서만 숨겼다. 제품의 방 장식이나 소품 기능을 삭제하지 않았다. 공격 없는 우상은 그림 검수용으로만 Ready/Attack을 강제하며 이때 빈 공격명/0초 캡션을 fixture에서 제외한다.

남은 작은 관찰: 대붕 Attack에서 측면 해파리의 HP가 먼 날개 끝 약 20–30px와 접한다. 몸체·약점·공격명 가독성 및 PNG 전체 표시는 확인했으며 원화 클리핑은 없다.

디자이너 편집 위치: 각 SpellData의 `readyPose`와 `castPose`. 열참은 둘 다 TopToBottom, 일반 주문의 Ready는 General, 방패 밀치기는 둘 다 Guard다. 방패 밀치기는 Warrior 전용이며 `indicators`의 공통 Shield 도형을 미리보기와 충돌에 함께 사용한다. FX 원화/표시 크기/지속 시간은 공유 `HitFxTable`에서 편집한다. 신규 생성은 기본 제공 image_gen을 사용했고 최종 프롬프트·입력·출처는 종별 `Sheets/*.review.json`, `FX/` 및 Stunned `CorrectionSourceReview.json`에 기록했다.
