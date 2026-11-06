from pathlib import Path
from PIL import Image
import shutil,json,hashlib
R=Path('E:/Github/Proj_Behemoth'); O=R/'Docs/Production/AppliedColorDirection-2026-11-01/Root'
paths=['Assets/Art/World/Angular/Restoration01/B1-'+s+'.png' for s in ['Walls','Forward','Left','Right']]+['Assets/Data/Presentation/Angular/B'+str(n)+'.asset' for n in [1,2,3]]
records=[]
for p in paths:
 for suffix in ['', '.meta']:
  src=R/(p+suffix)
  if not src.exists():continue
  dst=O/'Before'/(p+suffix);dst.parent.mkdir(parents=True,exist_ok=True)
  if not dst.exists():shutil.copy2(src,dst)
  records.append({'path':p+suffix,'sha256':hashlib.sha256(dst.read_bytes()).hexdigest()})
(O/'BeforeManifest.json').write_text(json.dumps(records,indent=2),encoding='utf-8')
shutil.copy2(R/'Docs/Production/ArtReset-2026-11-01/B1-ColorOnly.png',R/'Assets/Art/World/Angular/Restoration01/B1-Walls.png')
# Input crops only, no painted pixels altered. Original world coordinates retained in manifest.
jobs=[]
for d,rect in [('Forward',(678,170,1000,610)),('Left',(275,170,432,675)),('Right',(1270,215,1395,655))]:
 im=Image.open(O/'Before'/('Assets/Art/World/Angular/Restoration01/B1-'+d+'.png'))
 target=O/(d+'-OriginalCrop.png');im.crop(rect).save(target)
 bg=Image.open(R/'Assets/Art/World/Angular/Restoration01/B1-Walls.png');ref=O/(d+'-MountingCrop.png');bg.crop(rect).save(ref)
 jobs.append({'direction':d,'crop':list(rect),'target':str(target),'reference':str(ref),'canvas':list(im.size)})
(O/'DoorCropInputs.json').write_text(json.dumps(jobs,indent=2),encoding='utf-8')
print('B1 base installed; original PNG/meta/data backed up; 3 exact source crops prepared.')
