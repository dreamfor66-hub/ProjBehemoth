"""Mechanical fit/pad/crops and QA only; painting/color edits use built-in imagegen."""
from pathlib import Path
from PIL import Image,ImageOps,ImageDraw,ImageFont
import hashlib,json,shutil,sys,os,numpy as np
OUT=Path(__file__).resolve().parent;ROOT=OUT.parents[3]
scope={r['target']:r for r in json.loads((OUT/'Scope.json').read_text(encoding='utf-8'))}
selected=json.loads((OUT/'Selected.json').read_text(encoding='utf-8'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
records=[]
for j in selected:
 r=scope[j['target']];b=Image.open(r['original']).convert('RGBA');s=Image.open(j['source']).convert('RGBA');dst=OUT/'Ready'/j['target'];dst.parent.mkdir(parents=True,exist_ok=True)
 if j.get('fitAlphaBox'):
  # Exact same coordinate anchors from source crop; one uniform scale only.
  sb=s.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox();ob=j['fitAlphaBox'];sc=(ob[3]-ob[1])/(sb[3]-sb[1]) if j.get('fitByHeight') else min((ob[2]-ob[0])/(sb[2]-sb[0]),(ob[3]-ob[1])/(sb[3]-sb[1]));size=(round(s.width*sc),round(s.height*sc));offset=(round((ob[0]+ob[2])/2-(sb[0]+sb[2])/2*sc),round(ob[3]-sb[3]*sc));f=s.resize(size,Image.Resampling.LANCZOS);im=Image.new('RGBA',b.size,(0,0,0,0));im.alpha_composite(f,offset);fit={'alphaBoxOriginal':ob,'alphaBoxSource':sb,'uniformScale':sc,'raster':size,'offset':offset,'byHeight':bool(j.get('fitByHeight'))}
 else:
  assert abs(s.width-b.width)<=1 and abs(s.height-b.height)<=1,(j['key'],s.size,b.size)
  # One surplus fully opaque row/column may be cropped at the outer edge only.
  im=Image.new('RGBA',b.size,(0,0,0,255));im.alpha_composite(s,(0,0));fit={'originalFullCanvas':True,'sourceCanvas':s.size,'outerCanvasPaddingOrCrop':(b.width-s.width,b.height-s.height)}
 im.save(dst)
 records.append({'key':j['key'],'target':j['target'],'source':j['source'],'shapeReference':j.get('shape',r['original']),'ready':str(dst),'beforeSha256':r['beforeSha256'],'afterSha256':sha(dst),'canvas':b.size,'metaSha256':r['metaSha256'],'fit':fit,'status':'source and before/after viewed; root actual Unity composition pending'})
f=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',17)
for page in range(0,len(records),5):
 rows=records[page:page+5];board=Image.new('RGB',(1120,350*len(rows)),(22,23,23));d=ImageDraw.Draw(board)
 for n,r in enumerate(rows):
  d.text((10,n*350+4),r['key']+' : Original | Applied-color candidate',font=f,fill='white')
  for col,p in enumerate([r['shapeReference'],r['ready']]):
   im=Image.open(p).convert('RGBA');fit=ImageOps.contain(im,(550,310),Image.Resampling.LANCZOS);board.paste(fit,(col*560+(560-fit.width)//2,n*350+29+(310-fit.height)//2),fit)
 board.save(OUT/('Review-'+str(page//5+1)+'.jpg'),quality=95)
(OUT/'ReadyManifest.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
if '--install' in sys.argv:
 for r in records:
  p=ROOT/r['target'];assert p.resolve().is_relative_to((ROOT/'Assets').resolve());assert sha(Path(str(p)+'.meta'))==r['metaSha256']
  assert sha(p) in (r['beforeSha256'],r['afterSha256']),('Unexpected concurrent PNG edit',r['target'])
  temp=OUT/'InstallPayload.tmp';shutil.copyfile(r['ready'],temp);os.replace(temp,p);assert Image.open(p).size==tuple(r['canvas']);assert sha(Path(str(p)+'.meta'))==r['metaSha256']
 (OUT/'Installed.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
 (OUT/'AssetFiles.json').write_text(json.dumps([str(ROOT/r['target']) for r in records],ensure_ascii=False,indent=2),encoding='utf-8')
 print('Installed',len(records),'PNG, exact original canvas/meta retained')
else:print('Prepared',len(records),'PNG; inspect Review boards before --install')
