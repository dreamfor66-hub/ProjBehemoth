"""Read-only aperture/fit diagnostics; never mutate authored data or source PNGs."""
from pathlib import Path
from PIL import Image,ImageFilter
from collections import deque
import json,re,numpy as np
H=Path(__file__).resolve().parent;R=H.parents[3]
records=json.loads((H/'Prepared.json').read_text('utf-8'));row=next(e for e in records if e['key']=='B2-Left-v3-CeilingCleanup')
old=Image.open(row['originalInput']).convert('RGBA');new=Image.open(H/'Ready'/row['target']).convert('RGBA')
def opening(im,threshold=38):
 a=np.array(im);mask=((a[:,:,3]>240)&(a[:,:,:3].max(2)<threshold)).astype('uint8')*255
 mask=np.array(Image.fromarray(mask).filter(ImageFilter.MinFilter(9)))>0
 # Fixed ROI contains the original doorway and has no border-touching interior; no spatial alignment.
 x0,y0=240,80;c=mask[y0:800,x0:490];seen=np.zeros(c.shape,dtype=bool);largest=[]
 for sy,sx in zip(*np.where(c)):
  if seen[sy,sx]:continue
  q=deque([(sy,sx)]);seen[sy,sx]=True;component=[]
  while q:
   y,x=q.popleft();component.append((int(y+y0),int(x+x0)))
   for yy,xx in [(y-1,x),(y+1,x),(y,x-1),(y,x+1)]:
    if 0<=yy<c.shape[0] and 0<=xx<c.shape[1] and c[yy,xx] and not seen[yy,xx]:seen[yy,xx]=True;q.append((yy,xx))
  if len(component)>len(largest):largest=component
 rows={}
 for y,x in largest:
  if y not in rows:rows[y]=[x,x]
  else:rows[y]=[min(rows[y][0],x),max(rows[y][1],x)]
 return rows
a,b=opening(old,16),opening(new,16);common=sorted(set(a)&set(b));diff=[max(abs(a[y][i]-b[y][i]) for i in [0,1]) for y in common]
samples=[{'y':y,'beforeLeftRight':a[y],'afterLeftRight':b[y],'deltaLeftRight':[b[y][i]-a[y][i] for i in [0,1]]} for y in [250,300,350,400,500,600,700] if y in a and y in b]
a38,b38=opening(old,38),opening(new,38);common38=sorted(set(a38)&set(b38));diff38=[max(abs(a38[y][i]-b38[y][i]) for i in [0,1]) for y in common38]
diag={'method':'Actual black mask maxRGB<16/alpha>240,9x9 erosion, largest connected aperture component; no alignment or deformation.','samples':samples,'commonRows':len(common),'medianEdgeShiftPx':float(np.median(diff)),'maxEdgeShiftPx':int(max(diff)),'sourceOpeningRows':[min(a),max(a)],'afterOpeningRows':[min(b),max(b)],'currentRuntimeThreshold38Diagnostic':{'medianEdgeShiftPx':float(np.median(diff38)),'maxEdgeShiftPx':int(max(diff38)),'cause':'Dark neutral jamb material now falls below38; the runtime mask absorbs it into aperture. This is color-classification ambiguity, not evidence that the actual black doorway shape moved by that amount.'},'limitation':'Opening color-dependent erosion is only a diagnostic. Gable outline, material edge and actual Unity mounting/ground must still be visually inspected.'}
(H/'Left-Aperture-Diagnostic.json').write_text(json.dumps(diag,indent=2),encoding='utf-8')
s=(R/'Assets/Data/Presentation/Angular/B2.asset').read_text('utf-8');block=re.search(r'^  openingPlacement:\n(.*?)(?=^  floorObjectCorners:)',s,re.M|re.S).group(1)
rects=[{k:float(v) for k,v in re.findall(r'^    (x|y|width|height): ([^\n]+)',q,re.M)} for q in block.split('  - serializedVersion: 2')[1:]];rect=rects[1]
l,t,rr,bb=row['sourceAlpha180Bounds'];W,HH=old.size
sx=rect['width']/((rr-l)/W);sy=rect['height']/((bb-t)/HH);ox=rect['x']-l/W*sx;oy=rect['y']-(1-bb/HH)*sy
nl,nt,nr,nb=row['afterAlpha180Bounds'];nrect={'x':ox+nl/W*sx,'y':oy+(1-nb/HH)*sy,'width':(nr-nl)/W*sx,'height':(nb-nt)/HH*sy}
proposal={'target':'Assets/Data/Presentation/Angular/B2.asset','field':'openingPlacement[1]','expectedCurrentAuthoredValue':rect,'recommendedAuthoredValue':nrect,'originalPhysicalFullCanvasTransform':{'scaleX':sx,'scaleY':sy,'offsetX':ox,'offsetY':oy},'beforeAlpha180Bounds':[l,t,rr,bb],'afterAlpha180Bounds':[nl,nt,nr,nb],'reason':'Only unrelated copied ceiling was removed. Existing automatic alpha-bounds fit otherwise enlarges the retained door. Retarget the existing authored mounting Rect to the new source bounds to preserve the ORIGINAL full-canvas physical scale/offset exactly; do not reshape the PNG or copy stale derived contours.','mutation':'PROPOSAL ONLY; root owns guarded data application and Unity verification.','geometryLimits':diag}
(H/'B2-Left-MountingProposal.json').write_text(json.dumps(proposal,indent=2),encoding='utf-8')
print(json.dumps({'recommendedMount':nrect,'apertureMedian':diag['medianEdgeShiftPx'],'apertureMax':diag['maxEdgeShiftPx'],'samples':samples}))
