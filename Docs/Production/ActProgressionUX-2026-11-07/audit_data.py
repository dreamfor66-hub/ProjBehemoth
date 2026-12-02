import json,re,hashlib,subprocess
from pathlib import Path
import yaml
p=Path(__file__).parent;root=p.parents[2];assets=root/'Assets'
def read(path):
    text=path.read_text(encoding='utf-8-sig');text=re.sub(r'^%.*\n','',text,flags=re.M);text=re.sub(r'^--- !u!\d+ &-?\d+.*','---',text,flags=re.M)
    return next((d['MonoBehaviour'] for d in yaml.safe_load_all(text) if d and 'MonoBehaviour' in d),{})
baseline=json.loads((p/'Baseline.json').read_text(encoding='utf-8'));checks=[]
def check(condition,label):checks.append((bool(condition),label))
paths=[Path(f) for f in subprocess.check_output(['rg','--files',str(assets/'Data'),'-g','*.asset']).decode('utf-8').splitlines()]
guid={re.search(r'guid: (\w+)',Path(str(path)+'.meta').read_text(encoding='utf-8-sig')).group(1):path for path in paths if Path(str(path)+'.meta').exists()}
for relative,sha in baseline.items():
    if 'Data_Character_' in relative or 'Perks' in relative or 'ShopInventory' in relative or 'Data_Player' in relative:
        path=root/relative;check(hashlib.sha256(path.read_bytes()).hexdigest()==sha,'preserved '+relative)
numeric=['maxHp','normalAttackInterval','chargeInterval','stunDuration','stunDamageMultiplier','experienceReward','goldReward','combatScale','hitBoxes']
for before in (p/'Before/Data/Combat/Monsters').glob('*_B1_*.asset'):
    after=assets/'Data/Combat/Monsters'/before.name;a,b=read(before),read(after)
    check(all(a.get(k)==b.get(k) for k in numeric),'B1 authored tuning '+before.name)
    for attack in b.get('attacks',[]):
        path=guid.get(attack.get('guid'));prior=p/'Before'/path.relative_to(assets) if path else None
        if path and prior.exists():
            old,new=read(prior),read(path)
            check(all(old.get(k)==new.get(k) for k in ['hit','windupDuration','recoveryDuration','guardable','chargeTimeLimit','chargeWeakPoints','combatMechanics','chargeSummonMechanics']),'B1 attack '+path.name)
for before in (p/'Before/Data').rglob('*.asset'):
    after=assets/before.relative_to(p/'Before')
    if not after.exists():continue
    old,new=read(before),read(after)
    if 'price' in old:check(old['price']==new.get('price'),'item price '+after.name)
events=[]
for path in paths:
    if not path.name.startswith('Data_Event_'):continue
    data=read(path)
    if data.get('excludedFromRandomPool',True):continue
    pages=data.get('pages',[]);options=data.get('options',[]) if not pages else [o for page in pages for o in page['options']]
    for page in pages:
        for choice in page['options']:
            check(choice.get('nextPage',-1)<len(pages),'valid event route '+str(data.get('id')))
    events.append({'id':data.get('id'),'stages':len(pages),'maxChoices':max([len(page['options']) for page in pages]or[len(options)]),'lethalRoutes':sum(o.get('hostility')==1 for o in options)})
(p/'EventAudit-Final.json').write_text(json.dumps(events,ensure_ascii=False,indent=2),encoding='utf-8')
report={'checks':len(checks),'failures':[label for ok,label in checks if not ok],'activeEvents':len(events),'events':events}
(p/'PreservationAudit.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k!='events'},ensure_ascii=False))
