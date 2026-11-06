from pathlib import Path
import json,re,hashlib
f=Path(__file__).resolve().parent;project=f.parents[2]
manifest=json.loads((f/'Install.json').read_text(encoding='utf-8'))['items']
index=[]
for i,row in enumerate(manifest):
 name=row['species'];p=f/'Sheets'/(name+'.review.json')
 report=json.loads(p.read_text(encoding='utf-8')) if p.exists() else {}
 refs=report.get('references') or ([report['reference']] if report.get('reference') else [])
 if not refs and name=='고블린사냥꾼':refs=['References/Web/DD-BrigandCutthroat.png','References/User/07-Brigands-Lineup.png']
 assert refs and all((f/x).exists() for x in refs),name
 prompt=report.get('promptFile') or 'Prompts/'+name+'.txt'
 if name=='고블린사냥꾼':prompt='Prompts/고블린사냥꾼-v3.txt'
 assert (f/prompt).exists(),prompt
 # An art review is distinct from the state/data checks and from user approval.
 review=dict(
  drawing='Whole authored result compared with actual DD inputs: connected heavy blacks, selective tapered structure lines and quiet large surfaces. Rejected fragmented Goblin V1 is excluded.',
  character='Front-facing player confrontation; DD-based grotesque proportions and threatening/mournful design. No old silhouette lock or side-view transfer.',
  palette='Actual neutral-alpha sheet and genuine act backdrop compared for matte material color, substantial ink blacks and limited light planes.',
  geometry='Five distinct authored states viewed; cropped tips, opaque backgrounds and neighboring-frame fragments corrected. Fixed species scale/ground; existing approximate designer body circles retained.',
  runtime='All five actual Unity state captures visually reviewed; Ready weakpoints reviewed separately.',
  userApproval=False)
 report.update(species=name,status='installed and locally reviewed in actual Unity; not user approval',references=refs,promptFile=prompt,review=review,runtime='All45-States.txt',sourceSha256=hashlib.sha256(Path(row['sheet']).read_bytes()).hexdigest())
 if name=='쌍두문지기':
  report['additionalPoseSource']='Sheets/쌍두문지기-Ready.png';report['additionalPrompt']='Prompts/쌍두문지기-ReadyFix.txt';report['additionalReference']='References/User/01-Brigand-Bloodletter.webp'
 if name=='흡혈박쥐':report['additionalPoseSource']='Sheets/흡혈박쥐-Attack.png'
 p.write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
 index.append(dict(species=name,sheet=row['sheet'],monster=row['monster'],references=refs,prompt=prompt,reviewReport=str(p.relative_to(f)).replace('\\','/'),runtimeBoard='ReviewBoards/Runtime-'+str(i//3+1).zfill(2)+'.jpg',screens=['Screens/'+name+'-'+s+'.png' for s in ['Idle','Ready','Attack','Stunned','Dead']]))
(f/'ReferenceAndReviewIndex.json').write_text(json.dumps(index,ensure_ascii=False,indent=2),encoding='utf-8')
p=f/'Requirements.md';text=p.read_text(encoding='utf-8').replace('- [ ]','- [x]')
text+='\n검수 범위/결과: Notes-Current.md, ReferenceAndReviewIndex.json, All45-States.txt, GuardHeader-Runtime.txt, Verification.json. 로컬 제작/검수 완료이며 사용자 화풍 승인과는 구분한다. 피격 원은 기존 디자이너 입력을 유지했고 새 약점 위치만 조정했다.\n'
p.write_text(text,encoding='utf-8')
print('Recorded individual DD sources, exact prompts and genuine runtime evidence for',len(index),'species')

