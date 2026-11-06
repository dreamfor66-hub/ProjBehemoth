"""Mechanical staging/QA and guarded PNG copy only; never repaint color/alpha."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageFilter
import json,hashlib,shutil,sys
import numpy as np
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3]
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
inv={r['target']:r for r in json.loads((HERE/'Inventory.json').read_text('utf-8'))}
jobs=json.loads((HERE/'Selected.json').read_text('utf-8'))
font=ImageFont.truetype('C:/Windows/Fonts/consola.ttf',16)
results=[]
def srgb_y(rgb):
 c=np.asarray(rgb,dtype=float)/255;c=np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4)
 return float(np.dot(c,[.2126,.7152,.0722]))
for j in jobs:
 e=inv[j['target']];dst=ROOT/j['target'];before=HERE/'Before'/j['target'];im=Image.open(j['source']).convert('RGBA');old=Image.open(e['source']).convert('RGBA')
 targetsize=Image.open(before).size
 originalGeneratedSize=list(im.size)
 if im.size!=targetsize:
  # Only a fully transparent surplus bottom/right row may be discarded for a transparent door.
  if e['kind']=='door' and im.width==targetsize[0] and im.height==targetsize[1]+1 and im.getchannel('A').crop((0,targetsize[1],im.width,im.height)).getextrema()==(0,0):
   im=im.crop((0,0,*targetsize));fit='Removed one fully transparent bottom generator row; no visible pixel/scale/position changed.'
  elif e['kind']=='door' and im.width==targetsize[0]-1 and im.height==targetsize[1]:
   padded=Image.new('RGBA',targetsize,(0,0,0,0));padded.paste(im,(0,0));im=padded;fit='Added one transparent outer-right canvas column; no source artwork pixel/scale/position changed.'
  else:raise AssertionError((j['key'],'canvas mismatch requiring review',im.size,targetsize))
 else:fit='Exact original native canvas, no resampling/padding/warping.'
 staged=HERE/'Ready'/j['target'];staged.parent.mkdir(parents=True,exist_ok=True)
 if originalGeneratedSize==list(targetsize):shutil.copy2(j['source'],staged)
 else:im.save(staged)
 assert sha(str(dst)+'.meta')==e['metaSHA256'],j['target']
 a0=np.array(old);a1=np.array(im)
 bbox0=old.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox();bbox1=im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox()
 aa=a0[:,:,3]>=180;bb=a1[:,:,3]>=180
 alpha_iou=float((aa&bb).sum()/max(1,(aa|bb).sum())) if a0.shape==a1.shape else None
 # This is a local no-translation diagnostic, NOT a geometry pass or an image alignment.
 black0=(np.max(a0[:,:,:3],axis=2)<=12)&aa
 black1=(np.max(a1[:,:,:3],axis=2)<=16)&bb
 close=np.array(Image.fromarray((black1*255).astype('uint8')).filter(ImageFilter.MaxFilter(7)))>0
 retained=float((black0&close).sum()/max(1,black0.sum()))
 rois={}
 if e['kind']=='wall':
  for name,roi in {'left_pier':(465,230,525,300),'far_stone':(750,280,880,330),'floor':(740,650,880,690)}.items():
   vals=[]
   for a in (a0,a1):
    r=a[roi[1]:roi[3],roi[0]:roi[2],:3];med=np.median(r.reshape(-1,3),axis=0)
    vals.append({'medianRGB':[round(float(x),2) for x in med],'linearY':round(srgb_y(med),6)})
   rois[name]={'rect':list(roi),'before':vals[0],'after':vals[1],'limitation':'Fixed same-coordinate material region; room-specific objects can occlude it, so values are descriptive, never an automatic pass.'}
 r={'key':j['key'],'target':j['target'],'source':j['source'],'originalInput':e['source'],'beforeSHA256':e['beforeSHA256'],'afterSHA256':sha(staged),'sourceSHA256':sha(j['source']),'canvas':list(im.size),'originalGeneratedCanvas':originalGeneratedSize,'mechanicalFraming':fit,'metaSHA256':e['metaSHA256'],'metaUnchanged':True,'sourceAlpha180Bounds':bbox0,'afterAlpha180Bounds':bbox1,'alpha180IoU':alpha_iou,'originalBlackInkWithin3PixelsOfNewBlackFraction':retained,'geometryDiagnosticLimitation':'No global alignment/warp. Masks are affected by changed exposure; authored boundaries and landmarks still require direct visual/runtime comparison.','samples':rois,'runtimeStatus':'Pending root actual Unity GameView; source comparison is not final runtime acceptance.'}
 results.append(r)
 # Viewable source QA: before and after at comparable 720px width on a solid neutral backdrop.
 board=Image.new('RGB',(1460,460),(20,20,20));d=ImageDraw.Draw(board)
 for k,(pic,label) in enumerate([(old,'ORIGINAL INPUT'),(im,'COLOR ONLY')]):
  back=Image.new('RGBA',pic.size,(35,35,35,255));back.alpha_composite(pic);tile=back.convert('RGB');tile.thumbnail((720,405))
  board.paste(tile,(k*730+5,40));d.text((k*730+8,10),label+' / '+j['key'],font=font,fill=(220,220,220))
 (HERE/'Review').mkdir(exist_ok=True);board.save(HERE/'Review'/(j['key']+'-BeforeAfter.jpg'),quality=94)
(HERE/'Prepared.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
if '--install' in sys.argv:
 for r in results:
  dst=ROOT/r['target'];assert sha(dst)==r['beforeSHA256'],('Preserve concurrent designer edit',r['target'])
  assert sha(str(dst)+'.meta')==r['metaSHA256'];shutil.copy2(HERE/'Ready'/r['target'],dst)
  assert sha(dst)==r['afterSHA256'];assert sha(str(dst)+'.meta')==r['metaSHA256'];r['installed']=True
 (HERE/'Installed.json').write_text(json.dumps({'method':'Built-in imagegen; copied PNGs only after direct source QA. No color filter or alpha repaint.','entries':results},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'staged':len(results),'installed':'--install' in sys.argv,'canvasUnchanged':len(results),'metaUnchanged':len(results),'alphaBounds':[(r['key'],r['sourceAlpha180Bounds'],r['afterAlpha180Bounds']) for r in results[:4]]}))
