from pathlib import Path
from PIL import Image
import json,shutil,hashlib
R=Path('E:/Github/Proj_Behemoth');O=R/'Docs/Production/AppliedColorDirection-2026-11-01/Rogue';O.mkdir(exist_ok=True)
paths=['Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Rogue_'+s+'.png' for s in ['Idle','Ready','Attack','Guard']]+['Assets/Art/World/Angular/Heroes/T_Sprite_Character_Rogue_Portrait.png','Assets/Art/UI/Outgame/T_UI_CharacterButton_Rogue.png','Assets/Art/UI/Outgame/T_UI_CharacterSelection_Rogue.png','Assets/Art/UI/Portraits/Angular/T_UI_Portrait_Rogue.png']
entries=[]
for target in paths:
 src=R/target;dst=O/'Before'/target;dst.parent.mkdir(parents=True,exist_ok=True)
 if not dst.exists():shutil.copy2(src,dst);shutil.copy2(str(src)+'.meta',str(dst)+'.meta')
 im=Image.open(dst).convert('RGBA');b=im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox();crop=O/(src.stem+'-Input.png');im.crop(b).save(crop)
 entries.append({'target':target,'before':str(dst),'input':str(crop),'bounds':b,'canvas':im.size,'beforeSha256':hashlib.sha256(dst.read_bytes()).hexdigest(),'metaSha256':hashlib.sha256(Path(str(dst)+'.meta').read_bytes()).hexdigest()})
(O/'Scope.json').write_text(json.dumps(entries,indent=2),encoding='utf-8');print('Rogue8 actual targets saved; front4 protected unchanged, rear4 color correction inputs ready.')
