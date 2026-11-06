from pathlib import Path
from PIL import Image,ImageFilter,ImageDraw
from collections import deque
import json,numpy as np,shutil
R=Path('E:/Github/Proj_Behemoth');O=R/'Docs/Production/AppliedColorDirection-2026-11-01/Root'
def aperture(im):
 a=np.asarray(im.convert('RGBA'));m=(a[:,:,3]>240)&(a[:,:,:3].max(2)<38)
 radius=max(1,round(im.height/941*4));m=np.asarray(Image.fromarray((m*255).astype('uint8')).filter(ImageFilter.MinFilter(2*radius+1)))>0
 seen=np.zeros_like(m);best=[];h,w=m.shape
 for y,x in zip(*np.where(m)):
  if seen[y,x]:continue
  q=deque([(int(x),int(y))]);seen[y,x]=True;c=[]
  while q:
   xx,yy=q.popleft();c.append((xx,yy))
   for nx,ny in ((xx-1,yy),(xx+1,yy),(xx,yy-1),(xx,yy+1)):
    if 0<=nx<w and 0<=ny<h and m[ny,nx] and not seen[ny,nx]:seen[ny,nx]=True;q.append((nx,ny))
  if len(c)>len(best):best=c
 pts=np.array(best);return [int(pts[:,0].min()),int(pts[:,1].min()),int(pts[:,0].max()+1),int(pts[:,1].max()+1)]
records=[];bg=Image.open(R/'Assets/Art/World/Angular/Restoration01/B1-Walls.png').convert('RGBA');board=bg.copy()
for job in json.loads((O/'CroppedDoorSelected.json').read_text()):
 d=job['direction'];target='Assets/Art/World/Angular/Restoration01/B1-'+d+'.png';old=Image.open(O/'Before'/target).convert('RGBA');new=Image.open(job['source']).convert('RGBA')
 # Authoring correction: original overlays contain unrelated pillars/backing.
 # These envelopes are the visible original actual arch/jamb/threshold, rather
 # than an alpha bound polluted by those old wall fragments. Uniform fit only.
 a={'Forward':[698,216,980,584],'Left':[289,190,419,655],'Right':[1284,235,1386,636]}[d]
 b=list(new.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox())
 scale=(a[3]-a[1])/(b[3]-b[1]);tx=(a[0]+a[2])/2-scale*(b[0]+b[2])/2;ty=a[3]-scale*b[3]
 fitted=new.resize((round(new.width*scale),round(new.height*scale)),Image.Resampling.LANCZOS)
 canvas=Image.new('RGBA',old.size);canvas.alpha_composite(fitted,(round(tx),round(ty)))
 out=O/'Ready'/Path(target).name;out.parent.mkdir(exist_ok=True);canvas.save(out);board.alpha_composite(canvas)
 records.append({**job,'target':target,'originalAperture':a,'generatedAperture':b,'uniformScale':scale,'translation':[tx,ty],'ready':str(out)})
(O/'FittedDoorManifest.json').write_text(json.dumps(records,indent=2),encoding='utf-8');board.save(O/'B1-Composed-Doors.png')
print(json.dumps(records,indent=2))
