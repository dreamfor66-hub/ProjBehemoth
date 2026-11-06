from pathlib import Path
import json,hashlib
from collections import Counter
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3]
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
sources=read(HERE/'CurrentSourceManifest.json');decision={r['monster']:r for r in read(HERE/'SpeciesDecisions.json')}
assert set(decision)=={r['monster'] for r in sources}
targets=[]
for r in sources:
 p=ROOT/r['target'];assert hashlib.sha256(p.read_bytes()).hexdigest()==r['currentSha256'],'Source changed during audit: '+r['target']
 d=decision[r['monster']];targets.append(dict(r,priority=d['priority'],finding=d['finding'],constraints=d['constraints'],action='Color/value-only candidate after background runtime check' if d['priority']=='P1-color' else 'Conditional local material review; no blanket regeneration' if d['priority'].startswith('P2') else 'Preserve current painting unless actual runtime reveals a specific issue'))
(HERE/'AllRoleDecisions.json').write_text(json.dumps(targets,ensure_ascii=False,indent=2),encoding='utf-8')
for filename,pred in [('FirstColorCandidates.json',lambda r:r['priority']=='P1-color'),('ConditionalMaterialCandidates.json',lambda r:r['priority'].startswith('P2')),('PreserveCurrentTargets.json',lambda r:r['priority']=='KEEP-current')]:
 rows={r['target']:r for r in targets if pred(r)}
 (HERE/filename).write_text(json.dumps(list(rows.values()),ensure_ascii=False,indent=2),encoding='utf-8')
text=['# 現 원본 몬스터 색·명암 독립 감사','',
'상태: **읽기 전용 완료, 제작 대기.** 기존 재도색/반려본/옛 유지 판정을 근거로 사용하지 않았다. 현재 실제 생산 파일에서 새로 만든15장 전체 자세 비교판과5장 새배경 소스 합성판을 모두 열었다. 실파일45종의240역할 연결/235고유PNG를 확인했고, 감사 완료 시 전부 해시가 감사 시작 때와 동일함을 확인했다. 원화 생성·설치·PNG/meta/data/code 수정·Unity 실행은 하지 않았다.','',
'## 기준과 한계','',
'실제 사용자 DD01/03 원본을 다시 열었다. DD01의 낮은 전체 노출과 DD03의 밝은 조명 아래 배우를 함께 보았으므로, 밝은 뼈/흰 털/금속이 존재한다는 것만으로 실패 판정하지 않았다. 문제는 광원이 아닌 넓은 몸 면이 같은 높은 값/채도로 드러나 새 어두운 방과 분리되는가다. 이전처럼 눈/표정/얼굴/실루엣을 마음대로 재설계하거나 잔균열·잡티·털가시를 추가하는 것은 해결안이 아니다.','',
'배경은 새 B1 실제설치, 새 B2 prepared Ready(감사 당시 production에는 아직 이전 밝은 원본이 있어 Ready를 명시적으로 사용), 새 B3 실제설치 원화다. `CompositeInputs.json`에 정확한 경로와 해시를 남겼다. 현재 회수견/NPC/플레이어는 이45종 범위가 아니다.','',
'`Current-AllPoses-01`부터15까지는 현재 각PNG의 알파 경계를 잘라 같은 비교칸에 비례 축소한 **색/표면 감사판**이다. 원래 종별 실표시 크기나 약점/physics/카메라/런타임 tint를 검증하지 않는다. `Current-SourceComposite-01`부터05까지도 같은 이유로 normalized Idle 그림과 새 방을 기계적으로 합성한 자료이지 GameView가 아니다. 특수종은 비교를 위해 B1 또는 왕관거신B3에 놓았으며 실제 출현 막 보증이 아니다. 모든 pose를 본 근거는15개 원본판이고 합성은 Idle의 환경 대비를 보조한다.','',
'## 먼저 확인할 큰 색면','',
'종토끼(cream-white 전신), 해우상(gold-yellow 몸과 흰 천), 뱀수문장(pale 몸+금테), 왕관거신(넓은 밝은 갑주), 재가고일(밝은 석재 전신), 경종사냥개(밝은 회녹색 몸), 쌍두문지기(밝은 olive 피부), 철갑사마귀(갑각+낫날), 폭풍해파리(넓은 푸른 촉수), 거울나방(cream털+큰 날개무늬), 미궁스핑크스(갈기/전지/흉부), 겨울의일각수(밝은 몸+붕대), 일식키메라(노랑갈기/붉은뿔/olive몸), 철니미믹(gold띠+분홍혀)을 첫 색/명암 후보로 제안한다. 이는 전부 새로 그리라는 지시가 아니며, 각 기존 면의 색/밝기 관계만 고치는 범위로 제한한다.','',
'반대로 가면성가수·장막예언자·핏빛백작·회수꾼도적은 큰 몸 면이 이미 충분히 낮다. 쌍각파수꾼·결정성게·깃바늘정령·엄니순례자도 낮은 본체와 제한된 ivory/수정 초점이 분리된다. 이들을 같은 생산 배치로 일괄 재생성하면 이미 맞는 결과를 훼손할 위험이 더 크다.','',
'## 종별 근거와 상태별 예외','',
'|종|우선순위|현재 직접 확인한 색/값 근거 및 상태 차이|다음 검토의 보존 범위|','|---|---|---|---|']
for name,d in decision.items():text.append('|'+name+'|'+d['priority']+'|'+d['finding']+'|'+d['constraints']+'|')
text += ['', '## 정확한 target 연결','',
'`FirstColorCandidates.json`: 먼저 색/명암을 확인할 PNG별 경로·현재해시·data/animation·상태·판정. `ConditionalMaterialCandidates.json`: 낮은 우선도의 부분 재료 검토. `PreserveCurrentTargets.json`: 현재 그림 유지 우선. `AllRoleDecisions.json`: 같은PNG를 참조하는 역할까지 포함한 모든240연결. `CurrentSourceManifest.json`: 각 실제 원화·canvas·알파경계·비교판·해시.','',
'Idle/Dead 또는 Idle/Ready가 같은 PNG/같은 RGBA를 재사용하는 경우 새 자세를 만들지 않는다. 실제 존재하지 않는 Stunned를 추가하지 않는다. 같은 난도의 훈련인형은 서로 다른 GUID/PNG를 갖는 상태를 보존한다. 원래 인형의 픽셀 렌더링/장난감 광택 문제는 별도로 남겼지만, 이를 더 많은 잡티나 new contour로 해결하라고 제안하지 않는다.','',
'퍽/유물UI·사물 단계와 합치거나 기존효과/전투수치를 바꾸는 감사가 아니다. 배경 GameView 확인 후 배우 작업을 열어도 처음부터45종 전체를 재생성하지 말고, 위 첫 후보 중 실제 게임에서 큰 면이 뜨는 대상을 순서대로 대조해야 한다. 전체적으로 같은 노출을 곱하는 global filter 또는 계속 추가되는 수동 tint로 가리는 방식은 소스 재질 문제/국부 빛을 구분하지 못한다.','',
'Source 통계는 색면 위치/재료 의미를 모르는 참고치다. 중앙값/밝은픽셀 비율 숫자로 자동통과시키지 않았다. 최종 통과 숫자는 제시하지 않으며 실제 GameView 조건을 봐야 배우의 어둠/읽힘이 완성된다.']
(HERE/'Review.md').write_text('\n'.join(text),encoding='utf-8')
print('Read-only decision coverage:',len(decision),'species',len(targets),'role links',len({r['target'] for r in targets}),'unique PNG; all source hashes unchanged')
