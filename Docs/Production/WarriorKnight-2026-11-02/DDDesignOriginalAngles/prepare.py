from pathlib import Path
from PIL import Image, ImageDraw, ImageFont, ImageOps
import cv2, numpy as np, json, hashlib, shutil, os, sys, time
O=Path(__file__).resolve().parent;R=O.parents[3]
H=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
scope=json.loads((O/'Scope.json').read_text('utf-8-sig'))
gen=json.loads((O/('Generation.json' if (O/'Generation.json').exists() else 'Generation-First.json')).read_text('utf-8-sig'))
gen={e['key']:e for e in gen}
# Visually inspected nape anchors. Only uniform framing, no local warping.
anchors={'Idle':(1.0,(610,280),(610,280)),'Guard':(1.0,(440,260),(570,280)),'Ready':(.97,(650,400),(650,420)),'Attack':(1.0,(690,260),(780,315)),'ReadyLeftToRight':(1.0,(850,300),(900,310)),'AttackLeftToRight':(1.1,(630,280),(600,260))}
ready=O/'Ready';ready.mkdir(exist_ok=True)
raw=O/'Generated';raw.mkdir(exist_ok=True)
records=[]
for e in scope[:10]:
 key=e['key'];gkey='Portrait' if key in ('HUD','Card') else key
 if gkey not in gen:continue
 source=Path(gen[gkey]['source']);shutil.copyfile(source,raw/(gkey+'.png'))
 p=R/e['target'];old=Image.open(O/'Before'/key/p.name).convert('RGBA');im=Image.open(source).convert('RGBA')
 if key=='Selection':
  assert abs(im.width/im.height-old.width/old.height)<.03
  out=im.resize(old.size,Image.Resampling.LANCZOS);transform={'sameAspectSceneFit':True}
 elif key in ('Portrait','HUD','Card'):
  # Generation edits existing independently cropped portrait, preserving portrait composition.
  b=im.getchannel('A').point(lambda v:255 if v>=128 else 0).getbbox()
  # Keep its square frame including the original edge-cropped equipment.
  fit=ImageOps.contain(im,old.size,Image.Resampling.LANCZOS)
  out=Image.new('RGBA',old.size);out.alpha_composite(fit,((old.width-fit.width)//2,(old.height-fit.height)//2));transform={'uniformPortraitFit':True}
 else:
  # New DD helmet shape; preserve nape placement without matching old skull ink.
  original=Image.open(O.parent/'Before'/p.name).convert('RGBA')
  oldBox=original.getchannel('A').point(lambda v:255 if v>128 else 0).getbbox()
  s,oldAnchor,newAnchor=anchors[key]
  xy=(round(oldBox[0]-40+oldAnchor[0]-newAnchor[0]*s),round(oldBox[1]-40+oldAnchor[1]-newAnchor[1]*s))
  painting=im.resize((round(im.width*s),round(im.height*s)),Image.Resampling.LANCZOS)
  out=Image.new('RGBA',old.size);out.alpha_composite(painting,xy)
  b=painting.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
  assert xy[0]+b[0]>=0 and xy[0]+b[2]<=out.width and xy[1]+b[1]>=0,('Weapon/head clipping',key,xy,b)
  transform={'uniformScale':s,'offset':xy,'originalNapeInCroppedInput':oldAnchor,'generatedNapeAnchor':newAnchor,'originalProductionBounds':oldBox}
 path=ready/p.name;out.save(path)
 records.append({**e,'source':str(source),'ready':str(path),'afterSha256':H(path),'transform':transform})
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',20)
board=Image.new('RGB',(1440,1140),(32,33,36));d=ImageDraw.Draw(board)
order=['Idle','Ready','Attack','Guard','ReadyLeftToRight','AttackLeftToRight','Portrait','Selection']
for e in records:
 if e['key'] not in order:continue
 i=order.index(e['key']);im=Image.open(e['ready']).convert('RGBA')
 b=im.getchannel('A').point(lambda v:255 if v>=128 else 0).getbbox();im=im.crop(b);im.thumbnail((460,315))
 x=i%3*480;y=i//3*380;board.paste(im,(x+(480-im.width)//2,y+45+(315-im.height)//2),im);d.text((x+10,y+10),e['key'],font=font,fill='white')
board.save(O/'Prepared-Review.jpg',quality=96)
(O/'Prepared.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
print([(e['key'],e['transform']) for e in records])
if '--install' in sys.argv:
 assert len(records)==10,'Full rollout only'
 # Two serialized preview paintings derive from the new independent production images.
 for e in scope[10:]:
  p=R/e['target'];old=Image.open(O/'Before'/e['key']/p.name).convert('RGBA')
  source=next(x for x in records if x['key']==('Card' if e['key']=='PreviewPortrait' else 'Idle'))
  im=Image.open(source['ready']).convert('RGBA')
  if e['key']=='PreviewPortrait':out=im.resize(old.size,Image.Resampling.LANCZOS)
  else:
   box=lambda q:q.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
   ob,nb=box(old),box(im);im=im.crop(nb);s=(ob[3]-ob[1])/im.height
   im=im.resize((round(im.width*s),ob[3]-ob[1]),Image.Resampling.LANCZOS)
   out=Image.new('RGBA',old.size);out.alpha_composite(im,(round((ob[0]+ob[2]-im.width)/2),ob[1]))
  path=ready/(e['key']+'.png');out.save(path)
  records.append({**e,'ready':str(path),'afterSha256':H(path),'source':source['target']})
 for e in records:
  p=R/e['target'];assert H(p)==e['beforeSha256'];assert H(Path(str(p)+'.meta'))==e['metaSha256']
 for e in records:
  p=R/e['target'];tmp=p.with_suffix('.png.install');shutil.copyfile(e['ready'],tmp)
  for attempt in range(12):
   try:os.replace(tmp,p);break
   except OSError:
    if attempt==11:raise
    time.sleep(.5)
  assert H(p)==e['afterSha256'];assert H(Path(str(p)+'.meta'))==e['metaSha256'];assert list(Image.open(p).size)==e['canvas']
 (O/'Installed.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
 print('Installed 12 PNGs with original metadata/canvas sizes intact.')
