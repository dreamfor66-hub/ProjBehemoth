from pathlib import Path
from PIL import Image
import json,hashlib,shutil
O=Path(r'E:/Github/Proj_Behemoth/Docs/Production/AppliedColorDirection-2026-11-01/Related');R=O.parents[3]
rows=json.loads((O/'Scope.json').read_text(encoding='utf-8'))
for state in ['Idle','Ready','Attack','Dead']:
 p=R/f'Assets/Art/Combat/NativeMonsterFrames/T_Sprite_Monster_가시등시련수_{state}.png'
 old=O/'Before'/p.relative_to(R);old.parent.mkdir(parents=True,exist_ok=True)
 if not old.exists():shutil.copy2(p,old);shutil.copy2(str(p)+'.meta',str(old)+'.meta')
 im=Image.open(old).convert('RGBA');box=im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox()
 key='ThornCombat'+state;crop=O/'CropInputs'/f'{key}.png';im.crop(box).save(crop)
 rows=[x for x in rows if x['key']!=key]
 rows.append({'key':key,'index':None,'target':str(p.relative_to(R)).replace('\\','/'),'original':str(old),'inputCrop':str(crop),'canvas':list(im.size),'alpha180Box':list(box),'beforeSha256':hashlib.sha256(old.read_bytes()).hexdigest(),'metaSha256':hashlib.sha256(Path(str(p)+'.meta').read_bytes()).hexdigest(),'roles':[]})
(O/'Scope.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
print('Related',len(rows))

