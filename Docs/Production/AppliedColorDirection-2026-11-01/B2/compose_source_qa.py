"""QA ONLY: simulate the existing authored mount rectangles/exposure; no production writes."""
from pathlib import Path
from PIL import Image
import json,re,numpy as np
H=Path(__file__).resolve().parent;R=H.parents[3]
prepared=json.loads((H/'Prepared.json').read_text('utf-8'))
lookup={e['key']:e for e in prepared}
text=(R/'Assets/Data/Presentation/Angular/B2.asset').read_text('utf-8')
block=re.search(r'^  openingPlacement:\n(.*?)(?=^  floorObjectCorners:)',text,re.M|re.S).group(1)
rects=[{k:float(v) for k,v in re.findall(r'^    (x|y|width|height): ([^\n]+)',q,re.M)} for q in block.split('  - serializedVersion: 2')[1:]]
proposal=json.loads((H/'B2-Left-MountingProposal.json').read_text('utf-8'));rects[1]=proposal['recommendedAuthoredValue']
record=[]
for key in ['B2-Base-v1','B2-Oath-v1','B2-Supply-v1','B2-Watch-v1','B2-Payroll-v1','B2-Root-v1']:
 room=Image.open(H/'Ready'/lookup[key]['target']).convert('RGBA');W,HH=room.size
 for d,rect in zip(['B2-Forward-v1','B2-Left-v3-CeilingCleanup','B2-Right-v1'],rects):
  door=Image.open(H/'Ready'/lookup[d]['target']).convert('RGBA');bounds=door.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
  # Sample limits exactly like existing Contour; read-only reproduction, not new authored controls.
  x0=max(0,int(rect['x']*W));x1=min(W,int((rect['x']+rect['width'])*W));y0=max(0,int(rect['y']*HH));y1=min(HH,int((rect['y']+rect['height'])*HH))
  rr=np.array(room)[::-1,:,:3];vv=rr[y0:y1:3,x0:x1:3].max(2).ravel()/255;vv=vv[(vv>.12)&(vv<.65)]
  pp=np.array(door)[::-1];opaque=pp[pp[:,:,3]>=180][:,:3][::3];pv=opaque.max(1)/255;pv=pv[(pv>.12)&(pv<.65)]
  exposure=float(np.clip(np.sort(vv)[len(vv)//2]/np.sort(pv)[len(pv)//2],.45,1)) if len(vv) and len(pv) else 1
  crop=door.crop(bounds);a=np.array(crop);a[:,:,:3]=(a[:,:,:3]*exposure).astype('uint8');crop=Image.fromarray(a).resize((round(rect['width']*W),round(rect['height']*HH)),Image.Resampling.BICUBIC)
  xy=(round(rect['x']*W),round((1-rect['y']-rect['height'])*HH));room.alpha_composite(crop,xy)
  record.append({'room':key,'door':d,'mount':rect,'exposureApprox':exposure,'alpha180Bounds':bounds,'limitation':'QA approximation of existing source-opaque-bounds-to-authored-Rect and ambient exposure; actual Unity sampling/resampling/presentation may differ slightly. PNGs unmodified.'})
 room.convert('RGB').save(H/'Review'/(key+'-Doors-Composite.jpg'),quality=95)
(H/'SourceComposition.json').write_text(json.dumps(record,indent=2),encoding='utf-8')
print('Saved six source-composition QA images; no production writes.')
