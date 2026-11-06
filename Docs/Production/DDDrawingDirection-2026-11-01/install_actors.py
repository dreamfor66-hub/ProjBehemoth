from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,os,sys,math
R=Path('E:/Github/Proj_Behemoth');O=Path(sys.argv[1]).resolve();H=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest();rows=json.loads((O/'Scope.json').read_text('utf-8-sig'));ready=O/'Ready';ready.mkdir(exist_ok=True);manifest=[]
for e in rows:
 key=e['key'];p=O/('Selected-'+key+'-v2.json')
 if not p.exists():p=O/('Selected-'+key+'.json')
 if not p.exists():
  if '--partial' in sys.argv:continue
  if key!='HUD':raise FileNotFoundError(p)
 if key=='HUD':
  portrait=next(x for x in manifest if x['key']=='Portrait');im=Image.open(portrait['ready']).convert('RGBA');out=im.resize(e['canvas'],Image.Resampling.LANCZOS);source=portrait['ready'];s=e['canvas'][0]/im.width;xy=[0,0]
 else:
  selected=json.loads(p.read_text('utf-8-sig'));source=selected['source'];im=Image.open(source).convert('RGBA');s=1;xy=[0,0]
  if e['kind']=='opaque':
   assert abs(im.width/im.height-e['canvas'][0]/e['canvas'][1])<.004,(key,im.size);out=im.resize(e['canvas'],Image.Resampling.LANCZOS)
  else:
   assert im.getextrema()[3][0]==0,('Expected genuine alpha',key)
   b=im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox();a=e['bounds'];s=min((a[3]-a[1])/(b[3]-b[1]),min(a[0]+a[2],2*e['canvas'][0]-a[0]-a[2])/(b[2]-b[0]));im=im.crop(b);im=im.resize((round(im.width*s),round(im.height*s)),Image.Resampling.LANCZOS);xy=[round((a[0]+a[2]-im.width)/2),a[3]-im.height];assert xy[0]>=0 and xy[0]+im.width<=e['canvas'][0],('Source does not fit without clipping',key,xy,im.size);out=Image.new('RGBA',e['canvas']);out.alpha_composite(im,tuple(xy))
 dest=ready/(key+'.png');out.save(dest);manifest.append({**e,'source':source,'ready':str(dest),'uniformScale':s,'offset':xy,'afterSha256':H(dest)})
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
for page in range(math.ceil(len(manifest)/9)):
 board=Image.new('RGB',(1440,1200),(24,26,28));d=ImageDraw.Draw(board)
 for i,e in enumerate(manifest[page*9:page*9+9]):
  im=Image.open(e['ready']).convert('RGBA');b=im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox();im=im.crop(b);im.thumbnail((465,355));x=(i%3)*480;y=(i//3)*400;board.paste(im,(x+(480-im.width)//2,y+30),im);d.text((x+6,y+5),e['key'],font=font,fill='white')
 board.save(O/f'Review-{page+1}.jpg',quality=96)
(O/'Prepared.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8');print('Prepared',len(manifest),'of',len(rows))
if '--install' in sys.argv:
 prior=O/'Installed.json';old={x['key']:x for x in json.loads(prior.read_text('utf-8-sig'))} if prior.exists() else {}
 for e in manifest:
  t=R/e['target'];assert H(t) in [e['beforeSha256'],e['afterSha256'],old.get(e['key'],{}).get('afterSha256')],str(t);assert H(str(t)+'.meta')==e['metaSha256']
 for e in manifest:
  t=R/e['target'];tmp=t.with_name('.'+t.name+'.install');tmp.write_bytes(Path(e['ready']).read_bytes());os.replace(tmp,t)
 for e in manifest:assert H(R/e['target'])==e['afterSha256'];assert H(str(R/e['target'])+'.meta')==e['metaSha256'];old[e['key']]=e
 prior.write_text(json.dumps(list(old.values()),ensure_ascii=False,indent=2),encoding='utf-8');print('Installed',len(manifest),'editable production PNGs; original meta/canvas retained')
