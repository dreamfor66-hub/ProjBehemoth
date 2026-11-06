"""Read-only material measurements and approximate source composites for review."""
from pathlib import Path
import re,json,hashlib
from PIL import Image
import numpy as np
OUT=Path(__file__).resolve().parent;ROOT=OUT.parents[3]
records=json.loads((OUT/'Installed.json').read_text(encoding='utf-8'))
asset=(OUT.parent/'Root/Before/Assets/Data/Presentation/Angular/B3.asset').read_text(encoding='utf-8')
scales=[tuple(map(float,v)) for v in re.findall(r'canvasScale: \{x: ([^,]+), y: ([^}]+)\}',asset)];offsets=[tuple(map(float,v)) for v in re.findall(r'canvasOffset: \{x: ([^,]+), y: ([^}]+)\}',asset)]
doors=[r for r in records if r['key'].startswith('Door')]
for name in ['Base','Oath','Archive']:
 r=next(r for r in records if r['key']==name);im=Image.open(r['ready']).convert('RGBA');w,h=im.size
 for i,d in enumerate(doors):
  door=Image.open(d['ready']).convert('RGBA');sx,sy=scales[i];ox,oy=offsets[i];paint=door.resize((round(w*sx),round(h*sy)),Image.Resampling.LANCZOS);im.alpha_composite(paint,(round(w*ox),round(h*(1-sy-oy))))
 im.convert('RGB').save(OUT/f'Composed-{name}-PriorTransform.jpg',quality=95)
def sample(p,box):
 a=np.asarray(Image.open(p).convert('RGB').crop(box),dtype=float).reshape(-1,3);rgb=np.median(a,axis=0);c=rgb/255.;c=np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4);return {'medianRGB':rgb.tolist(),'linearRelativeY':float(c@[.2126,.7152,.0722]),'RminusB':float(rgb[0]-rgb[2])}
samples=[]
for r in records:
 if r['key'].startswith('Door'):continue
 for label,box in [('foregroundFloor',[720,685,1010,735]),('unlitBackWall',[740,270,900,340]),('nearLeftColumn',[115,200,185,290])]:
  samples.append({'asset':r['key'],'material':label,'box':box,'before':sample(r['shapeReference'],box),'after':sample(r['ready'],box),'limit':'Same screen coordinates only; a room may have a different depicted material/occlusion. No universal pass threshold.'})
(OUT/'MaterialSamples.json').write_text(json.dumps(samples,ensure_ascii=False,indent=2),encoding='utf-8')
checks=[]
for r in records:
 p=ROOT/r['target'];sha=lambda x:hashlib.sha256(x.read_bytes()).hexdigest();checks.append({'target':r['target'],'installedSHAValid':sha(p)==r['afterSha256'],'canvasUnchanged':list(Image.open(p).size)==r['canvas'],'metaUnchanged':sha(Path(str(p)+'.meta'))==r['metaSha256'],'originalBackupUntouched':sha(OUT/'Before'/r['target'])==r['beforeSha256'],'alpha180Bounds':Image.open(p).convert('RGBA').getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox()})
(OUT/'Integrity.json').write_text(json.dumps(checks,ensure_ascii=False,indent=2),encoding='utf-8')
assert all(all(r[k] for k in ['installedSHAValid','canvasUnchanged','metaUnchanged','originalBackupUntouched']) for r in checks)
print('Confirmed',len(checks),'installed PNG; original canvas/meta/backups retained; material ROIs',len(samples))
