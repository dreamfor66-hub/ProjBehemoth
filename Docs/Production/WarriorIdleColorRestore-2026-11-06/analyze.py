"""Read-only material color analysis; no pixel editing or image writes."""
from PIL import Image
from pathlib import Path
import numpy as np, json

OUT=Path(__file__).parent
paths={
 'reference':OUT.parent/'WarriorIdleRelaxed-2026-11-06/Before/Idle-Tight.png',
 'current':OUT.parent/'WarriorIdleLockedPose-2026-11-06/Generated-Idle.png'
}
result={}
for name,path in paths.items():
 a=np.asarray(Image.open(path).convert('RGBA')).astype(float)
 r,g,b=[a[:,:,i] for i in range(3)]
 mx=np.max(a[:,:,:3],axis=2); mn=np.min(a[:,:,:3],axis=2)
 sat=(mx-mn)/np.maximum(1,mx)
 active=(a[:,:,3]>200)&(mx>48)
 blue=active&(b-r>=8)&(b-g>=2)
 brown=active&(r>g)&(g>b)&(sat>.32)&~blue
 ivory=active&(r>=g)&(g>=b)&(r-b>=12)&(sat>=.08)&~blue&~brown
 steel=active&~blue&~brown&~ivory
 lum=.2126*r+.7152*g+.0722*b
 result[name]={}
 for mat,mask in [('steel',steel),('ivory',ivory),('blue',blue),('leather',brown)]:
  pixels=a[:,:,:3][mask]
  result[name][mat]=dict(count=int(mask.sum()),luma=np.percentile(lum[mask],[10,25,50,75,90,97]).round(2).tolist(),rgbMedian=np.median(pixels,axis=0).round(2).tolist())
print(json.dumps(result,indent=2))
(OUT/'MaterialStatistics.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
