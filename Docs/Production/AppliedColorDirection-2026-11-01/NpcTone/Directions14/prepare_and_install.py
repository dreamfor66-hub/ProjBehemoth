from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,os,sys,numpy as np
R=Path('E:/Github/Proj_Behemoth');O=R/'Docs/Production/AppliedColorDirection-2026-11-01/NpcTone/Directions14'
scope=json.loads((O/'Scope.json').read_text(encoding='utf-8-sig'));H=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
bounds=lambda im:im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',18);small=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',14)
ready=O/'Ready';ready.mkdir(exist_ok=True);review=O/'Review';review.mkdir(exist_ok=True)
manifest=[]
for e in scope:
 sel=O/f"Selected-{e['key']}-v2.json"
 if not sel.exists():sel=O/f"Selected-{e['key']}-v1.json"
 if not sel.exists():continue
 j=json.loads(sel.read_text(encoding='utf-8-sig'));old=Image.open(e['before']).convert('RGBA');src=Image.open(j['source']).convert('RGBA');assert src.getextrema()[3][0]==0,'Missing genuine alpha'
 a=bounds(old);b=bounds(src);f=src.crop(b);s=(a[3]-a[1])/f.height
 f=f.resize((round(f.width*s),a[3]-a[1]),Image.Resampling.LANCZOS);xy=(round((a[0]+a[2]-f.width)/2),a[1]);out=Image.new('RGBA',old.size);out.alpha_composite(f,xy);p=ready/Path(e['target']).name;out.save(p)
 aa=np.array(old.getchannel('A'))>=180;ab=np.array(out.getchannel('A'))>=180
 manifest.append({**e,'source':j['source'],'selection':str(sel),'ready':str(p),'beforeBounds':a,'afterBounds':bounds(out),'uniformScale':s,'offset':xy,'alphaOverlap':float(np.logical_and(aa,ab).sum()/np.logical_or(aa,ab).sum()),'afterSha256':H(p),'generatedCanvas':list(src.size),'generatedGenuineAlpha':True,'mechanicalMethod':'Alpha180 subject bbox crop; uniform height scaling; original body center/bottom and original canvas restored; no color/alpha painting'})
paths=[]
for page,start in enumerate(range(0,len(manifest),4),1):
 rows=manifest[start:start+4];board=Image.new('RGB',(1600,50+len(rows)*400),(21,22,23));d=ImageDraw.Draw(board);d.text((10,6),'SOURCE COMPARISON ONLY: own ORIGINAL / corrected own direction / selected FRONT color authority',font=font,fill=(224,221,210))
 for ri,j in enumerate(rows):
  y=45+ri*400;d.text((10,y),j['key']+' | alpha overlap '+str(round(j['alphaOverlap'],4)),font=font,fill=(220,220,215))
  for col,path in enumerate([j['before'],j['ready'],j['frontReference']]):
   im=Image.open(path).convert('RGBA');im=im.crop(bounds(im));s=min(505/im.width,355/im.height);im=im.resize((round(im.width*s),round(im.height*s)),Image.Resampling.LANCZOS);board.paste(im,(col*530+(530-im.width)//2,y+30),im)
 p=review/f'Compare-{page}.jpg';board.save(p,quality=96);paths.append(str(p))
for act in (1,2,3):
 bg=Image.open(R/f'Docs/Production/AppliedColorDirection-2026-11-01/Runtime/Backgrounds/Screens/Final-Applied-B{act}-Base-Player-Doors.jpg').convert('RGBA')
 for page,start in enumerate(range(0,len(manifest),7),1):
  rows=manifest[start:start+7];board=Image.new('RGB',(1800,50+((len(rows)+2)//3)*375),(17,18,19));d=ImageDraw.Draw(board);d.text((10,5),f'SOURCE COMPOSITES on actual B{act} scene (not an engine screenshot of new NPC)',font=font,fill=(225,221,209))
  for ri,j in enumerate(rows):
   scene=bg.copy();im=Image.open(j['ready']).convert('RGBA');im=im.crop(bounds(im));s=scene.height*.38/im.height;im=im.resize((round(im.width*s),round(im.height*s)),Image.Resampling.LANCZOS);scene.alpha_composite(im,(round(scene.width*.25-im.width*.5),round(scene.height*.79-im.height)));scene.thumbnail((590,335),Image.Resampling.LANCZOS);x=(ri%3)*600;y=50+(ri//3)*375;board.paste(scene.convert('RGB'),(x,y+30));d.text((x+5,y),j['key'],font=small,fill=(220,218,210))
  p=review/f'B{act}-Source-{page}.jpg';board.save(p,quality=96);paths.append(str(p))
(O/'Ready.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8');(O/'Review-Boards.json').write_text(json.dumps(paths,indent=2));print(json.dumps({'ready':len(manifest),'minAlphaOverlap':min((j['alphaOverlap'] for j in manifest),default=None),'boards':paths}))
if '--install' in sys.argv:
 assert len(manifest)==14 and all(j['pose']!='Front' for j in manifest)
 # Guard all targets before any mutation. Root owns all Fronts and importer/data/code.
 for j in manifest:
  t=R/j['target'];assert H(t) in (j['beforeSha256'],j['afterSha256']),'Preserve concurrent edit '+str(t);assert H(str(t)+'.meta')==j['metaSha256'];assert Image.open(j['ready']).size==tuple(j['canvas'])
 for j in manifest:
  t=R/j['target']
  if H(t)!=j['afterSha256']:
   tmp=t.with_name('.'+t.name+'.directions14-install');tmp.write_bytes(Path(j['ready']).read_bytes());os.replace(tmp,t)
 for j in manifest:assert H(R/j['target'])==j['afterSha256'] and H(str(R/j['target'])+'.meta')==j['metaSha256']
 (O/'Installed.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8');checks=[]
 for j in manifest:
  p=R/j['target'];im=Image.open(p);checks.append({'key':j['key'],'PNG':im.format=='PNG','RGBA':im.mode=='RGBA','canvasPreserved':list(im.size)==j['canvas'],'metaUnchanged':H(str(p)+'.meta')==j['metaSha256'],'hashChanged':H(p)!=j['beforeSha256'],'installedMatches':H(p)==j['afterSha256'],'footBottomPreserved':bounds(im)[3]==j['beforeBounds'][3],'bodyHeightPreserved':bounds(im)[3]-bounds(im)[1]==j['beforeBounds'][3]-j['beforeBounds'][1],'alphaOverlap':j['alphaOverlap']})
 passed=all(all(v for k,v in c.items() if k not in ('key','alphaOverlap')) for c in checks);(O/'Installation-Verification.json').write_text(json.dumps({'count':len(checks),'allPass':passed,'checks':checks},ensure_ascii=False,indent=2),encoding='utf-8');assert passed;print(json.dumps({'installed':14,'canvasMetaFootHeightHashChecksAllPass':True}))
