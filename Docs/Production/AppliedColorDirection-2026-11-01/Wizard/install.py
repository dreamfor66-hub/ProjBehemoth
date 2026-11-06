from pathlib import Path
from PIL import Image,ImageDraw
import json,hashlib,shutil
R=Path('E:/Github/Proj_Behemoth');O=R/'Docs/Production/AppliedColorDirection-2026-11-01/Wizard'
H=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
scope=json.loads((O/'Scope.json').read_text('utf-8-sig'));selected=json.loads((O/'RecoveredSelected.json').read_text('utf-8-sig'))
for p in sorted(O.glob('Selected-*.json')):selected.append(json.loads(p.read_text('utf-8-sig')))
manifest=[];ready=O/'Ready';ready.mkdir(exist_ok=True)
for j in selected:
 e=next(x for x in scope if x['target']==j['target']);target=R/e['target']
 if H(target)!=e['beforeSha256'] or H(str(target)+'.meta')!=e['metaSha256']:raise RuntimeError('Preserve unexpected edit: '+str(target))
 old=Image.open(e['before']).convert('RGBA');im=Image.open(j['source']).convert('RGBA');a=e['bounds'];b=im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
 opaque=j['key'] in ['Card','Selection'];out=Image.new('RGBA',old.size,(8,9,11,255) if opaque else (0,0,0,0))
 if opaque:
  s=min(old.width/im.width,old.height/im.height);framed=im.resize((round(im.width*s),round(im.height*s)),Image.Resampling.LANCZOS);xy=((old.width-framed.width)//2,(old.height-framed.height)//2)
 else:
  crop=im.crop(b);s=(a[3]-a[1])/(b[3]-b[1]);framed=crop.resize((round(crop.width*s),round(crop.height*s)),Image.Resampling.LANCZOS);xy=(round((a[0]+a[2]-framed.width)/2),a[3]-framed.height)
 out.alpha_composite(framed,xy);p=ready/target.name;out.save(p)
 manifest.append({**j,'ready':str(p),'canvas':list(old.size),'uniformScale':s,'offset':list(xy),'beforeSha256':e['beforeSha256'],'afterSha256':H(p),'metaSha256':e['metaSha256']})
portrait=next(x for x in manifest if x['key']=='Portrait');e=next(x for x in scope if x['target'].endswith('T_UI_Portrait_Wizard.png'));old=Image.open(e['before']).convert('RGBA');crop=Image.open(portrait['ready']).crop((50,0,420,370));crop.thumbnail(old.size,Image.Resampling.LANCZOS);out=Image.new('RGBA',old.size);out.alpha_composite(crop,((old.width-crop.width)//2,(old.height-crop.height)//2));p=ready/Path(e['target']).name;out.save(p)
manifest.append({'key':'HUD','target':e['target'],'source':portrait['ready'],'crop':[50,0,370,370],'ready':str(p),'canvas':list(old.size),'beforeSha256':e['beforeSha256'],'afterSha256':H(p),'metaSha256':e['metaSha256']})
# These are authoring review boards, not claimed GameViews. No color pixels altered.
for start in [0,4]:
 rows=manifest[start:start+4];board=Image.new('RGB',(1800,len(rows)*300),(18,19,20));d=ImageDraw.Draw(board)
 for i,j in enumerate(rows):
  e=next(x for x in scope if x['target']==j['target'])
  for col,src in enumerate([e['before'],j['ready']]):
   im=Image.open(src).convert('RGBA');b=im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox();im=im.crop(b);im.thumbnail((570,270),Image.Resampling.LANCZOS);board.paste(im,(col*600+(600-im.width)//2,i*300+26),im)
  d.text((8,i*300+6),j['key']+' ORIGINAL',fill=(220,220,220));d.text((608,i*300+6),j['key']+' CORRECTED',fill=(220,220,220))
  if j['key'] in ['Idle','Ready','Attack','Guard']:
   bg=Image.open(R/'Assets/Art/World/Angular/Restoration01/B1-Walls.png').convert('RGBA');im=Image.open(j['ready']);im=im.crop(im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox());im.thumbnail((700,600),Image.Resampling.LANCZOS);bg.alpha_composite(im,((bg.width-im.width)//2+50,450));bg.thumbnail((600,270),Image.Resampling.LANCZOS);board.paste(bg,(1200,i*300+26));d.text((1208,i*300+6),'SOURCE composition on newB1',fill=(220,220,220))
 board.save(O/('Review-'+str(start//4+1)+'.jpg'),quality=95)
(O/'ReadyManifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print('8 Wizard paintings mechanically framed; review boards ready. Installation requires separate explicit --install.')
if '--install' in __import__('sys').argv:
 for j in manifest:
  target=R/j['target']
  if H(target)!=j['beforeSha256'] or H(str(target)+'.meta')!=j['metaSha256']:raise RuntimeError('Preserve unexpected edit: '+str(target))
 for j in manifest:shutil.copy2(j['ready'],R/j['target'])
 for j in manifest:
  if H(R/j['target'])!=j['afterSha256'] or H(str(R/j['target'])+'.meta')!=j['metaSha256']:raise RuntimeError('Install mismatch')
 (O/'Installed.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print('Installed8 Wizard ordinary PNGs. Original meta/GUID/canvas preserved.')
