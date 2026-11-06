"""Mechanical canvas normalization, QA composition and PNG-only installation.

No painting/color/alpha manipulation. Source originals and metadata stay frozen.
"""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,sys,shutil,os,time
import numpy as np
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[3]
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def save(p,v):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(v,ensure_ascii=False,indent=2),encoding='utf-8')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
jobs=read(HERE/'Jobs.json');before=read(HERE/'BeforeManifest.json');bykey={r['key']:r for r in before};jobkey={r['key']:r for r in jobs}
aliases={'해우상-Ready':'해우상-Idle','미궁스핑크스-Dead':'미궁스핑크스-Idle'}
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',17)
framings=read(HERE/'FramingOverrides.json') if (HERE/'FramingOverrides.json').exists() else {}
available=[]
for j in jobs:
 key=j['key'];canonical=aliases.get(key,key);record=HERE/'Retried'/f'{canonical}.json'
 if not record.exists():record=HERE/'Generated'/f'{canonical}.json'
 if not record.exists():continue
 r=read(record);src=Image.open(r['source']).convert('RGBA');old=Image.open(bykey[key]['sourceOriginal']).convert('RGBA')
 if canonical!=key:assert bykey[key]['originalRGBA']==bykey[canonical]['originalRGBA']
 ratio=min(old.width/src.width,old.height/src.height)
 scaled=src.resize((round(src.width*ratio),round(src.height*ratio)),Image.Resampling.LANCZOS)
 target=Image.new('RGBA',old.size);target.alpha_composite(scaled,((old.width-scaled.width)//2,(old.height-scaled.height)//2))
 framing=framings.get(key)
 if framing:
  amount=framing['scale'];normalized=target.resize((round(old.width*amount),round(old.height*amount)),Image.Resampling.LANCZOS)
  offset=(round((old.width-normalized.width)/2+framing['dx128']*old.width/128),round((old.height-normalized.height)/2+framing['dy128']*old.height/128))
  target=Image.new('RGBA',old.size);target.alpha_composite(normalized,offset)
 out=HERE/'Ready'/f'{key}.png';out.parent.mkdir(exist_ok=True);target.save(out)
 a=np.asarray(old.getchannel('A').resize((256,256),Image.Resampling.LANCZOS))>128
 b=np.asarray(target.getchannel('A').resize((256,256),Image.Resampling.LANCZOS))>128
 intersection=np.logical_and(a,b).sum();union=np.logical_or(a,b).sum();iou=float(intersection/union) if union else 1.
 available.append(dict(key=key,target=j['target'],source=r['source'],ready=str(out),canvas=old.size,uniformFraming=framing,alphaIoU256=iou,originalAlphaBBox=old.getchannel('A').point(lambda x:255 if x>128 else 0).getbbox(),candidateAlphaBBox=target.getchannel('A').point(lambda x:255 if x>128 else 0).getbbox(),duplicateOf=canonical if key!=canonical else None,readySha256=sha(out)))
save(HERE/'CandidateManifest.json',available)
monsters=list(dict.fromkeys(jobkey[r['key']]['monster'] for r in available))
for monster in monsters:
 rows=[r for r in available if jobkey[r['key']]['monster']==monster];board=Image.new('RGB',(1100,len(rows)*260),(18,18,18));d=ImageDraw.Draw(board)
 for row,r in enumerate(rows):
  j=jobkey[r['key']];bg=Image.open(j['referenced_image_paths'][1]).convert('RGB').resize((540,235),Image.Resampling.LANCZOS)
  old=Image.open(bykey[r['key']]['sourceOriginal']).convert('RGBA');new=Image.open(r['ready']).convert('RGBA')
  bounds=old.getchannel('A').point(lambda x:255 if x>32 else 0).getbbox() or (0,0,*old.size)
  factor=min(300/(bounds[2]-bounds[0]),205/(bounds[3]-bounds[1]))
  for col,im in enumerate([old,new]):
   panel=bg.copy().convert('RGBA');painting=im.crop(bounds);painting=painting.resize((round(painting.width*factor),round(painting.height*factor)),Image.Resampling.LANCZOS);panel.alpha_composite(painting,((540-painting.width)//2,230-painting.height));board.paste(panel.convert('RGB'),(col*550,row*260+25))
  d.text((8,row*260+2),r['key']+' ORIGINAL',font=font,fill=(230,230,230));d.text((558,row*260+2),'NEW / alpha IoU '+str(round(r['alphaIoU256'],4)),font=font,fill=(230,230,230))
 out=HERE/'Review'/f'{monster.replace(" ","")}.jpg';out.parent.mkdir(exist_ok=True);board.save(out,quality=92)
if len(sys.argv)>1 and sys.argv[1]=='install':
 selected=read(HERE/'Reviewed.json');candidate={r['key']:r for r in available};previous=read(HERE/'Installed.json') if (HERE/'Installed.json').exists() else []
 installed={r['key']:r for r in previous}
 for key,verdict in selected.items():
  if verdict.get('status')!='accepted':continue
  r=candidate[key];p=ROOT/r['target']
  assert p.is_file()
  # Never overwrite a new designer edit or another installation silently.
  assert sha(p) in {bykey[key]['beforeSha256'],r['readySha256'],installed.get(key,{}).get('installedSha256')},'Production changed after source freeze: '+key
  meta=p.with_suffix('.png.meta');original_meta=HERE/'Before'/meta.relative_to(ROOT)
  assert not meta.exists() or sha(meta)==sha(original_meta),'Texture metadata changed: '+key
  if sha(p)!=r['readySha256']:
   tmp=ROOT/'Temp'/('P1-PNG-'+hashlib.sha256(key.encode()).hexdigest()[:16]+'.tmp')
   shutil.copy2(r['ready'],tmp)
   for attempt in range(12):
    try:os.replace(tmp,p);break
    except OSError:
     if attempt==11:raise
     time.sleep(.5)
  installed[key]=dict(r,installedSha256=sha(p),review=verdict)
 protected=read(HERE/'ProtectedHashes.json');changed=[p for p,h in protected.items() if sha(ROOT/p)!=h]
 assert not changed,'Protected data changed: '+str(changed)
 save(HERE/'Installed.json',list(installed.values()))
 print('Installed PNG',len(installed),'protected unchanged',len(protected))
else:print('Prepared QA',len(available),'PNG',len(monsters),'species')
