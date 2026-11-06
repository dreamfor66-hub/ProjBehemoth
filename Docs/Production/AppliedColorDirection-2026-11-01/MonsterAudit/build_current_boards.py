"""Read-only audit of CURRENT production monster paintings. No legacy decisions imported."""
from pathlib import Path
import json,hashlib
from PIL import Image,ImageDraw,ImageFont,ImageOps
import numpy as np
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3];ASSETS=ROOT/'Assets'
inv=json.loads((ROOT/'Docs/Production/ExistingArtMood-2026-11-01/Monsters/Inventory.json').read_text(encoding='utf-8'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
font2=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',13)
roles=['portrait','idle','ready','attack','dead','stunned'];records=[]
for start in range(0,len(inv),3):
 board=Image.new('RGB',(1500,1030),(19,21,22));d=ImageDraw.Draw(board)
 d.text((10,6),'CURRENT production only / alpha-tight normalized for color review / physical size NOT implied',font=font,fill='white')
 for row,actor in enumerate(inv[start:start+3]):
  y=36+row*330
  d.text((10,y),actor['monster']+' | '+Path(actor['data']).stem,font=font,fill=(230,225,206))
  for col,role in enumerate(roles):
   x=col*250;d.text((x+8,y+25),role,font=font2,fill=(180,182,180))
   link=actor['roles'].get(role)
   if not link:d.text((x+8,y+110),'No authored role',font=font2,fill=(100,100,100));continue
   p=ASSETS/link['png'];im=Image.open(p).convert('RGBA');bbox=im.getchannel('A').point(lambda a:255 if a>16 else 0).getbbox()
   crop=im.crop(bbox);crop.thumbnail((240,255),Image.Resampling.LANCZOS)
   board.paste(crop,(x+(250-crop.width)//2,y+48+(255-crop.height)//2),crop)
   a=np.asarray(im);m=a[:,:,3]>240;rgb=a[:,:,:3][m].astype(float);l=rgb@np.array([.2126,.7152,.0722]);sat=(rgb.max(1)-rgb.min(1))/np.maximum(rgb.max(1),1)
   rec=dict(monster=actor['monster'],role=role,target='Assets/'+link['png'],data='Assets/'+actor['data'],animation='Assets/'+actor['animation'],currentSha256=sha(p),canvas=list(im.size),alpha16Bounds=bbox,contactSheet=f'Current-AllPoses-{start//3+1:02d}.jpg',diagnostic=dict(medianSRGBLuma=float(np.median(l)),p85SRGBLuma=float(np.percentile(l,85)),opaqueFractionAbove180=float((l>180).mean()),medianSaturation=float(np.median(sat)),limitation='Source-only statistics ignore display scale, lighting/material meaning, transparent geometry and runtime tint; no automated pass/fail.'))
   records.append(rec)
   d.text((x+8,y+306),sha(p)[:8]+' / Ymed '+str(round(rec['diagnostic']['medianSRGBLuma'])),font=font2,fill=(140,140,135))
 board.save(HERE/f'Current-AllPoses-{start//3+1:02d}.jpg',quality=96)
(HERE/'CurrentSourceManifest.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
print('Current roles',len(records),'unique PNG',len({r['target'] for r in records}),'boards',15)
