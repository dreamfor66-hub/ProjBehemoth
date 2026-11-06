"""Mechanical uniform framing + QA only. All painting done by builtin imagegen."""
from pathlib import Path
import json,hashlib,shutil,sys,os,time
from PIL import Image,ImageOps,ImageDraw,ImageFont
import numpy as np
import cv2
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3]
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
before={r['id']:r for r in read(HERE/'BeforeManifest.json')}
rows=[];font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',18)
for r in read(HERE/'SelectedSources.json'):
 b=before[r['id']];old=Image.open(b['before']).convert('RGBA');source=Image.open(r['source']).convert('RGBA')
 if r['kind']=='room':
  assert source.getchannel('A').getextrema()==(255,255),r['id']
  if source.size==old.size:
   out=source;framing='None; exact original opaque canvas'
  else:
   assert abs(source.width-old.width)<=1 and abs(source.height-old.height)<=1,(r['id'],source.size,old.size)
   fitted=ImageOps.contain(source,old.size,Image.Resampling.LANCZOS)
   out=Image.new('RGBA',old.size,(0,0,0,255));offset=((old.width-fitted.width)//2,(old.height-fitted.height)//2);out.alpha_composite(fitted,offset)
   framing=dict(method='Uniform full-canvas fit and at most one black outer canvas row/column padding; no nonuniform warp or drawing edits',sourceCanvas=source.size,fittedCanvas=fitted.size,offset=offset)
 else:
  assert source.getchannel('A').getextrema()==(0,255),r['id']
  ob=old.getchannel('A').point(lambda x:255 if x>128 else 0).getbbox();nb=source.getchannel('A').point(lambda x:255 if x>128 else 0).getbbox()
  scale=min((ob[2]-ob[0])/(nb[2]-nb[0]),(ob[3]-ob[1])/(nb[3]-nb[1]))
  art=source.resize((round(source.width*scale),round(source.height*scale)),Image.Resampling.LANCZOS)
  x=round((ob[0]+ob[2])/2-(nb[0]+nb[2])/2*scale);y=round(ob[1]-nb[1]*scale)
  out=Image.new('RGBA',old.size);out.alpha_composite(art,(x,y))
  framing=dict(method='Uniform static fit original alpha128 bounds; no drawing/color/alpha extraction',scale=scale,offset=[x,y],originalBox=ob,sourceBox=nb)
 ready=HERE/'Ready'/r['target'];ready.parent.mkdir(parents=True,exist_ok=True);out.save(ready)
 data=dict(r,ready=str(ready),before=b['before'],beforeSha256=b['beforeSha256'],afterSha256=sha(ready),sourceSha256=sha(Path(r['source'])),metaSha256=b['metaSha256'],canvas=list(old.size),framing=framing,status='staged pending source-board acceptance')
 # Edge maps are diagnostic only: require nearest edge, do not force colors to match.
 def edges(im):return cv2.Canny(cv2.cvtColor(np.array(im.convert('RGB')),cv2.COLOR_RGB2GRAY),20,55)>0
 e0=edges(old);e1=edges(out)
 dist=cv2.distanceTransform((~e0).astype('uint8'),cv2.DIST_L2,3)
 data['edgeDiagnostic']=dict(oldEdgePixels=int(e0.sum()),newEdgePixels=int(e1.sum()),newEdgeMeanDistanceToOriginal=float(dist[e1].mean()),newEdgeFractionWithin2=float((dist[e1]<=2).mean()),limitation='Color/value changes alter edge thresholds; not a geometry proof or automated art approval.')
 if r['kind']=='room':
  samples=[]
  for name,box in [('floor',[732,653,800,700]),('rear',[747,280,813,340]),('columnShadow',[455,307,500,360]),('frontLeftShadow',[135,550,181,590])]:
   vals=[]
   for im in [old,out]:
    a=np.asarray(im.crop(box).convert('RGB'),dtype=float);rgb=np.median(a.reshape(-1,3),axis=0);lin=rgb/255;lin=np.where(lin<=.04045,lin/12.92,((lin+.055)/1.055)**2.4)
    vals.append(dict(rgb=rgb.tolist(),linearY=float(lin@np.array([.2126,.7152,.0722]))))
   samples.append(dict(name=name,box=box,before=vals[0],after=vals[1],limitation='Fixed location; scene decor/lighting may differ. Compare visible same material manually.'))
  data['samples']=samples
 # Same-size before/after and actual anchor strip.
 board=Image.new('RGB',(1672,1050),(15,16,16));d=ImageDraw.Draw(board)
 for i,(name,im) in enumerate([('ORIGINAL',old),('COLOR/LIGHT ONLY',out)]):
  d.text((i*836+12,6),r['id']+' '+name,font=font,fill='white')
  art=ImageOps.contain(im,(826,465),Image.Resampling.LANCZOS);board.paste(art,(i*836+(836-art.width)//2,36+(465-art.height)//2),art)
 anchor=Image.open(ROOT/'Docs/Production/ArtReset-2026-11-01/B1-ColorOnly.png').convert('RGB');anchor.thumbnail((826,465))
 board.paste(anchor,((1672-anchor.width)//2,565));d.text((12,525),'B1 accepted quiet palette anchor; not runtime composition',font=font,fill='white')
 board.save(HERE/(r['id']+'-BeforeAfter.jpg'),quality=96)
 rows.append(data)
(HERE/'ReadyManifest.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
if '--install' in sys.argv:
 accepted=set(read(HERE/'Accepted.json'))
 assert accepted=={r['id'] for r in rows},'All eleven require explicit visual acceptance before install'
 for r in rows:
  target=ROOT/r['target'];assert target.resolve().is_relative_to((ROOT/'Assets').resolve())
  assert sha(target) in [r['beforeSha256'],r['afterSha256']],'Concurrent production change: '+str(target)
  assert sha(target.with_suffix('.png.meta'))==r['metaSha256']
 for r in rows:
  target=ROOT/r['target'];tmp=HERE/'Install.tmp';shutil.copyfile(r['ready'],tmp)
  for n in range(6):
   try:os.replace(tmp,target);break
   except OSError:
    if n==5:raise
    time.sleep(.4)
  assert sha(target)==r['afterSha256']
  assert sha(target.with_suffix('.png.meta'))==r['metaSha256']
  assert Image.open(target).size==tuple(r['canvas'])
  r['status']='Actual production PNG installed; source reviewed, final composed Unity verification pending root'
 (HERE/'Installation.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
 (HERE/'AssetFiles.json').write_text(json.dumps([r['target'] for r in rows],ensure_ascii=False,indent=2),encoding='utf-8')
print('Staged',len(rows),'installed','--install' in sys.argv)
