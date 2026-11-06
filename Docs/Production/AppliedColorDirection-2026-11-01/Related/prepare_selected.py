"""Mechanical crop/uniform-fit/pad and QA only; no production painting, recolor or alpha erasure."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,sys,os
import numpy as np
O=Path(__file__).resolve().parent;R=O.parents[3]
S=json.loads((O/'Scope.json').read_text(encoding='utf-8'))
F=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',17)
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def bbox(im,t):return im.getchannel('A').point(lambda v:255 if v>=t else 0).getbbox()
def largest_component_box(im,t):
 # QA/framing measurement only: exclude detached neighboring animation fragments.
 # This does not alter generated pixels or erase alpha.
 a=np.array(im.getchannel('A'))>=t;parents=[];runs=[];previous=[]
 def root(i):
  while parents[i]!=i:parents[i]=parents[parents[i]];i=parents[i]
  return i
 for y,row in enumerate(a):
  change=np.diff(np.r_[False,row,False].astype('int8'));starts=np.flatnonzero(change==1);ends=np.flatnonzero(change==-1);current=[];q=0
  for x1,x2 in zip(starts,ends):
   i=len(parents);parents.append(i);runs.append((int(x1),y,int(x2),y+1));current.append((int(x1),int(x2),i))
   while q<len(previous) and previous[q][1]<=x1:q+=1
   k=q
   while k<len(previous) and previous[k][0]<x2:
    r1=root(i);r2=root(previous[k][2]);parents[r2]=r1;k+=1
  previous=current
 stats={}
 for i,(x1,y1,x2,y2) in enumerate(runs):
  r=root(i)
  if r not in stats:stats[r]=[0,x1,y1,x2,y2]
  s=stats[r];s[0]+=x2-x1;s[1]=min(s[1],x1);s[2]=min(s[2],y1);s[3]=max(s[3],x2);s[4]=max(s[4],y2)
 return tuple(max(stats.values(),key=lambda s:s[0])[1:])
def rect(im,box,w,h):
 q=im.crop(box);q.thumbnail((w,h),Image.Resampling.LANCZOS);return q
def fit(row,old,gen):
 # Original goddess has a warm, partially opaque aura. Alpha254 isolates original PHYSICAL statue.
 # Only used to measure physical framing; output keeps generated full RGBA untouched.
 t=254 if row['key'].startswith('Goddess') else 180
 ob=bbox(old,t);gb=bbox(gen,t)
 if row.get('index') in [6,7,8,9]:
  ob=largest_component_box(old,t);gb=largest_component_box(gen,t)
 sc=min((ob[2]-ob[0])/(gb[2]-gb[0]),(ob[3]-ob[1])/(gb[3]-gb[1]))
 w,h=round(gen.width*sc),round(gen.height*sc)
 x=round((ob[0]+ob[2])/2-(gb[0]+gb[2])/2*sc);y=round(ob[3]-gb[3]*sc)
 out=Image.new('RGBA',old.size);out.alpha_composite(gen.resize((w,h),Image.Resampling.LANCZOS),(x,y))
 return out,{'thresholdForPhysicalFraming':t,'originalPhysicalBox':ob,'generatedPhysicalBox':gb,'uniformScale':sc,'offset':[x,y],'outputPhysicalBox':bbox(out,t),'outputAlpha180Box':bbox(out,180)}
def tint(im,cast):
 ar=np.array(im);rgb=ar[...,:3].astype(float)/255
 # Linear-light product is QA simulation, not a production pixel operation.
 rgb=np.where(rgb<=.04045,rgb/12.92,((rgb+.055)/1.055)**2.4)*np.array(cast)
 rgb=np.where(rgb<=.0031308,rgb*12.92,1.055*rgb**(1/2.4)-.055)
 ar[...,:3]=np.round(rgb*255).clip(0,255).astype('uint8')
 return Image.fromarray(ar)
casts={1:(.667,.657,.640),2:(.692,.704,.713),3:(.630,.615,.603)}
(O/'Prepared').mkdir(exist_ok=True);(O/'Review').mkdir(exist_ok=True)
records=[]
for row in S:
 p=O/'Generated'/f"{row['key']}.png"
 if not p.exists():continue
 old=Image.open(row['original']).convert('RGBA');gen=Image.open(p).convert('RGBA')
 final,m=fit(row,old,gen);fp=O/'Prepared'/p.name;final.save(fp)
 board=Image.new('RGB',(1200,600),(27,28,30));d=ImageDraw.Draw(board)
 for i,(im,label) in enumerate([(old,'ORIGINAL'),(final,'CORRECTED')]):
  q=rect(im,bbox(im,180),570,540);board.paste(q,(i*600+(600-q.width)//2,45+(540-q.height)//2),q)
  d.text((i*600+10,10),row['key']+' '+label,font=F,fill='white')
 board.save(O/'Review'/f"Source-{row['key']}.jpg",quality=95)
 board=Image.new('RGB',(1600,900),(15,16,17));d=ImageDraw.Draw(board)
 for act in range(1,4):
  bg=Image.open(O.parent/f'Runtime/Backgrounds/Screens/Final-Applied-B{act}-Base-Doors.jpg').convert('RGBA')
  for side,(im,label) in enumerate([(old,'ORIGINAL'),(final,'CORRECTED')]):
   scene=bg.copy();box=bbox(old,254 if row['key'].startswith('Goddess') else 180)
   # Same original authored physical size, bottom and center in both comparisons.
   h=bg.height*(.54 if row['key'].startswith('Goddess') else .27)
   sc=h/(box[3]-box[1]);q=tint(im,casts[act]);q=q.resize((round(q.width*sc),round(q.height*sc)),Image.Resampling.LANCZOS)
   ax,ay=bg.width*.28,bg.height*.79
   scene.alpha_composite(q,(round(ax-(box[0]+box[2])/2*sc),round(ay-box[3]*sc)))
   scene=scene.convert('RGB');scene.thumbnail((800,266),Image.Resampling.LANCZOS)
   x=side*800;y=(act-1)*300+32;board.paste(scene,(x+(800-scene.width)//2,y))
   d.text((x+10,(act-1)*300+5),f"B{act} {label} - approximate composition / final v8 cast",font=F,fill='white')
 board.save(O/'Review'/f"Context-{row['key']}.jpg",quality=95)
 records.append({**row,'prepared':str(fp),'generated':str(p),'preparedSha256':sha(fp),'framing':m})
(O/'Prepared.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
if '--install' in sys.argv:
 selected=set(sys.argv[sys.argv.index('--install')+1:])
 installed=json.loads((O/'Installed.json').read_text(encoding='utf-8')) if (O/'Installed.json').exists() else []
 by={r['key']:r for r in installed}
 for rec in records:
  if selected and rec['key'] not in selected:continue
  dest=R/rec['target']
  assert sha(str(dest)+'.meta')==rec['metaSha256'],rec['key']+' meta changed externally'
  assert sha(dest) in [rec['beforeSha256'],rec['preparedSha256']],rec['key']+' production unexpectedly changed'
  assert Image.open(rec['prepared']).size==tuple(rec['canvas'])
  if sha(dest)!=rec['preparedSha256']:
   # Same-directory atomic replacement avoids Unity memory-mapped texture locks.
   stage=dest.with_name('.'+dest.name+'.install')
   stage.write_bytes(Path(rec['prepared']).read_bytes())
   assert sha(stage)==rec['preparedSha256']
   os.replace(stage,dest)
  assert sha(dest)==rec['preparedSha256']
  by[rec['key']]={**rec,'installedSha256':sha(dest),'metaPreserved':True,'canvasPreserved':True}
  # Durable after every independently installed image, including interruption recovery.
  (O/'Installed.json').write_text(json.dumps(list(by.values()),ensure_ascii=False,indent=2),encoding='utf-8')
 print('Installed',len(by))
print('Prepared',len(records),', production painting modified by builtin only')



