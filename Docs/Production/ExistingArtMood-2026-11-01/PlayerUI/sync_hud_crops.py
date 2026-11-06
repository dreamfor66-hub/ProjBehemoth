"""Mechanical re-crop of the six already-authored HUD rectangles. No painting."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,shutil
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3]
rects={'Warrior':(155,0,420,420),'Rogue':(220,10,360,360),'Barbarian':(195,20,375,375),'Samurai':(55,20,370,370),'Monk':(95,10,370,370),'Wizard':(50,0,370,370)}
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rows=[];board=Image.new('RGB',(800,6*260),(22,23,24));d=ImageDraw.Draw(board);font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
for i,(name,(x,y,w,h)) in enumerate(rects.items()):
 rel=f'Assets/Art/UI/Portraits/Angular/T_UI_Portrait_{name}.png';target=ROOT/rel;backup=HERE/'Before'/rel;backup.parent.mkdir(exist_ok=True,parents=True)
 if not backup.exists():shutil.copy2(target,backup);shutil.copy2(Path(str(target)+'.meta'),Path(str(backup)+'.meta'))
 source=ROOT/f'Assets/Art/World/Angular/Heroes/T_Sprite_Character_{name}_Portrait.png';im=Image.open(source).convert('RGBA');assert im.size==(640,640)
 result=im.crop((x,y,x+w,y+h));assert result.size==Image.open(backup).size,(name,result.size,Image.open(backup).size)
 result.save(target);assert Path(str(target)+'.meta').read_bytes()==Path(str(backup)+'.meta').read_bytes()
 rows.append({'path':rel,'source':str(source.relative_to(ROOT)).replace('\\','/'),'cropTopLeftXYWH':[x,y,w,h],'beforeSha256':sha(backup),'sourceSha256':sha(source),'afterSha256':sha(target),'metaSha256':sha(Path(str(target)+'.meta')),'canvasUnchanged':True,'rgbaPixelsChanged':Image.open(backup).convert('RGBA').tobytes()!=result.tobytes()})
 for col,painting in enumerate([Image.open(backup).convert('RGBA'),result]):
  painting.thumbnail((225,225));board.paste(painting,(col*400+80,i*260+30),painting)
 d.text((10,i*260+5),name+' Before / current source crop',font=font,fill=(215,215,207))
board.save(HERE/'HudCrops-Review.jpg',quality=95)
(HERE/'HudCrops-Installed.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
print(json.dumps({'count':len(rows),'changedPaintings':sum(r['rgbaPixelsChanged'] for r in rows),'metaPreserved':True}))
