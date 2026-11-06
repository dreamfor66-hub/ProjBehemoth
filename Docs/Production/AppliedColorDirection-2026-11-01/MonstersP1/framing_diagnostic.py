"""QA-only search for a uniform framing offset; never paints color or alpha."""
from pathlib import Path
from PIL import Image
import numpy as np,json
HERE=Path(__file__).resolve().parent
rows=json.loads((HERE/'CandidateManifest.json').read_text(encoding='utf-8'));before={r['key']:r for r in json.loads((HERE/'BeforeManifest.json').read_text(encoding='utf-8'))}
results=[]
for r in rows:
 if r['alphaIoU256']>=.94:continue
 old=Image.open(before[r['key']]['sourceOriginal']).convert('RGBA');new=Image.open(r['ready']).convert('RGBA')
 a=np.asarray(old.getchannel('A').resize((128,128),Image.Resampling.LANCZOS))>128;area=int(a.sum());best=(0,1,0,0)
 b0=new.getchannel('A').resize((128,128),Image.Resampling.LANCZOS)
 for scale in np.arange(.94,1.061,.01):
  size=round(128*scale);b=np.asarray(b0.resize((size,size),Image.Resampling.NEAREST))>128
  for dx in range(-5,6):
   for dy in range(-5,6):
    x=(128-size)//2+dx;y=(128-size)//2+dy;sx=max(0,x);sy=max(0,y);ex=min(128,x+size);ey=min(128,y+size)
    region=b[sy-y:ey-y,sx-x:ex-x];intersection=int(np.logical_and(a[sy:ey,sx:ex],region).sum());union=area+int(region.sum())-intersection;iou=intersection/union
    if iou>best[0]:best=(iou,round(float(scale),3),dx,dy)
 results.append(dict(key=r['key'],baseline=r['alphaIoU256'],coarseBest=best,canvas=old.size))
(HERE/'FramingDiagnostic.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(results,ensure_ascii=False))
