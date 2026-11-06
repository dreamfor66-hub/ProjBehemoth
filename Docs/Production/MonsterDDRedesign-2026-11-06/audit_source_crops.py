"""Audit alpha components and source crops. Does not edit any artwork."""
from pathlib import Path
from PIL import Image
import numpy as np,json,hashlib,sys
folder=Path(__file__).resolve().parent
manifest=json.loads((folder/'Install.json').read_text(encoding='utf-8'))
def components(a):
 parent=[]; boxes=[]; counts=[]
 def find(i):
  while parent[i]!=i:parent[i]=parent[parent[i]];i=parent[i]
  return i
 prev=[]
 for y,row in enumerate(a):
  z=np.diff(np.r_[False,row,False].astype(np.int8));starts=np.where(z==1)[0];ends=np.where(z==-1)[0];cur=[];p=0
  for left,right in zip(starts,ends):
   while p<len(prev) and prev[p][1]<=left:p+=1
   hit=[];k=p
   while k<len(prev) and prev[k][0]<right:
    hit.append(find(prev[k][2]));k+=1
   if hit:
    n=hit[0]
    for q in hit[1:]:
     q=find(q);n=find(n)
     if q!=n:
      parent[q]=n;counts[n]+=counts[q]
      b=boxes[n];c=boxes[q];boxes[n]=[min(b[0],c[0]),min(b[1],c[1]),max(b[2],c[2]),max(b[3],c[3])]
    n=find(n);b=boxes[n];boxes[n]=[min(b[0],int(left)),min(b[1],y),max(b[2],int(right)),y+1];counts[n]+=int(right-left)
   else:n=len(parent);parent.append(n);boxes.append([int(left),y,int(right),y+1]);counts.append(int(right-left))
   cur.append((left,right,n))
  prev=cur
 return [(counts[i],boxes[i]) for i in range(len(parent)) if find(i)==i and counts[i]>=50]
reports=[]
for item in manifest['items']:
 im=Image.open(item['sheet']).convert('RGBA');a=np.asarray(im.getchannel('A'))>12;h,w=a.shape
 cs=components(a);groups=[[] for _ in range(5)]
 for count,b in cs:
  x=(b[0]+b[2])/2;y=(b[1]+b[3])/2
  index=min(range(5),key=lambda i:((x-(i%3+.5)*w/3)/(w/3))**2+((y-(i//3+.5)*h/2)/(h/2))**2)
  groups[index].append((count,b))
 entry={'species':item['species'],'states':[]}
 for i,state in enumerate(['Idle','Ready','Attack','Stunned','Dead']):
  crop=next(c for c in item['crops'] if c['state']==state)
  if crop.get('source'):continue
  if not groups[i]:entry['states'].append({'state':state,'empty':True});continue
  boxes=[b for c,b in groups[i]]
  b=[min(x[0] for x in boxes),min(x[1] for x in boxes),max(x[2] for x in boxes),max(x[3] for x in boxes)]
  cut=b[0]<crop['x'] or b[1]<crop['y'] or b[2]>crop['x']+crop['width'] or b[3]>crop['y']+crop['height']
  suggested={'state':state,'x':max(0,b[0]-2),'y':max(0,b[1]-2),'width':0,'height':b[3]-b[1]+4}
  suggested['width']=min(w,b[2]+2)-suggested['x']
  suggested['height']=min(h,suggested['y']+suggested['height'])-suggested['y']
  foreign=[q for k,g in enumerate(groups) if k!=i for c,q in g if not(q[2]<=suggested['x'] or q[0]>=suggested['x']+suggested['width'] or q[3]<=suggested['y'] or q[1]>=suggested['y']+suggested['height'])]
  entry['states'].append({'state':state,'ink':b,'parts':len(boxes),'cut':cut,'canvasClip':b[0]==0 or b[1]==0 or b[2]==w or b[3]==h,'suggested':suggested,'foreignOverlap':bool(foreign)})
  if ('--fix-safe-crops' in sys.argv or '--tight-all' in sys.argv) and (cut or '--tight-all' in sys.argv) and not foreign and all(groups) and b[0]>0 and b[1]>0 and b[2]<w and b[3]<h:
   crop.update(suggested);item['sourceHash']+= '-crop-'+hashlib.sha256(json.dumps(item['crops'],sort_keys=True).encode()).hexdigest()[:8]
 reports.append(entry)
(folder/'CropAudit.json').write_text(json.dumps(reports,ensure_ascii=False,indent=2),encoding='utf-8')
if '--fix-safe-crops' in sys.argv or '--tight-all' in sys.argv:(folder/'Install.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
for r in reports:
 for s in r['states']:
  if s.get('cut') or s.get('canvasClip') or s.get('foreignOverlap'):print(r['species'],s)

