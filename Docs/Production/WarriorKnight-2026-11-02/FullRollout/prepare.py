from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import json, shutil, hashlib, sys, os, time

R=Path(__file__).resolve().parents[4]
O=Path(__file__).resolve().parent
scope=json.loads((O/'Scope.json').read_text('utf-8'))
generation={e['key']:e for e in json.loads((O/'Generation.json').read_text('utf-8'))}
H=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
ready=O/'Ready';ready.mkdir(exist_ok=True)
raw=O/'Generated';raw.mkdir(exist_ok=True)
# Source helmet center/top/height -> existing production helmet center/top/height.
# This fixes actor scale from the head, never from a weapon-inclusive bbox.
anchors={
 'Ready':((951,190,170),(1420,270,260)),
 'Attack':((900,137,170),(1325,304,250)),
 'Guard':((916,135,145),(1380,332,250)),
 'ReadyLeftToRight':((795,115,190),(1260,313,250)),
 'AttackLeftToRight':((770,98,202),(1380,289,250)),
}
records=[]
for e in scope:
 key=e['key'];target=R/e['target'];before=O/'Before'/key/target.name
 assert H(target)==e['beforeSha256'],('Production changed since snapshot',key)
 assert H(Path(str(target)+'.meta'))==e['metaSha256']
 if key=='Idle':
  # Already installed and inspected v7, keep byte-for-byte.
  shutil.copyfile(target,ready/target.name)
  records.append({**e,'ready':str(ready/target.name),'afterSha256':H(target),'source':'Installed v7 unchanged'})
  continue
 basekey='Portrait' if key in ('Card','HUD') else key
 source=Path(generation[basekey]['source']);shutil.copyfile(source,raw/(basekey+'.png'))
 im=Image.open(source).convert('RGBA');canvas=tuple(e['canvas'])
 if key=='Selection':
  assert abs(im.width/im.height-canvas[0]/canvas[1])<.02
  out=im.resize(canvas,Image.Resampling.LANCZOS);transform={'uniformAspectFit':'selection same aspect'}
 elif key in ('Portrait','Card','HUD'):
  # Shared front painting, independently editable images at existing UI sizes.
  # Square upper-chest crop keeps head readable in the small HUD.
  s=im.width/1254
  crop=tuple(round(v*s) for v in (170,100,1120,1050))
  im=im.crop(crop)
  out=im.resize(canvas,Image.Resampling.LANCZOS);transform={'squarePortraitCrop':crop}
 else:
  assert im.getextrema()[3][0]==0,('Expected real alpha',key)
  a,b=anchors[key];scale=b[2]/a[2]
  if key=='Guard': im=im.crop((0,0,im.width,660))
  newsize=(round(im.width*scale),round(im.height*scale))
  painting=im.resize(newsize,Image.Resampling.LANCZOS)
  xy=(round(b[0]-a[0]*scale),round(b[1]-a[1]*scale))
  # Transparent padding may cross canvas, but no weapon/head silhouette may clip.
  box=painting.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
  assert xy[0]+box[0]>=0 and xy[0]+box[2]<=canvas[0],('Horizontal clipping',key,xy,box)
  assert xy[1]+box[1]>=0,('Top clipping',key)
  out=Image.new('RGBA',canvas);out.alpha_composite(painting,xy)
  transform={'uniformScale':scale,'offset':xy,'headAnchors':[a,b],'guardLowerCrop':660 if key=='Guard' else None}
 path=ready/target.name;out.save(path)
 records.append({**e,'ready':str(path),'source':str(source),'afterSha256':H(path),'transform':transform})
(O/'Prepared.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',20)
board=Image.new('RGB',(1440,1140),(33,34,37));d=ImageDraw.Draw(board)
for i,e in enumerate(records):
 if e['key'] in ('Card','HUD'):continue
 index=['Idle','Ready','Attack','Guard','ReadyLeftToRight','AttackLeftToRight','Portrait','Selection'].index(e['key'])
 im=Image.open(e['ready']).convert('RGBA')
 box=im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox();im=im.crop(box);im.thumbnail((460,315))
 x=index%3*480;y=index//3*380
 board.paste(im,(x+(480-im.width)//2,y+45+(315-im.height)//2),im);d.text((x+12,y+12),e['key'],font=font,fill='white')
board.save(O/'Prepared-Review.jpg',quality=96)
print('Prepared',len(records),'production PNGs, no install yet')
if '--install' in sys.argv:
 for e in records:
  p=R/e['target'];assert H(p)==e['beforeSha256'];assert H(Path(str(p)+'.meta'))==e['metaSha256']
 for e in records:
  if e['key']!='Idle':
   dest=R/e['target'];tmp=dest.with_suffix('.png.install')
   shutil.copyfile(e['ready'],tmp)
   for attempt in range(10):
    try: os.replace(tmp,dest);break
    except OSError:
     if attempt==9:raise
     time.sleep(.5)
  assert H(R/e['target'])==e['afterSha256']
  assert H(Path(str(R/e['target'])+'.meta'))==e['metaSha256']
 (O/'Installed.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
 print('Installed all 10 PNGs with original meta and dimensions')
