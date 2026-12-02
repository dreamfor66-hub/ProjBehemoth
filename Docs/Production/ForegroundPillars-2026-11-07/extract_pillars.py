from pathlib import Path
import json,hashlib
from PIL import Image,ImageDraw
r=Path('E:/Github/Proj_Behemoth');o=r/'Docs/Production/ForegroundPillars-2026-11-07';out=r/'Assets/Art/World/Foreground';out.mkdir(parents=True,exist_ok=True)
paths=json.loads((o/'Sources.json').read_text(encoding='utf-8'))
# Hand traced contours in the source painting's shared 1672 x 941 canvas.
# The whole shaft and the projecting plinth are retained. Never scale/repaint RGB.
left=[(82,0),(274,0),(260,410),(284,434),(282,455),(307,483),(315,688),(198,714),(23,705),(31,488),(47,474),(48,452),(72,428)]
right=[(1390,0),(1595,0),(1606,410),(1633,434),(1632,455),(1650,480),(1658,709),(1478,715),(1344,686),(1344,488),(1362,466),(1380,445),(1385,425)]
rows=[]
for idx,rel in enumerate(paths):
 p=r/rel;im=Image.open(p).convert('RGBA');w,h=im.size
 if w<1000 or im.getchannel("A").getextrema()[0]<255:continue
 row={'background':rel,'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'width':w,'height':h}
 stem=p.stem.replace('T_UI_Room_','').replace('-Walls','')
 for side,poly in [('left',left),('right',right)]:
  pts=[(round(x*w/1672),round(y*h/941)) for x,y in poly]
  mask=Image.new('L',(w,h));ImageDraw.Draw(mask).polygon(pts,fill=255)
  box=mask.getbbox();crop=im.crop(box);crop.putalpha(mask.crop(box))
  path=out/f'T_UI_Room_{stem}_Pillar{side.title()}.png';crop.save(path)
  a=crop.getchannel('A');assert Image.composite(crop,im.crop(box),a).convert('RGB').tobytes()==im.crop(box).convert('RGB').tobytes()
  row[side]=path.relative_to(r).as_posix();row[side+'Placement']={'x':box[0]/w,'y':1-box[3]/h,'width':(box[2]-box[0])/w,'height':(box[3]-box[1])/h}
  row[side+'Pixels']={'x':box[0],'y':box[1],'width':box[2]-box[0],'height':box[3]-box[1]}
 rows.append(row)
(o/'Manifest.json').write_text(json.dumps({'entries':rows},ensure_ascii=False,indent=2),encoding='utf-8')
sheet=Image.new('RGB',(1500,((len(rows)+4)//5)*320),(65,65,65));d=ImageDraw.Draw(sheet)
for i,row in enumerate(rows):
 x=(i%5)*300;y=(i//5)*320;d.text((x,y),f'{i}: {Path(row["background"]).stem}',fill='white')
 for s,dx in [('left',0),('right',150)]:
  im=Image.open(r/row[s]);im.thumbnail((145,290));sheet.paste(im,(x+dx,y+25),im)
sheet.save(o/'Cutouts.jpg')
print(len(rows),'backgrounds;',len(rows)*2,'exact-pixel cutouts')
