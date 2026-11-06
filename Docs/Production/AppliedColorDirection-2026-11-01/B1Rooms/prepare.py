from pathlib import Path
import json,hashlib,shutil
from PIL import Image
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
rows=[]
for r in json.loads((HERE/'Jobs.json').read_text(encoding='utf-8')):
 p=ROOT/r['target'];before=HERE/'Before'/r['target'];before.parent.mkdir(parents=True,exist_ok=True)
 if not before.exists():shutil.copy2(p,before)
 assert sha(before)==sha(p),'Production modified after backup; inspect: '+str(p)
 meta=p.with_suffix('.png.meta');bm=before.with_suffix('.png.meta')
 if not bm.exists():shutil.copy2(meta,bm)
 assert sha(bm)==sha(meta)
 rows.append(dict(id=r['id'],target=r['target'],before=str(before),beforeSha256=sha(before),metaSha256=sha(meta),canvas=Image.open(before).size,referenceRoles=['image1 restored original/geometry','image2 B1 quiet color anchor','image3/4 actual DD palette/value only']))
(HERE/'BeforeManifest.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
print('Frozen source PNG/meta backups',len(rows))
