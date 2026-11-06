from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import json,hashlib,os,sys,numpy as np
R=Path('E:/Github/Proj_Behemoth'); O=R/'Docs/Production/AppliedColorDirection-2026-11-01/NpcTone'
H=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
scope=json.loads((O/'Scope.json').read_text('utf-8-sig')); manifest=[]
ready=O/'ReadyFront'; ready.mkdir(exist_ok=True)
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',18)
bounds=lambda im:im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
for e in scope:
 if e['pose']!='Front':continue
 selected=O/('Selected-'+e['key']+'-v2.json')
 if not selected.exists():selected=O/('Selected-'+e['key']+'.json')
 j=json.loads(selected.read_text('utf-8-sig')); old=Image.open(e['before']).convert('RGBA'); src=Image.open(j['source']).convert('RGBA')
 a=bounds(old);b=bounds(src);f=src.crop(b);s=(a[3]-a[1])/f.height
 f=f.resize((round(f.width*s),a[3]-a[1]),Image.Resampling.LANCZOS);xy=(round((a[0]+a[2]-f.width)/2),a[1])
 out=Image.new('RGBA',old.size);out.alpha_composite(f,xy);p=ready/Path(e['target']).name;out.save(p)
 aa=np.array(old.getchannel('A'))>=180;ab=np.array(out.getchannel('A'))>=180
 manifest.append({**e,'source':j['source'],'selection':str(selected),'ready':str(p),'beforeBounds':a,'afterBounds':bounds(out),'uniformScale':s,'offset':xy,'alphaOverlap':float(np.logical_and(aa,ab).sum()/np.logical_or(aa,ab).sum()),'afterSha256':H(p)})
for page,start in enumerate(range(0,len(manifest),4),1):
 rows=manifest[start:start+4];board=Image.new('RGB',(1800,len(rows)*370),(18,19,20));d=ImageDraw.Draw(board)
 for ri,j in enumerate(rows):
  d.text((10,ri*370+4),j['subject']+' ORIGINAL / CORRECTED / SOURCE-B1',font=font,fill='white')
  for col,path in enumerate([j['before'],j['ready']]):
   im=Image.open(path).convert('RGBA');im=im.crop(bounds(im));im.thumbnail((560,335),Image.Resampling.LANCZOS);board.paste(im,(col*600+(600-im.width)//2,ri*370+30),im)
  bg=Image.open(R/'Assets/Art/World/Angular/Restoration01/B1-Walls.png').convert('RGBA')
  im=Image.open(j['ready']).convert('RGBA');im=im.crop(bounds(im));im.thumbnail((430,520),Image.Resampling.LANCZOS);bg.alpha_composite(im,(870,870-im.height));bg.thumbnail((600,335),Image.Resampling.LANCZOS);board.paste(bg,(1200,ri*370+30))
 board.save(O/('Front-Review-'+str(page)+'.jpg'),quality=96)
(O/'ReadyFront.json').write_text(json.dumps(manifest,indent=2,ensure_ascii=False),encoding='utf-8')
print(json.dumps({'ready':len(manifest),'minimumAlphaOverlap':min(j['alphaOverlap'] for j in manifest)}))
if '--install' in sys.argv:
 previous=json.loads((O/'InstalledFront.json').read_text('utf-8-sig')) if (O/'InstalledFront.json').exists() else []
 for j in manifest:
  t=R/j['target']
  accepted={j['beforeSha256'],j['afterSha256']}|{v['afterSha256'] for v in previous if v['target']==j['target']}
  if H(t) not in accepted or H(str(t)+'.meta')!=j['metaSha256']:raise RuntimeError('Preserve unexpected edit '+str(t))
 for j in manifest:
  t=R/j['target']
  if H(t)!=j['afterSha256']:
   temp=t.with_name('.'+t.name+'.install');temp.write_bytes(Path(j['ready']).read_bytes());os.replace(temp,t)
 for j in manifest:
  assert H(R/j['target'])==j['afterSha256']
  assert H(str(R/j['target'])+'.meta')==j['metaSha256']
 (O/'InstalledFront.json').write_text(json.dumps(manifest,indent=2,ensure_ascii=False),encoding='utf-8')
 print('Installed 7 Front PNGs; canvas and meta unchanged.')
