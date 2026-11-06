"""Uniform framing, author-approved HUD crop and QA only; no color/alpha repaint."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,shutil,sys,hashlib
import numpy as np
H=Path(__file__).resolve().parent;R=H.parents[3]
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
inv={e['role']:e for e in json.loads((H/'Inventory.json').read_text('utf-8'))}
selected=json.loads((H/'Selected.json').read_text('utf-8'))
font=ImageFont.truetype('C:/Windows/Fonts/consola.ttf',15)
bg=Image.open(H/'References/NewB1-Composed.png').convert('RGBA')
results=[]
def bounds(im):return im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox()
def neutral(im):
 back=Image.new('RGBA',im.size,(48,49,50,255));back.alpha_composite(im);return back.convert('RGB')
for j in selected:
 e=inv[j['role']];old=Image.open(e['original']).convert('RGBA');src=Image.open(j['source']).convert('RGBA');a=e['alpha180Bounds'];size=tuple(e['canvas']);out=Image.new('RGBA',size)
 if j['role'] in ['Ready','Attack','Guard','ReadyLeftToRight','AttackLeftToRight']:
  b=bounds(src);scale=min((a[2]-a[0])/(b[2]-b[0]),(a[3]-a[1])/(b[3]-b[1]));crop=src.crop(b);crop=crop.resize((round(crop.width*scale),round(crop.height*scale)),Image.Resampling.LANCZOS)
  xy=(round((a[0]+a[2]-crop.width)/2),a[3]-crop.height);out.alpha_composite(crop,xy);method='Uniform alpha-bounds framing into original crop; horizontal center and lower boundary aligned. No non-uniform scaling or color/alpha brush edits.'
 else:
  scale=min(size[0]/src.width,size[1]/src.height);fit=src.resize((round(src.width*scale),round(src.height*scale)),Image.Resampling.LANCZOS);xy=((size[0]-fit.width)//2,(size[1]-fit.height)//2);out.alpha_composite(fit,xy);method='Whole original canvas uniformly fitted/padded; original composition retained.'
 ready=H/'Ready'/e['target'];ready.parent.mkdir(parents=True,exist_ok=True);out.save(ready)
 b2=bounds(out);drift=max(abs(x-y)/d for x,y,d in zip(a,b2,[size[0],size[1],size[0],size[1]]));aa=np.array(old.getchannel('A'))>=180;bb=np.array(out.getchannel('A'))>=180;iou=float((aa&bb).sum()/max(1,(aa|bb).sum()))
 if j['role'] in ['Ready','Attack','Guard','ReadyLeftToRight','AttackLeftToRight']:assert drift<=.018,(j['role'],'framing drift',drift)
 assert sha(str(R/e['target'])+'.meta')==e['metaSHA256']
 r={'role':j['role'],'key':j['key'],'target':e['target'],'source':j['source'],'originalInput':e['input'],'beforeSHA256':e['beforeSHA256'],'afterSHA256':sha(ready),'sourceSHA256':sha(j['source']),'canvas':list(size),'metaSHA256':e['metaSHA256'],'metaUnchanged':True,'mechanicalFraming':method,'uniformScale':scale,'beforeAlpha180Bounds':a,'afterAlpha180Bounds':b2,'maxNormalizedBoundsDrift':drift,'alpha180IoU':iou,'geometryLimitation':'BBox and alpha IoU are diagnostics, not anatomy/grip/weapon validation. Direct before-after and source-composed review required.','runtimeStatus':'Pending root actual Unity GameView; source composition is not runtime acceptance.'};results.append(r)
 # Neutral and new-background comparisons use the SAME fixed crop/placement for each original vs corrected pose.
 board=Image.new('RGB',(1600,920),(17,18,19));d=ImageDraw.Draw(board)
 for k,(im,label) in enumerate([(old,'ORIGINAL'),(out,'COLOR ONLY')]):
  pic=neutral(im.crop(a) if j['role'] in ['Ready','Attack','Guard','ReadyLeftToRight','AttackLeftToRight'] else im);pic.thumbnail((780,420));board.paste(pic,(k*800+5,35));d.text((k*800+8,8),label+' / '+j['role'],font=font,fill=(230,230,230))
  if j['role'] in ['Ready','Attack','Guard','ReadyLeftToRight','AttackLeftToRight']:
   scene=bg.copy();crop=im.crop(a);crop.thumbnail((900,580),Image.Resampling.LANCZOS);scene.alpha_composite(crop,((scene.width-crop.width)//2+90,440));scene=scene.convert('RGB');scene.thumbnail((780,439));board.paste(scene,(k*800+5,465));d.text((k*800+8,445),'SOURCE COMPOSITION (not GameView)',font=font,fill=(230,230,230))
  else:
   pic=im.copy();back=Image.new('RGBA',pic.size,(8,9,10,255));back.alpha_composite(pic);pic=back.convert('RGB');pic.thumbnail((780,420));board.paste(pic,(k*800+5,470))
 (H/'Review').mkdir(exist_ok=True);board.save(H/'Review'/('Warrior-'+j['role']+'-Compare.jpg'),quality=95)
# Authoritative same-source HUD crop, never independently regenerated.
e=inv['HUD'];portrait=next(r for r in results if r['role']=='Portrait');source=H/'Ready'/portrait['target'];im=Image.open(source).convert('RGBA').crop((155,0,575,420));size=tuple(e['canvas']);scale=min(size[0]/im.width,size[1]/im.height);im=im.resize((round(im.width*scale),round(im.height*scale)),Image.Resampling.LANCZOS);out=Image.new('RGBA',size);out.alpha_composite(im,((size[0]-im.width)//2,(size[1]-im.height)//2));ready=H/'Ready'/e['target'];ready.parent.mkdir(parents=True,exist_ok=True);out.save(ready)
results.append({'role':'HUD','target':e['target'],'source':portrait['target'],'sourceSHA256':portrait['afterSHA256'],'authoritativeCropLTRB':[155,0,575,420],'canvas':list(size),'beforeSHA256':e['beforeSHA256'],'afterSHA256':sha(ready),'metaSHA256':e['metaSHA256'],'metaUnchanged':sha(str(R/e['target'])+'.meta')==e['metaSHA256'],'method':'Mechanical crop from the corrected WorldPortrait, uniform framing into unchanged420x420 HUD canvas. No new drawing.','runtimeStatus':'Pending root actual Unity GameView.'})
old=Image.open(e['original']).convert('RGBA');board=Image.new('RGB',(860,450),(25,25,25));board.paste(neutral(old),(0,25));board.paste(neutral(out),(440,25));ImageDraw.Draw(board).text((5,5),'ORIGINAL HUD / EXACT WORLD-PORTRAIT CROP',font=font,fill='white');board.save(H/'Review/Warrior-HUD-Compare.jpg',quality=95)
(H/'Prepared.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
if '--install' in sys.argv:
 for e in results:
  dst=R/e['target'];assert sha(dst)==e['beforeSHA256'],('Preserve concurrent edits',e['target']);assert sha(str(dst)+'.meta')==e['metaSHA256'];shutil.copy2(H/'Ready'/e['target'],dst);assert sha(dst)==e['afterSHA256'];assert sha(str(dst)+'.meta')==e['metaSHA256'];e['installed']=True
 (H/'Installed.json').write_text(json.dumps({'method':'Built-in imagegen per original independent painting; uniform mechanical framing only; HUD derived from specified original crop.','entries':results},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'staged':len(results),'installed':'--install' in sys.argv,'framing':[(e['role'],e.get('maxNormalizedBoundsDrift')) for e in results]}))
