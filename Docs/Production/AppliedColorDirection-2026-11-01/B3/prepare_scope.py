"""Capture exact current B3 originals/meta before palette-only built-in edits."""
from pathlib import Path
import json,hashlib,shutil
from PIL import Image
OUT=Path(__file__).resolve().parent;ROOT=OUT.parents[3];A=ROOT/'Assets'
targets=sorted(p for p in (A/'Art/World').rglob('*.png') if 'B3' in p.name)
assert len(targets)==13
rows=[]
for p in targets:
 rel=p.relative_to(ROOT);b=OUT/'Before'/rel;b.parent.mkdir(parents=True,exist_ok=True)
 if not b.exists():shutil.copy2(p,b)
 m=Path(str(p)+'.meta');bm=Path(str(b)+'.meta')
 if not bm.exists():shutil.copy2(m,bm)
 sha=lambda x:hashlib.sha256(x.read_bytes()).hexdigest()
 im=Image.open(b)
 rows.append({'target':str(rel).replace('\\','/'),'original':str(b),'canvas':im.size,'beforeSha256':sha(b),'metaSha256':sha(bm),'status':'original backed up; generation pending'})
(OUT/'Scope.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(rows,ensure_ascii=True))
