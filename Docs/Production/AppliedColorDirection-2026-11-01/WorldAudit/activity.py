"""Separate eligible gameplay paths from serialized references/debug/catalog reachability."""
from pathlib import Path
from collections import deque,Counter
import json,re

O=Path(__file__).resolve().parent;R=O.parents[3];A=R/'Assets'
j=json.loads((O/'Inventory.json').read_text(encoding='utf-8'))
meta={}
for p in A.rglob('*.meta'):
    m=re.search(r'^guid: ([a-f0-9]{32})',p.read_text(encoding='utf-8-sig',errors='replace'),re.M)
    if m:meta[m.group(1)]=Path(str(p)[:-5])
def read(p):return p.read_text(encoding='utf-8-sig',errors='replace')
def refs(p):return {meta[g] for g in re.findall(r'guid: ([a-f0-9]{32})',read(p)) if g in meta}
objects={R/e['asset'] for e in j['roomObjectAssets']}
events=sorted((A/'Data/Dungeon/Events').glob('*.asset'))
eligible=[p for p in events if not re.search(r'^  excludedFromRandomPool: 1$',read(p),re.M)]
excluded=[p for p in events if p not in eligible]
settings=list((A/'Data/Presentation').glob('Data_Exploration_*.asset'))
active_objects=set()
reasons={}
for seed in settings+eligible:
    for p in refs(seed)&objects:
        active_objects.add(p);reasons.setdefault(p,[]).append(seed.relative_to(R).as_posix())
q=deque(active_objects)
while q:
    p=q.popleft()
    for dest in refs(p)&objects:
        if dest not in active_objects:
            active_objects.add(dest);q.append(dest)
        reasons.setdefault(dest,[]).append(p.relative_to(R).as_posix())
for e in j['roomObjectAssets']:
    e['eligibleGameplayPath']=R/e['asset'] in active_objects
    e['eligibleGameplayConsumers']=reasons.get(R/e['asset'],[])
eventinfo={str(p.relative_to(R).as_posix()):{'excludedFromRandomPool':p in excluded,'eligibleRandomPool':p in eligible} for p in events}
out=[]
for e in j['entries']:
    paths=[]
    for role in e['roomObjectRoles']:
        if R/role['asset'] in active_objects:paths.append({'kind':'active-room-object','asset':role['asset'],'role':role['role']})
    for role in e['popupRoles']:
        if role.get('role') in {'campIllustration','goldEventSprite','fountainEventSprite','goddessEventSprite','merchantEventSprite'}:
            paths.append({'kind':'active-scene-popup-field','asset':role['asset'],'role':role.get('role')})
        elif eventinfo.get(role['asset'],{}).get('eligibleRandomPool'):
            paths.append({'kind':'eligible-event-popup','asset':role['asset']})
        elif '/NpcApproaches/' in role['asset']:
            paths.append({'kind':'active-npc-approach-popup','asset':role['asset']})
    if e['index'] in [2,3,4,5,13]:paths.append({'kind':'root-runtime-confirmed-companion','asset':'Assets/Data/Characters/Companions/Data_Companion_회수견.asset'})
    if e['index'] in [6,7,8,9]:paths.append({'kind':'active-merchant-approach-combat','asset':'Assets/Data/Dungeon/NpcApproaches/Data_NpcApproach_행상.asset'})
    status='eligible-gameplay-path' if paths else 'serialized-reference-only' if e['reachableFromSceneRoots'] else 'no-scene-root-path'
    if e['index'] in list(range(73,79)) and paths:status='active-content-hidden-in-navigation'
    out.append({'index':e['index'],'png':e['png'],'status':status,'paths':paths,'sceneRootReferenced':e['reachableFromSceneRoots']})
result={'note':'Eligible random pool from RandomEventSystem.cs filter; current content count matches 18 eligible events. Data/Debug serialized references alone are not active gameplay proof. Root actual core14 and companion screenshots give additional runtime evidence. Excluded events were not followed into new production without a known call path.','counts':dict(Counter(e['status'] for e in out)),'eligibleEvents':[p.relative_to(R).as_posix() for p in eligible],'excludedEvents':[p.relative_to(R).as_posix() for p in excluded],'activeRoomObjectCount':len(active_objects),'roomObjectActivity':j['roomObjectAssets'],'entries':out,'campProof':{'active':True,'sceneField':'Assets/Scenes/MainGameScene.unity:71486','painting':'Assets/Art/Environments/AdventurerCamp.png','presentation':'Assets/Data/Presentation/Angular/WorldArtwork.asset arcade:1','callPaths':['Assets/Scripts/UI/GameFlowController.cs:160 Camp room calls ShowCamp','Assets/Scripts/UI/ExplorationPresentation.cs:123 clicking camp calls ShowCamp','Assets/Scripts/UI/CampPresentation.cs:7 CampArt returns campIllustration when arcade presentation is active','Assets/Scripts/UI/CampPresentation.cs:21 active camp choice modal passes CampArt'],'excludedEventSystem':'Not a RandomEventData; excludedFromRandomPool does not gate this facility.'}}
(O/'Activity.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
p=O/'PopupMismatch.json';mismatches=json.loads(p.read_text(encoding='utf-8'))
for e in mismatches:e.update(eventinfo.get(e['asset'],{}));e['productionDisposition']='Retired stale binding only. No known active gameplay call path; do not produce replacement art.'
p.write_text(json.dumps(mismatches,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'activeObjects':len(active_objects),'eligibleEvents':len(eligible),'excludedEvents':len(excluded),'pngActivity':result['counts'],'campActive':True}))
