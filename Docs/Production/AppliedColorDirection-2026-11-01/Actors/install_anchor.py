from pathlib import Path
from PIL import Image,ImageDraw
import json,shutil,sys,hashlib
R=Path('E:/Github/Proj_Behemoth');O=R/'Docs/Production/AppliedColorDirection-2026-11-01/Actors'
j=json.loads((O/'Warrior-Idle-Input.json').read_text());src=Path(sys.argv[1]);im=Image.open(src).convert('RGBA');old=Image.open(O/'Before'/j['target']).convert('RGBA')
b=im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox();a=j['crop'];s=min((a[2]-a[0])/(b[2]-b[0]),(a[3]-a[1])/(b[3]-b[1]));crop=im.crop(b);crop=crop.resize((round(crop.width*s),round(crop.height*s)),Image.Resampling.LANCZOS)
out=Image.new('RGBA',tuple(j['canvas']));out.alpha_composite(crop,(round((a[0]+a[2]-crop.width)/2),a[3]-crop.height));out.save(R/j['target'])
j.update(source=str(src),uniformScale=s,installedSha256=hashlib.sha256((R/j['target']).read_bytes()).hexdigest());(O/'Warrior-Idle-Installed.json').write_text(json.dumps(j,indent=2))
bg=Image.open(R/'Docs/Production/AppliedColorDirection-2026-11-01/Root/B1-Composed-Occluded.png').convert('RGBA');boards=[]
for actor,label in [(old,'ORIGINAL ACTOR on NEW background - source composition'),(out,'COLOR-CORRECTED ACTOR on NEW background - source composition')]:
 scene=bg.copy();body=actor.crop(a);body.thumbnail((800,555),Image.Resampling.LANCZOS);scene.alpha_composite(body,(round((bg.width-body.width)/2+90),440));scene=scene.convert('RGB');scene.thumbnail((1000,563));p=Image.new('RGB',(1000,598),(15,16,17));p.paste(scene,(0,35));ImageDraw.Draw(p).text((8,8),label,fill=(220,220,220));boards.append(p)
board=Image.new('RGB',(2000,598));board.paste(boards[0],(0,0));board.paste(boards[1],(1000,0));board.save(O/'Warrior-Idle-SourceComposition.jpg',quality=95)
print('Installed Warrior Idle actual PNG; uniform framing only; original meta untouched.')
