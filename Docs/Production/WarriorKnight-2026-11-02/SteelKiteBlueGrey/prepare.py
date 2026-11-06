from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageOps
import cv2,numpy as np,json,hashlib,shutil,sys,os,time
O=Path(__file__).resolve().parent;R=O.parents[3]
H=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
scope=json.loads((O/'Scope.json').read_text('utf-8-sig'))
gen={e['key']:e for e in json.loads((O/'Generation.json').read_text('utf-8-sig'))}
fractions={'Idle':(.33,.04,.49,.25),'Guard':(.23,.04,.39,.24),'Ready':(.38,.16,.56,.35),'Attack':(.48,.04,.67,.27),'ReadyLeftToRight':(.51,.04,.69,.27),'AttackLeftToRight':(.26,.04,.42,.27)}
ready=O/'Ready';ready.mkdir(exist_ok=True);raw=O/'Generated';raw.mkdir(exist_ok=True);rows=[]
cached={e['key']:e for e in json.loads((O/'Prepared.json').read_text('utf-8'))} if (O/'Prepared.json').exists() else {}
for e in scope[:10]:
 key=e['key'];gkey='Portrait' if key in ('Card','HUD') else key
 if gkey not in gen:continue
 p=R/e['target'];source=Path(gen[gkey]['source']);im=Image.open(source).convert('RGBA');old=Image.open(O/'Before'/key/p.name).convert('RGBA')
 if key in cached and cached[key]['source']==str(source) and Path(cached[key]['ready']).exists() and H(Path(cached[key]['ready']))==cached[key]['afterSha256']:
  rows.append(cached[key]);continue
 shutil.copy2(source,raw/(gkey+'.png'))
 if key=='Selection':
  assert abs(im.width/im.height-old.width/old.height)<.03
  im=im.resize(old.size,Image.Resampling.LANCZOS);out=im;transform={'sceneFit':True}
 elif key in ('Portrait','Card','HUD'):
  fit=ImageOps.contain(im,old.size,Image.Resampling.LANCZOS);out=Image.new('RGBA',old.size);out.alpha_composite(fit,((old.width-fit.width)//2,(old.height-fit.height)//2));transform={'portraitFit':True}
 else:
  inp=Image.open(O/'Inputs'/(key+'.png')).convert('RGBA');f=fractions[key]
  box=tuple(round(v*(inp.width if i%2==0 else inp.height)) for i,v in enumerate(f))
  tpl=cv2.cvtColor(np.asarray(inp.crop(box)),cv2.COLOR_RGBA2GRAY);src=cv2.cvtColor(np.asarray(im),cv2.COLOR_RGBA2GRAY)
  best=(-1,None,None)
  for s in np.arange(.70,1.41,.005):
   a=cv2.resize(src,None,fx=float(s),fy=float(s),interpolation=cv2.INTER_AREA)
   m=cv2.matchTemplate(a,tpl,cv2.TM_CCOEFF_NORMED)
   # Helmet is in the upper central half, never match a similar pauldron below.
   yy,xx=np.ogrid[:m.shape[0],:m.shape[1]]
   valid=(yy<.45*a.shape[0])&(xx>.12*a.shape[1])&(xx<.75*a.shape[1])
   m=np.where(valid,m,-1);_,score,_,loc=cv2.minMaxLoc(m)
   if score>best[0]:best=(score,float(s),loc)
  score,s,loc=best;assert score>.6,(key,'helmet framing needs review',best)
  xy=(round(e['crop'][0]+box[0]-loc[0]),round(e['crop'][1]+box[1]-loc[1]))
  painting=im.resize((round(im.width*s),round(im.height*s)),Image.Resampling.LANCZOS);out=Image.new('RGBA',old.size);out.alpha_composite(painting,xy)
  b=painting.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
  assert xy[0]+b[0]>=0 and xy[0]+b[2]<=out.width and xy[1]+b[1]>=0,(key,'equipment clipped',xy,b)
  transform={'uniformScale':s,'offset':xy,'helmetMatchScore':score,'template':box}
 path=ready/p.name;out.save(path);rows.append({**e,'source':str(source),'ready':str(path),'afterSha256':H(path),'transform':transform})
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',20);board=Image.new('RGB',(1440,1140),(30,32,35));d=ImageDraw.Draw(board)
order=['Idle','Ready','Attack','Guard','ReadyLeftToRight','AttackLeftToRight','Portrait','Selection']
for e in rows:
 if e['key'] not in order:continue
 i=order.index(e['key']);im=Image.open(e['ready']).convert('RGBA');im=im.crop(im.getchannel('A').point(lambda v:255 if v>=128 else 0).getbbox());im.thumbnail((460,315));x=i%3*480;y=i//3*380
 board.paste(im,(x+(480-im.width)//2,y+45+(315-im.height)//2),im);d.text((x+10,y+10),e['key'],font=font,fill='white')
board.save(O/'Prepared-Review.jpg',quality=96)
(O/'Prepared.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
print([(e['key'],e['transform']) for e in rows])
if '--install' in sys.argv:
 assert len(rows)==10,'Full rollout required'
 for e in scope[10:]:
  p=R/e['target'];old=Image.open(O/'Before'/e['key']/p.name).convert('RGBA');source=next(x for x in rows if x['key']==('Card' if e['key']=='PreviewPortrait' else 'Idle'));im=Image.open(source['ready']).convert('RGBA')
  if e['key']=='PreviewPortrait':out=im.resize(old.size,Image.Resampling.LANCZOS)
  else:
   box=lambda q:q.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
   ob,nb=box(old),box(im);im=im.crop(nb);s=(ob[3]-ob[1])/im.height;im=im.resize((round(im.width*s),ob[3]-ob[1]),Image.Resampling.LANCZOS);out=Image.new('RGBA',old.size);out.alpha_composite(im,(round((ob[0]+ob[2]-im.width)/2),ob[1]))
  path=ready/(e['key']+'.png');out.save(path);rows.append({**e,'ready':str(path),'afterSha256':H(path),'source':source['target']})
 for e in rows:
  p=R/e['target'];assert H(p)==e['beforeSha256'],str(p);assert H(Path(str(p)+'.meta'))==e['metaSha256']
 for e in rows:
  p=R/e['target'];tmp=p.with_suffix('.png.install');shutil.copy2(e['ready'],tmp)
  for attempt in range(12):
   try:os.replace(tmp,p);break
   except OSError:
    if attempt==11:raise
    time.sleep(.5)
  assert H(p)==e['afterSha256'];assert H(Path(str(p)+'.meta'))==e['metaSha256'];assert list(Image.open(p).size)==e['canvas']
 (O/'Installed.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8');print('Installed 12 PNGs; metadata/canvas preserved.')
