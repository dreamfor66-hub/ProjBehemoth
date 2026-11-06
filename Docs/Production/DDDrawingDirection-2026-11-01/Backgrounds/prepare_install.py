from pathlib import Path
from PIL import Image,ImageDraw
import json,hashlib,os,sys,math
R=Path('E:/Github/Proj_Behemoth');O=R/'Docs/Production/DDDrawingDirection-2026-11-01/Backgrounds'
H=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
rows=json.loads((O/'Scope.json').read_text('utf-8-sig'));ready=O/'Ready';ready.mkdir(exist_ok=True);manifest=[]
for e in rows:
 p=O/('Selected-'+e['key']+'-v2.json')
 if not p.exists():p=O/('Selected-'+e['key']+'.json')
 selected=json.loads(p.read_text('utf-8-sig'));im=Image.open(selected['source']).convert('RGBA');s=1;xy=[0,0]
 if e['kind'] in ['door','mark']:
  b=im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox();a=e['bounds'];s=(a[3]-a[1])/(b[3]-b[1]);im=im.crop(b);im=im.resize((round(im.width*s),a[3]-a[1]),Image.Resampling.LANCZOS);xy=[round((a[0]+a[2]-im.width)/2),a[1]];out=Image.new('RGBA',e['canvas']);out.alpha_composite(im,tuple(xy))
 else:
  assert abs(im.width/im.height-e['canvas'][0]/e['canvas'][1])<.004,(e['key'],im.size)
  out=im if list(im.size)==e['canvas'] else im.resize(e['canvas'],Image.Resampling.LANCZOS)
 dest=ready/(e['key']+'.png');out.save(dest);manifest.append({**e,'source':selected['source'],'ready':str(dest),'uniformScale':s,'offset':xy,'afterSha256':H(dest)})
review=[]
for act in [1,2,3]:
 group=[e for e in manifest if e['act']==act and e['kind'] in ['base','room']]
 for part in range(math.ceil(len(group)/6)):
  board=Image.new('RGB',(1400,1260),(10,11,12));d=ImageDraw.Draw(board)
  for i,e in enumerate(group[part*6:part*6+6]):
   im=Image.open(e['ready']).convert('RGB');im.thumbnail((698,395));x=(i%2)*700;y=(i//2)*420;board.paste(im,(x,y+24));d.text((x+8,y+5),e['key'],fill='white')
  p=O/f'Review-B{act}-{part+1}.jpg';board.save(p,quality=95);review.append(str(p))
 base=Image.open(next(e['ready'] for e in manifest if e['act']==act and e['kind']=='base')) if act!=1 else Image.open(O.parent/'Foundation/Ready/B1-Walls.png')
 for e in manifest:
  if e['act']==act and e['kind']=='door':
   layer=Image.open(e['ready']).convert('RGBA');
   if layer.size!=base.size:layer=layer.resize(base.size,Image.Resampling.LANCZOS)
   base=base.convert('RGBA');base.alpha_composite(layer)
 base.convert('RGB').save(O/f'Composed-B{act}-Doors.jpg',quality=96)
(O/'Prepared.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print('Prepared',len(manifest),'PNG assets; contact sheets',len(review))
if '--install' in sys.argv:
 for e in manifest:
  t=R/e['target'];assert H(t) in [e['beforeSha256'],e['afterSha256']],str(t);assert H(str(t)+'.meta')==e['metaSha256']
 for e in manifest:
  t=R/e['target'];tmp=t.with_name('.'+t.name+'.install');tmp.write_bytes(Path(e['ready']).read_bytes());os.replace(tmp,t)
 for e in manifest:assert H(R/e['target'])==e['afterSha256'];assert H(str(R/e['target'])+'.meta')==e['metaSha256']
 (O/'Installed.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8');print('Installed',len(manifest),'editable PNGs; canvases/metas preserved')
