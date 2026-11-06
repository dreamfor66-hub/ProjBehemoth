"""Read-only prior DD painting rollback coverage; no production writes."""
from pathlib import Path
import json,hashlib
from collections import Counter
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[2]
STAGE=ROOT/'Docs/Production/WorldRenewal-2026-11-01'
M=STAGE/'CombatMood'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
rows=[];pending=[]
for manifest in ['MerchantInstallation.json','SecondaryInstallation.json']:
 for record in read(M/manifest):
  target=(record.get('production') or 'Assets/'+record['target']).replace('\\','/')
  original=Path(record.get('sourceBackup') or str(STAGE/'Before'/target))
  expected=record.get('productionSha256') or record['sha256']
  if not original.is_file():
   pending.append(dict(target=target,manifest=manifest,reason='No pre-DD original backup; do not undo newly created functional art.'))
   continue
  before=sha(original);current=sha(ROOT/target)
  if record.get('originalSha256') and record['originalSha256']!=before:
   pending.append(dict(target=target,manifest=manifest,reason='Saved original backup does not match originalSha256; no restore proposed.'))
   continue
  if before==expected:
   pending.append(dict(target=target,manifest=manifest,reason='Before equals installed; not a known painting replacement.'))
   continue
  status='alreadyoriginal' if current==before else 'restore' if current==expected else 'conflict'
  rows.append(dict(target=target,original=str(original),beforeSha256=before,expectedAfterSha256=expected,currentSha256=current,status=status,sourceManifest=str(M/manifest),scope='Prior actual DD mood repaint; original existed before replacement. PNG only, native/meta/data untouched.'))
assert len(rows)==len({r['target'] for r in rows})
(HERE/'Reset-Monsters-PriorMood-plan.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
(HERE/'Reset-Monsters-PriorMood-pending.json').write_text(json.dumps(pending,ensure_ascii=False,indent=2),encoding='utf-8')
overlap=set(r['target'] for r in rows)&set(r['target'] for r in read(HERE/'Reset-Monsters-plan.json'))
report=dict(count=len(rows),statuses=dict(Counter(r['status'] for r in rows)),manifests=dict(Counter(Path(r['sourceManifest']).name for r in rows)),overlapWithMain31=sorted(overlap),pending=pending)
(HERE/'Reset-Monsters-PriorMood-evidence.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(report,ensure_ascii=False))
