from pathlib import Path
from PIL import Image
import json,hashlib,shutil
O=Path(__file__).resolve().parent;R=O.parents[3]
catalog=json.loads((R/'Docs/Production/WorldRenewal-2026-11-01/GlobalPlayerOutgameAssets.json').read_text(encoding='utf-8-sig'))
actor=next(c for c in catalog['characters'] if c['index']==2)
roles={k:actor['images'][k] for k in ['Selection','Card','Portrait / Front','idle','ready','attack','guard']};roles['HUD']='Assets/Art/UI/Portraits/Angular/T_UI_Portrait_Barbarian.png'
rows=[]
for role,t in roles.items():
 p=R/t;b=O/'Before'/t;b.parent.mkdir(parents=True,exist_ok=True)
 if not b.exists():shutil.copy2(p,b)
 m=Path(str(p)+'.meta');bm=Path(str(b)+'.meta')
 if not bm.exists():shutil.copy2(m,bm)
 im=Image.open(b).convert('RGBA');box=im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox();sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
 r={'role':role,'target':t,'original':str(b),'canvas':im.size,'alpha180Box':box,'beforeSha256':sha(b),'metaSha256':sha(bm),'alphaRange':im.getchannel('A').getextrema()}
 if role in ['idle','ready','attack','guard']:
  c=O/'CropInputs'/Path(t).name;c.parent.mkdir(parents=True,exist_ok=True);im.crop(box).save(c);r['inputCrop']=str(c)
 rows.append(r)
(O/'Scope.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(rows))
