"""Author the corrected mounting rectangles after removing unrelated paint fragments.

The physical doorway transform is the prior approved composition. Source bounds
changed when non-door pillar fragments were removed. The existing designer input
is therefore retargeted to the actual new jamb painting. No duplicate fitting knob
is added: ExplorationArtPreparation still computes its scale/offset/contour/exposure.
"""
from pathlib import Path
from PIL import Image
import json,shutil
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3]
history=json.loads((HERE/'DoorTransforms-OriginalHistorical.json').read_text('utf-8'))
layouts=[];record=[]
for act in ('B2','B3'):
 asset=f'Assets/Data/Presentation/Angular/{act}.asset';data=ROOT/asset;backup=HERE/'BeforeRetarget'/asset;backup.parent.mkdir(parents=True,exist_ok=True)
 if not backup.exists():shutil.copy2(data,backup)
 frames=[]
 for direction,fit in zip(('Forward','Left','Right'),history[act]['doors']):
  path=f'Assets/Art/World/Angular/Backdrops/{act}-{direction}.png';im=Image.open(ROOT/path).convert('RGBA');l,t,r,b=im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox();w,h=im.size
  frame={'x':fit['offsetX']+l/w*fit['scaleX'],'y':fit['offsetY']+(1-b/h)*fit['scaleY'],'width':(r-l)/w*fit['scaleX'],'height':(b-t)/h*fit['scaleY']}
  frames.append(frame);record.append({'act':act,'direction':direction,'path':path,'sourceBoundsTopLeftLTRB':[l,t,r,b],'priorApprovedTransform':fit,'correctedAuthoredMountingRect':frame})
 layouts.append({'asset':asset,'doorways':frames})
out=json.dumps({'floors':layouts},ensure_ascii=False,indent=2)
(HERE/'CorrectedMountingLayout.json').write_text(out,encoding='utf-8');(HERE/'MountRetargetEvidence.json').write_text(json.dumps(record,indent=2),encoding='utf-8')
request=ROOT/'Docs/Production/Exploration-2026-10-31/BackgroundRevision/Layout.request';staging=request.with_suffix('.mood-staging');staging.write_text(out,encoding='utf-8');staging.replace(request)
print('Queued existing editor preparation with six corrected mounting rectangles; contours and exposure remain automatically derived.')
