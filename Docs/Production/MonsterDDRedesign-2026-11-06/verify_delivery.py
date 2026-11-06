"""Final scoped file checks. No gameplay tuning or art mutations."""
from pathlib import Path
import json,re,hashlib
f=Path(__file__).resolve().parent;project=f.parents[2]
rows=json.loads((f/'Install.json').read_text(encoding='utf-8'))['items']
log=(f/'All45-States.txt').read_text(encoding='utf-8')
assert len(rows)==45
assert log.rstrip().endswith('COMPLETE failures=0')
assert log.count('five distinct authored poses')==45
assert log.count('fixed species scale, no procedural pose movement')==45
guardLog=(f/'GuardHeader-Runtime.txt').read_text(encoding='utf-8')
assert guardLog.rstrip().endswith('COMPLETE failures=0')
assert guardLog.count('five distinct authored poses')==4
inventory=json.loads((f.parent/'MonsterSkills-2026-11-05/Inventory.json').read_text(encoding='utf-8'))['monsters']
guidPaths={}
for root in [project/'Assets/Art',project/'Assets/Data']:
 for meta in root.rglob('*.meta'):
  match=re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8'),re.M)
  if match:guidPaths[match[1]]=meta.with_suffix('')
from PIL import Image
frameCount=0
for row in rows:
 assert (f/'Installed'/(row['species']+'.txt')).read_text(encoding='utf-8')==row['sourceHash']
 data=(project/row['monster']).read_text(encoding='utf-8')
 library=guidPaths[re.search(r'combatAnimation: \{fileID: [^,]+, guid: (\w+)',data)[1]].read_text(encoding='utf-8')
 paths=[]
 for state in ['idle','ready','attack','stunned','dead']:
  sp=guidPaths[re.search(r'^  '+state+r': \{fileID: [^,]+, guid: (\w+)',library,re.M)[1]]
  paths.append(sp if sp.suffix=='.png' else sp.with_suffix('.png'))
 assert len(set(paths))==5,row['species']
 for p in paths:
  im=Image.open(p).convert('RGBA')
  assert im.getchannel('A').getextrema()[0]<13,p
  before=f/'Before'/(str(p.relative_to(project))+'.meta')
  if before.exists():
   old=re.search(r'^guid: (\w+)',before.read_text(encoding='utf-8'),re.M)[1]
   new=re.search(r'^guid: (\w+)',Path(str(p)+'.meta').read_text(encoding='utf-8'),re.M)[1]
   assert old==new,p
  frameCount+=1
changes=json.loads((f/'WeakPointChanges.json').read_text(encoding='utf-8'))
for change in changes:
 before=(f/'BeforeWeakPoints'/change['path']).read_text(encoding='utf-8')
 after=(project/change['path']).read_text(encoding='utf-8')
 pattern=r'localPosition: \{x: [^,]+, y: [^}]+\}'
 assert re.sub(pattern,'POSITION',before)==re.sub(pattern,'POSITION',after),change['path']
geometry=json.loads((f/'WeakPointGeometry.json').read_text(encoding='utf-8'))
assert not [(r['species'],p) for r in geometry for a in r['attacks'] for p in a['points'] if p['alpha']<120]
result=dict(species=len(rows),independentEditablePosePNGs=frameCount,liveStateSpecies=45,liveFailures=0,positionOnlyChargePatterns=len(changes),weakPointCentersOnArtwork=True,pngGuidsPreserved=True)
(f/'Verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result,ensure_ascii=False))

