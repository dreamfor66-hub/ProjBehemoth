"""Read production/backups/manifests; write reset PLANS only, never production assets."""
from pathlib import Path
import hashlib,json,collections

ROOT=Path(__file__).resolve().parents[3]
DOCS=ROOT/'Docs/Production'
OUT=Path(__file__).resolve().parent
WE=DOCS/'ExistingArtMood-2026-11-01/WorldEvent'
PA=DOCS/'PaletteCohesion-2026-11-01'
WR=DOCS/'WorldRenewal-2026-11-01'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest() if p.is_file() else None
def rel(p):
 p=str(p).replace('\\','/')
 if p.startswith(str(ROOT).replace('\\','/')+'/'):return p[len(str(ROOT))+1:]
 if p.startswith('Art/'):return 'Assets/'+p
 return p
def write(name,obj):(OUT/name).write_text(json.dumps(obj,ensure_ascii=False,indent=2),encoding='utf-8')

latest=read(WE/'ReadyForRoot.json')['targets']
installed={rel(r['target']):r for r in read(WE/'Installed.json')}
index={r['path']:r for r in read(DOCS/'ExistingArtMood-2026-11-01/ExistingArtIndex.json')['files']}
palette={r['path']:r for r in read(PA/'InstalledArtManifest.json')['installedPaintings']}
earlier={r['path']:r for r in read(WR/'InstalledArtManifest.json')['files']}
dog={r['production']:r for r in read(PA/'Dog/InstalledPaintings.json')}
notes=[]
def plan(target,after,before,group,expected_before=None):
 chain=[{'stage':group,'afterSha256':after,'before':str(before),'beforeSha256':sha(before)}]
 reason=[]
 old=sha(before)
 if expected_before and old!=expected_before:reason.append('Backup hash does not match recorded pre-edit SHA256')
 # Only follow a documented same-target after -> next-before hash link.
 # Do not infer an art rollback from filenames, timestamps or git state.
 if target in earlier and old==earlier[target]['sha256']:
  candidate=WR/'Before'/target
  if candidate.is_file():
   chain.append({'stage':'WorldRenewal-2026-11-01','afterSha256':old,'before':str(candidate),'beforeSha256':sha(candidate)})
   before=candidate;old=sha(before)
  else:reason.append('Known earlier installed hash matches, but no pre-WorldRenewal original exists; retain earliest available original')
 current=sha(ROOT/target)
 status='alreadyoriginal' if current==old and old else 'restore' if current==after and old and not any('does not match' in x for x in reason) else 'conflict'
 if old is None:reason.append('No earlier original PNG available; do not delete functional artwork')
 return {'target':target,'original':str(before),'beforeSha256':old,'expectedAfterSha256':after,'currentSha256':current,'status':status,'scope':group,'hashChain':chain,'notes':reason}

plans=[]
for r in latest:
 target=rel(r['path']);before=WE/'Before'/Path(target).name
 known=installed.get(target,{}).get('oldSHA256') or index.get(target,{}).get('sha256')
 plans.append(plan(target,r['sha256'],before,'ExistingArtMood/WorldEvent',known))
for target,r in palette.items():
 if target.startswith('Assets/Art/World/Exploration/'):
  plans.append(plan(target,r['sha256'],PA/'Props/Before'/target,'PaletteCohesion/Props'))
 elif target in dog:
  plans.append(plan(target,r['sha256'],PA/'Dog/Before'/target,'PaletteCohesion/Dog',dog[target]['beforeSha256']))
assert len({r['target'] for r in plans})==len(plans)
write('Reset-WorldEvent-plan.json',plans)

# Earlier WORLD props only. Room backgrounds and players/monster combat paintings
# are other agents/root scopes; the companion dog two above is the explicit exception.
known={r['target'] for r in plans}
extra=[]
for target,r in earlier.items():
 if target in known or not target.startswith('Assets/Art/World/Exploration/'):continue
 before=WR/'Before'/target
 entry=plan(target,r['sha256'],before,'WorldRenewal/ExistingWorldProps')
 if not before.is_file():entry['classification']='new functional art / no earlier original; keep unapproved, do not delete'
 else:entry['classification']='Previously existing PNG repainted by recorded DD-art stage; no binding/data rollback requested'
 extra.append(entry)
write('Reset-WorldEventEarlier-plan.json',extra)
summary={'primary':{'count':len(plans),'statuses':dict(collections.Counter(r['status'] for r in plans)),'scopes':dict(collections.Counter(r['scope'] for r in plans))},'earlierAdditional':{'count':len(extra),'statuses':dict(collections.Counter(r['status'] for r in extra))},'limits':['Plans only: production PNG, meta, code, data, bindings and geometry were not changed.','No uninstalled generated draft is a restore target.','No world dog Front/Side/Rear is listed in the two authoritative installed manifests inspected here; those three unchanged current-stage PNGs are not assumed repainted.','Earlier originals are selected only where same-target recorded installed SHA equals the next stage pre-edit backup SHA; no history inferred from age.','All previous aesthetic acceptance records are superseded by latest user rejection; their after-hashes are used only for safe provenance.','Room backgrounds and combat monsters/player art remain separate reset scopes.']}
write('Reset-WorldEvent-summary.json',summary)
print(json.dumps(summary,ensure_ascii=True))
