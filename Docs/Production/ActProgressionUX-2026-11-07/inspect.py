import json,re,hashlib,shutil,subprocess
from pathlib import Path
import yaml
root=Path(__file__).resolve().parents[3]; assets=root/'Assets'; out=Path(__file__).parent
def read(p):
    s=p.read_text(encoding='utf-8-sig');s=re.sub(r'^%.*\n','',s,flags=re.M);s=re.sub(r'^--- !u!\d+ &-?\d+.*','---',s,flags=re.M)
    try:return list(yaml.safe_load_all(s))
    except:return []
guids={}
for filename in subprocess.check_output(['rg','--files',str(assets),'-g','*.meta','-g','!Plugins/**','-g','!TextMesh Pro/**']).decode('utf-8').splitlines():
    p=Path(filename)
    m=re.search(r'^guid: (\w+)',p.read_text(encoding='utf-8-sig'),re.M)
    if m:guids[m[1]]=p.with_suffix('')
def path(ref):return str(guids.get((ref or {}).get('guid',''),''))
records=[]
for filename in subprocess.check_output(['rg','--files',str(assets/'Data'),'-g','*.asset']).decode('utf-8').splitlines():
    p=Path(filename)
    for doc in read(p):
        d=(doc or {}).get('MonoBehaviour')
        if not d:continue
        kind=Path(path(d.get('m_Script'))).stem
        records.append((p,kind,d))
events=[]; objects=[]; monsters=[]; relics=[]
for p,kind,d in records:
    base={'path':str(p.relative_to(root)),'name':d.get('displayName',d.get('m_Name')),'id':d.get('id')}
    if kind=='RandomEventData':
        events.append(dict(base,excluded=d.get('excludedFromRandomPool'),encounterKind=d.get('encounterKind'),world=path(d.get('worldObject')),illustration=path(d.get('illustration')),pages=d.get('pages'),options=d.get('options'),narrative=d.get('narrative')))
    if kind=='RoomObjectData':objects.append(dict(base,front=path(d.get('front')),side=path(d.get('side')),rear=path(d.get('rear')),usedFront=path(d.get('usedFront')),usedSide=path(d.get('usedSide')),usedRear=path(d.get('usedRear')),height=d.get('displayHeight')))
    if kind=='MonsterData':monsters.append(dict(base,hp=d.get('maxHp'),attacks=d.get('attacks'),art={k:path(v) for k,v in d.items() if isinstance(v,dict) and 'guid'in v},data=d))
    if kind=='EquipmentData' and d.get('itemKind',0)==0:relics.append(dict(base,description=d.get('description'),abilities=d.get('abilities')))
out.mkdir(exist_ok=True)
for name,rows in [('Events',events),('Objects',objects),('Monsters',monsters),('Relics',relics)]:
    (out/f'{name}.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
baseline={str(p.relative_to(root)):hashlib.sha256(p.read_bytes()).hexdigest() for p,kind,d in records if kind in ('MonsterData','MonsterAttackData','PlayerCombatData','CharacterData','ShopInventorySettings','PerkData') or '/Potions/'in str(p)}
target=out/'Baseline.json'
if not target.exists():target.write_text(json.dumps(baseline,ensure_ascii=False,indent=2),encoding='utf-8')
for p,kind,d in records:
    if kind in ('RandomEventData','EquipmentData','MonsterData','MonsterAttackData','ActGrowthBudget'):
        dest=out/'Before'/p.relative_to(assets)
        if not dest.exists():dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dest)
print(json.dumps({'events':len(events),'activeEvents':sum(not r['excluded'] for r in events),'objects':len(objects),'monsters':len(monsters),'relics':len(relics)},ensure_ascii=False))
for e in events:
    if not e['excluded']:print(e['id'],e['name'],len(e['pages'] or []),[len(p['options'])for p in e['pages']or[]],Path(e['world']).name)
