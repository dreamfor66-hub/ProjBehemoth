from pathlib import Path
from PIL import Image
import json,hashlib
B=Path(r'E:/Github/Proj_Behemoth/Docs/Production/AppliedColorDirection-2026-11-01');R=B.parents[2]
I=json.loads((B/'WorldAudit/Inventory.json').read_text(encoding='utf-8'))
groups={'Dog':[2,3,4,5,13,29,30,31],'Related':[6,7,8,9,59,60,61,62]}
for family,ids in groups.items():
 O=B/family; (O/'CropInputs').mkdir(parents=True,exist_ok=True);(O/'Generated').mkdir(exist_ok=True)
 rows=[]
 for e in I['entries']:
  if e['index'] not in ids:continue
  path=R/e['png'];old=B/'WorldAudit/Before'/e['png'];im=Image.open(old).convert('RGBA')
  box=im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox()
  # Stable descriptive key plus original index avoids ambiguous non-ASCII filename transport.
  key=f"{family}{e['index']:03d}"
  crop=O/'CropInputs'/f'{key}.png';im.crop(box).save(crop)
  rows.append({'key':key,'index':e['index'],'target':e['png'],'original':str(old),'inputCrop':str(crop),'canvas':list(im.size),'alpha180Box':list(box),'beforeSha256':hashlib.sha256(old.read_bytes()).hexdigest(),'metaSha256':hashlib.sha256(Path(str(path)+'.meta').read_bytes()).hexdigest(),'roles':e.get('roomObjectRoles',[])})
 (O/'Scope.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
 print(family,len(rows))

