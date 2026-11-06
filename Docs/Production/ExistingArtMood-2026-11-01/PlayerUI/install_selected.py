"""Mechanical frame normalization/copy only. No painting, alpha or palette edits."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,shutil,argparse
import numpy as np
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
args=argparse.ArgumentParser();args.add_argument('manifest');args.add_argument('--install',action='store_true');args.add_argument('--preview',action='store_true');opts=args.parse_args()
assert not(opts.preview and opts.install),'Preview never installs a failed candidate.'
entries=json.loads(Path(opts.manifest).read_text(encoding='utf-8'))
result=[];comparisons=[]
for e in entries:
 target=ROOT/e['target'];source=Path(e['source']);before=HERE/'Before'/e['target']
 before.parent.mkdir(parents=True,exist_ok=True)
 if not before.exists():shutil.copy2(target,before);shutil.copy2(Path(str(target)+'.meta'),Path(str(before)+'.meta'))
 original=Image.open(before).convert('RGBA');painting=Image.open(source).convert('RGBA')
 def bounds(im):return im.getchannel('A').point(lambda a:255 if a>=32 else 0).getbbox()
 oldbox=bounds(original);sourcebox=bounds(painting)
 # Some outputs trim transparent padding despite the prompt. Restore the old
 # subject height/centre/bottom with one uniform fit; never warp the painting.
 if e.get('framing')=='alpha':
  scale=min((oldbox[2]-oldbox[0])/(sourcebox[2]-sourcebox[0]),(oldbox[3]-oldbox[1])/(sourcebox[3]-sourcebox[1]))
 else:scale=min(original.width/painting.width,original.height/painting.height)
 size=(round(painting.width*scale),round(painting.height*scale))
 if size!=painting.size:painting=painting.resize(size,Image.Resampling.LANCZOS)
 offset=((original.width-painting.width)//2,(original.height-painting.height)//2)
 if e.get('framing')=='alpha':offset=(round((oldbox[0]+oldbox[2])/2-(sourcebox[0]+sourcebox[2])/2*scale),round(oldbox[3]-sourcebox[3]*scale))
 normalized=Image.new('RGBA',original.size,(0,0,0,0));normalized.paste(painting,offset)
 candidate=HERE/'Ready'/Path(e['target']).name;candidate.parent.mkdir(exist_ok=True)
 normalized.save(candidate)
 oldbox=bounds(original);newbox=bounds(normalized)
 mask_old=np.array(original.getchannel('A'))>=32;mask_new=np.array(normalized.getchannel('A'))>=32
 iou=float((mask_old&mask_new).sum()/(mask_old|mask_new).sum())
 edge_error=max(abs(a-b)/(original.width if i%2==0 else original.height) for i,(a,b) in enumerate(zip(oldbox,newbox)))
 if not opts.preview and not e.get('expectedBackdropChange'):assert edge_error<.018,(target,oldbox,newbox,edge_error)
 assert Path(str(target)+'.meta').read_bytes()==Path(str(before)+'.meta').read_bytes(),target
 if opts.install:shutil.copyfile(candidate,target)
 result.append({**e,'sourceSha256':sha(source),'beforeSha256':sha(before),'normalizedSha256':sha(candidate),
  'metaSha256':sha(Path(str(target)+'.meta')),'originalCanvas':list(original.size),'uniformScale':scale,'offset':offset,
  'alpha32Before':oldbox,'alpha32After':newbox,'silhouetteIoU':iou,'largestNormalizedBoundaryDifference':edge_error,'installed':opts.install})
 comparisons.append((e['key'],original,normalized))
board=Image.new('RGB',(1280,len(comparisons)*380),(23,24,25));d=ImageDraw.Draw(board);font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
for i,(name,old,new) in enumerate(comparisons):
 d.text((10,i*380+8),name+' / Before',font=font,fill=(210,210,204));d.text((650,i*380+8),name+' / Revised',font=font,fill=(210,210,204))
 for col,im in enumerate((old,new)):
  copy=im.copy();copy.thumbnail((630,345));board.paste(copy,(col*640+(640-copy.width)//2,i*380+35+(345-copy.height)//2),copy)
stem=Path(opts.manifest).stem
board.save(HERE/(stem+'-Review.jpg'),quality=94)
(HERE/(stem+'-Installed.json')).write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'count':len(result),'installed':opts.install,'worstBoundaryDrift':max(e['largestNormalizedBoundaryDifference'] for e in result)}))
