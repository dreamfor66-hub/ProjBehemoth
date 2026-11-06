from pathlib import Path
from PIL import Image
import json,shutil,hashlib,os
O=Path(__file__).resolve().parent;R=O.parents[3]
H=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
pairs=[('Assets/Art/Characters/Portraits/Warrior/T_Sprite_Character_Warrior_Thumbnail.png','Assets/Art/UI/Outgame/T_UI_CharacterButton_Warrior.png'),('Assets/Art/Characters/Combat/Warrior/T_Sprite_Character_Warrior_Idle.png','Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png')]
records=[]
for rel,src in pairs:
 p=R/rel;source=R/src;meta=Path(str(p)+'.meta');backup=O/'BeforePreviews'/p.name
 backup.parent.mkdir(exist_ok=True)
 assert not backup.exists(),'Inspect before rerun'
 shutil.copyfile(p,backup);shutil.copyfile(meta,Path(str(backup)+'.meta'))
 old=Image.open(backup).convert('RGBA');im=Image.open(source).convert('RGBA')
 if 'Thumbnail' in rel:
  out=im.resize(old.size,Image.Resampling.LANCZOS)
 else:
  bounds=lambda q:q.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
  ob,nb=bounds(old),bounds(im);im=im.crop(nb);s=(ob[3]-ob[1])/im.height
  im=im.resize((round(im.width*s),ob[3]-ob[1]),Image.Resampling.LANCZOS)
  out=Image.new('RGBA',old.size);out.alpha_composite(im,(round((ob[0]+ob[2]-im.width)/2),ob[1]))
 temp=p.with_suffix('.png.install');out.save(temp,format='PNG');os.replace(temp,p)
 records.append(dict(target=rel,source=src,beforeSha256=H(backup),afterSha256=H(p),metaSha256=H(meta),canvas=out.size))
(O/'PreviewInstalled.json').write_text(json.dumps(records,indent=2),encoding='utf-8')
print('Updated two serialized prefab/scene preview paintings')
