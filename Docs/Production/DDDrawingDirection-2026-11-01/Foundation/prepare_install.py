from pathlib import Path
from PIL import Image,ImageDraw
import json,hashlib,os,sys
R=Path('E:/Github/Proj_Behemoth');O=R/'Docs/Production/DDDrawingDirection-2026-11-01/Foundation'
H=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
rows=json.loads((O/'Scope.json').read_text('utf-8-sig'));outdir=O/'Ready';outdir.mkdir(exist_ok=True);manifest=[]
for e in rows:
 if e['direction']=='Walls':
  selected=json.loads((O.parent/'B1-Approved-SurfaceCleanup-v2.json').read_text('utf-8-sig'));im=Image.open(selected['source']).convert('RGBA');assert list(im.size)==e['canvas'];out=im;xy=[0,0];s=1
 else:
  selection=O/('Selected-'+e['key']+'-v2.json');selection=selection if selection.exists() else O/('Selected-'+e['key']+'.json');selected=json.loads(selection.read_text('utf-8-sig'));im=Image.open(selected['source']).convert('RGBA');b=im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox();a=e['bounds'];s=(a[3]-a[1])/(b[3]-b[1]);im=im.crop(b);im=im.resize((round(im.width*s),a[3]-a[1]),Image.Resampling.LANCZOS);xy=[round((a[0]+a[2]-im.width)/2),a[1]];out=Image.new('RGBA',e['canvas']);out.alpha_composite(im,tuple(xy))
 p=outdir/Path(e['target']).name;out.save(p);manifest.append({**e,'source':selected['source'],'ready':str(p),'uniformScale':s,'offset':xy,'afterSha256':H(p)})
bg=Image.open(manifest[0]['ready']).convert('RGBA');comp=bg.copy()
for e in manifest[1:]:comp.alpha_composite(Image.open(e['ready']).convert('RGBA'))
comp.save(O/'Composition-ThreeDoors.png')
board=Image.new('RGB',(1672,1000),(12,13,14));d=ImageDraw.Draw(board)
for i,im in enumerate([bg,comp]):im.thumbnail((1672,470),Image.Resampling.LANCZOS);board.paste(im,((1672-im.width)//2,i*500+25));d.text((12,i*500+4),['CLEANED APPROVED BACKGROUND','SOURCE COMPOSITION - all three physical door overlays'][i],fill='white')
board.save(O/'Review.jpg',quality=96);(O/'Prepared.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print('Prepared4; uniform framing only.')
if '--install' in sys.argv:
 old={e['key']:e for e in json.loads((O/'Installed.json').read_text('utf-8-sig'))} if (O/'Installed.json').exists() else {}
 for e in manifest:
  t=R/e['target'];assert H(t) in [e['beforeSha256'],e['afterSha256'],old.get(e['key'],{}).get('afterSha256')];assert H(str(t)+'.meta')==e['metaSha256']
 for e in manifest:
  t=R/e['target'];tmp=t.with_name('.'+t.name+'.install');tmp.write_bytes(Path(e['ready']).read_bytes());os.replace(tmp,t)
 for e in manifest:assert H(R/e['target'])==e['afterSha256'];assert H(str(R/e['target'])+'.meta')==e['metaSha256']
 (O/'Installed.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print('Installed4 actual editable PNGs, original canvas/meta/GUID preserved.')
