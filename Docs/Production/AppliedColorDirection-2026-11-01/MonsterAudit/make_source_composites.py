"""Mechanical audit composites only. No production images/data changed."""
from pathlib import Path
import json,hashlib
from PIL import Image,ImageDraw,ImageFont,ImageOps
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3];ASSETS=ROOT/'Assets'
inv=json.loads((ROOT/'Docs/Production/ExistingArtMood-2026-11-01/Monsters/Inventory.json').read_text(encoding='utf-8'))
paths=[ASSETS/'Art/World/Angular/Restoration01/B1-Walls.png',ROOT/'Docs/Production/AppliedColorDirection-2026-11-01/B2/Ready/Assets/Art/World/Angular/Backdrops/B2-Walls.png',ASSETS/'Art/World/Angular/Backdrops/B3-Walls.png']
bg=[Image.open(p).convert('RGBA').resize((500,282),Image.Resampling.LANCZOS) for p in paths]
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',15)
records=[]
for start in range(0,len(inv),9):
 board=Image.new('RGB',(1500,1010),(15,16,17));d=ImageDraw.Draw(board)
 d.text((10,6),'CURRENT Idle normalized/source-only/no runtime tint or live scale; current NEW B1, prepared NEW B2, installed NEW B3',font=font,fill='white')
 for i,actor in enumerate(inv[start:start+9]):
  act=3 if '_B3_' in actor['data'] else 2 if '_B2_' in actor['data'] else 1
  if actor['monster']=='王':act=3
  if actor['monster']=='왕관 거신':act=3
  x=i%3*500;y=i//3*322+35;panel=bg[act-1].copy();p=ASSETS/actor['roles']['idle']['png'];im=Image.open(p).convert('RGBA');box=im.getchannel('A').point(lambda a:255 if a>16 else 0).getbbox();im=im.crop(box);im.thumbnail((292,228),Image.Resampling.LANCZOS)
  panel.alpha_composite(im,((500-im.width)//2,270-im.height));board.paste(panel.convert('RGB'),(x,y));d.text((x+8,y+286),actor['monster']+' / B'+str(act),font=font,fill='white')
  records.append(dict(monster=actor['monster'],target='Assets/'+actor['roles']['idle']['png'],act=act,background=str(paths[act-1]),backgroundSha256=hashlib.sha256(paths[act-1].read_bytes()).hexdigest(),board=f'Current-SourceComposite-{start//9+1:02d}.jpg',limitation='Alpha-tight normalized Idle, not runtime framing/scale/tint. No art modification.'))
 board.save(HERE/f'Current-SourceComposite-{start//9+1:02d}.jpg',quality=96)
(HERE/'CompositeInputs.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
print('Wrote5 current-source composition boards')
