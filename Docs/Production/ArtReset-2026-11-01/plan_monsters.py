"""Read-only installed-art rollback plan; never changes production files."""
from pathlib import Path
import json,hashlib
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[2]
STAGE=ROOT/'Docs/Production/ExistingArtMood-2026-11-01/Monsters'
PALETTE=ROOT/'Docs/Production/PaletteCohesion-2026-11-01/Dog'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def entry(target,original,expected,before_expected=None):
 current=sha(ROOT/target); before=sha(original)
 assert not before_expected or before==before_expected,'Original backup differs: '+str(original)
 return dict(target=target,original=str(original),beforeSha256=before,expectedAfterSha256=expected,currentSha256=current,status='alreadyoriginal' if current==before else 'restore' if current==expected else 'conflict')
rows=[]
# Only actual Installation records (29), not ReadyManifest's uninstalled candidates.
for r in read(STAGE/'Installation.json'):
 target='Assets/'+r['target']; original=STAGE/'Before'/target
 rows.append(entry(target,original,r['sha256']))
assert len(rows)==29 and len({r['target'] for r in rows})==29
for r in read(PALETTE/'InstalledPaintings.json'):
 rows.append(entry(r['production'],PALETTE/'Before'/r['production'],r['sha256'],r['beforeSha256']))
assert len(rows)==31 and len({r['target'] for r in rows})==31
(HERE/'Reset-Monsters-plan.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
from collections import Counter
print(json.dumps(dict(total=len(rows),mainInstalled29=dict(Counter(r['status'] for r in rows[:29])),paletteDogs2=dict(Counter(r['status'] for r in rows[29:]))),ensure_ascii=False))
