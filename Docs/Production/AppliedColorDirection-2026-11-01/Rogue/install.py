from pathlib import Path
from PIL import Image,ImageDraw
import json,hashlib,shutil,sys
R=Path('E:/Github/Proj_Behemoth');O=R/'Docs/Production/AppliedColorDirection-2026-11-01/Rogue';ready=O/'Ready';ready.mkdir(exist_ok=True)
H=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
scope=json.loads((O/'Scope.json').read_text('utf-8-sig'));manifest=[];board=Image.new('RGB',(1800,1200),(18,19,20));d=ImageDraw.Draw(board)
for i,key in enumerate(['Idle','Ready','Attack','Guard']):
 j=json.loads((O/('Selected-'+key+'.json')).read_text('utf-8-sig'));e=next(x for x in scope if x['target']==j['target']);target=R/e['target']
 if H(target)!=e['beforeSha256'] or H(str(target)+'.meta')!=e['metaSha256']:raise RuntimeError('Preserve unexpected edit '+str(target))
 im=Image.open(j['source']).convert('RGBA');a=e['bounds'];b=im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox();s=(a[3]-a[1])/(b[3]-b[1]);crop=im.crop(b);crop=crop.resize((round(crop.width*s),round(crop.height*s)),Image.Resampling.LANCZOS);out=Image.new('RGBA',tuple(e['canvas']));xy=(round((a[0]+a[2]-crop.width)/2),a[3]-crop.height);out.alpha_composite(crop,xy);p=ready/target.name;out.save(p)
 manifest.append({**j,'ready':str(p),'uniformScale':s,'offset':xy,'beforeSha256':e['beforeSha256'],'afterSha256':H(p),'metaSha256':e['metaSha256'],'canvas':e['canvas']})
 for col,source in enumerate([e['before'],str(p)]):
  im=Image.open(source).convert('RGBA');im=im.crop(im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox());im.thumbnail((570,270),Image.Resampling.LANCZOS);board.paste(im,(col*600+(600-im.width)//2,i*300+26),im)
 d.text((8,i*300+6),key+' ORIGINAL',fill=(220,220,220));d.text((608,i*300+6),key+' CORRECTED',fill=(220,220,220))
 bg=Image.open(R/'Docs/Production/AppliedColorDirection-2026-11-01/Root/B1-Composed-Occluded.png').convert('RGBA');im=out.crop(out.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox());im.thumbnail((700,600),Image.Resampling.LANCZOS);bg.alpha_composite(im,((bg.width-im.width)//2+50,450));bg.thumbnail((600,270),Image.Resampling.LANCZOS);board.paste(bg,(1200,i*300+26));d.text((1208,i*300+6),'SOURCE composition on new B1',fill=(220,220,220))
keep=[e for e in scope if '/States/' not in e['target']]
for e in keep:
 if H(R/e['target'])!=e['beforeSha256'] or H(str(R/e['target'])+'.meta')!=e['metaSha256']:raise RuntimeError('Protected original front changed')
(O/'ProtectedFrontRoles.json').write_text(json.dumps(keep,indent=2),encoding='utf-8');board.save(O/'Review.jpg',quality=95);(O/'ReadyManifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print('4 rear corrections prepared;4 protected approved original front roles byte-identical.')
if '--install' in sys.argv:
 for e in manifest:shutil.copy2(e['ready'],R/e['target'])
 for e in manifest:
  if H(R/e['target'])!=e['afterSha256'] or H(str(R/e['target'])+'.meta')!=e['metaSha256']:raise RuntimeError('Install mismatch')
 (O/'Installed.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print('Installed4 actual rear PNGs; no face or front artwork changed.')
