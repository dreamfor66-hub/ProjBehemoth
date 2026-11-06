"""Uniform import framing only; all painting edits use built-in imagegen."""
from pathlib import Path
from PIL import Image, ImageDraw
import json, hashlib, shutil

OUT=Path(__file__).resolve().parent
ROOT=OUT.parents[2]
source=Path('C:/Users/user/.codex/generated_images/01a1a7ac-acf5-7472-ad38-882419eee974/exec-66ac2827-e2de-4acd-9676-55ff41cac484.png')
world_path=ROOT/'Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png'
combat_path=ROOT/'Assets/Art/Characters/Combat/Warrior/T_Sprite_Character_Warrior_Idle.png'
digest=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
prior=OUT.parent/'WarriorIdleNaturalGrip-2026-11-06'
protected=json.loads((prior/'ProtectedHashes.json').read_text())
assert all(digest(ROOT/'Assets'/p)==h for p,h in protected.items())
for p in [world_path,combat_path]:
 backup=OUT/'Before'/p.relative_to(ROOT/'Assets')
 backup.parent.mkdir(parents=True,exist_ok=True)
 if not backup.exists():
  shutil.copy2(p,backup)
  shutil.copy2(str(p)+'.meta',str(backup)+'.meta')
shutil.copy2(source,OUT/'Generated-Idle.png')
shutil.copytree(OUT.parent/'WarriorIdleUserPose-2026-11-06/References',OUT/'References',dirs_exist_ok=True)
shutil.copy2(prior/'ProtectedHashes.json',OUT/'ProtectedHashes.json')
im=Image.open(source).convert('RGBA')
old=Image.open(prior/'Idle-Review.png').convert('RGBA')
mask=lambda p:p.getchannel('A').point(lambda a:255 if a>128 else 0)
head=lambda p:mask(p).crop((0,0,p.width,200)).getbbox()
ob,nb=head(old),head(im)
scale=(ob[2]-ob[0])/(nb[2]-nb[0])
xy=(round(850+(ob[0]+ob[2])/2-(nb[0]+nb[2])/2*scale),round(890+ob[1]-nb[1]*scale))
paint=im.resize((round(im.width*scale),round(im.height*scale)),Image.Resampling.LANCZOS)
world=Image.new('RGBA',(2896,2704))
world.alpha_composite(paint,xy)
world.save(world_path)
# The same painting's ordinary editable preview fits its original canvas without
# cropping the newly lowered shield. Runtime head framing is fixed above.
bounds=mask(world).getbbox()
head_x=850+(ob[0]+ob[2])/2
head_y=890+ob[1]
preview_scale=min(405/1390,(422-119)/(bounds[3]-head_y))
px=round(235-(head_x-xy[0])*preview_scale)
py=round(119-(head_y-xy[1])*preview_scale)
preview=Image.new('RGBA',(518,432))
preview_paint=paint.resize((round(paint.width*preview_scale),round(paint.height*preview_scale)),Image.Resampling.LANCZOS)
assert px>=0 and py>=0 and px+preview_paint.width<=518 and py+preview_paint.height<=432
preview.alpha_composite(preview_paint,(px,py))
preview.save(combat_path)
paint.save(OUT/'Idle-Review.png')
for p in [world_path,combat_path]:
 backup=OUT/'Before'/p.relative_to(ROOT/'Assets')
 assert digest(str(p)+'.meta')==digest(str(backup)+'.meta')
assert all(digest(ROOT/'Assets'/p)==h for p,h in protected.items())
record=dict(mode='built-in imagegen edit',source=str(source),
 poseTarget=str(OUT/'References/User-Pose-UpperBody.png'),
 outputs={str(p):digest(p)for p in [world_path,combat_path]},
 framing=dict(method='uniform scaling and transparent padding only; runtime helmet center/top/width matched',
 uniformScale=scale,worldOffset=xy,worldCanvas=[2896,2704],previewCanvas=[518,432],previewScale=preview_scale),
 protectedFilesUnchanged=len(protected),metadataPreserved=True)
(OUT/'Installation.json').write_text(json.dumps(record,indent=2),encoding='utf-8')
# Review board: source pixels beside final painting, no repainted pose reference.
ref=Image.open(OUT/'References/User-Pose-UpperBody.png').convert('RGB')
ref.thumbnail((410,560))
render=paint.copy();render.thumbnail((650,570))
board=Image.new('RGB',(1100,630),(30,29,28))
draw=ImageDraw.Draw(board)
draw.text((20,16),'User-supplied rear pose (original crop)',fill=(235,225,205))
draw.text((450,16),'Warrior Idle / pose-target edit',fill=(235,225,205))
board.paste(ref,(20,60))
board.paste(render,(450,45),render)
board.save(OUT/'Reference-Comparison.png')
print(json.dumps(record,indent=2))
