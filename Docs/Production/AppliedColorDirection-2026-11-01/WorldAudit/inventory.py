"""Read-only production inventory; backup and QA boards only. Never paints/installs assets."""
from pathlib import Path
from collections import defaultdict, deque
from PIL import Image, ImageDraw, ImageFont
import re, json, hashlib, shutil, math
import numpy as np

O=Path(__file__).resolve().parent
R=O.parents[3]
A=R/'Assets'
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
small=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',13)
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
rel=lambda p:Path(p).relative_to(R).as_posix()
guid_to_path={}
path_to_guid={}
for p in A.rglob('*.meta'):
    m=re.search(r'^guid: ([0-9a-f]{32})',p.read_text(encoding='utf-8-sig',errors='replace'),re.M)
    if m:
        v=Path(str(p)[:-5]);guid_to_path[m.group(1)]=v;path_to_guid[v]=m.group(1)
texts={}
refs={}
incoming=defaultdict(list)
for p in A.rglob('*'):
    if not p.is_file() or p.suffix not in {'.asset','.prefab','.unity','.mat','.controller','.overrideController'}:continue
    try:txt=p.read_text(encoding='utf-8-sig')
    except (UnicodeDecodeError,OSError):continue
    if not txt.startswith('%YAML'):continue
    texts[p]=txt
    refs[p]=set(re.findall(r'guid: ([0-9a-f]{32})',txt))
    for line_number,line in enumerate(txt.splitlines(),1):
        for g in re.findall(r'guid: ([0-9a-f]{32})',line):
            if g in guid_to_path:incoming[guid_to_path[g]].append({'asset':rel(p),'line':line_number,'field':line.strip()[:200]})
roots=[A/'Scenes/MainGameScene.unity',A/'Scenes/OutGameScene.unity']
reachable=set();q=deque(roots)
while q:
    p=q.popleft()
    if p in reachable:continue
    reachable.add(p)
    q.extend(guid_to_path[g] for g in refs.get(p,[]) if g in guid_to_path)

def pngs(p,seen=None):
    if p is None:return set()
    if p.suffix.lower()=='.png':return {p}
    seen=set() if seen is None else seen
    if p in seen:return set()
    seen.add(p)
    if p.suffix not in {'.asset','.prefab'}:return set()
    out=set()
    for g in refs.get(p,[]):
        t=guid_to_path.get(g)
        if t is not None:out |= pngs(t,seen)
    return out

roles=('front','side','rear','usedFront','usedSide','usedRear')
objects=[]
png_roles=defaultdict(list)
for p in sorted((A/'Data/Presentation/Exploration').glob('Data_RoomObject_*.asset')):
    txt=texts.get(p,'');row={'asset':rel(p),'reachableFromSceneRoots':p in reachable,'consumers':incoming[p],'images':[]}
    for k in ('displayHeight','wallMounted','fitsDoorway','includesDoorframe','roomInterior','wallSuspended'):
        m=re.search(r'^  '+k+r': (.+)$',txt,re.M);row[k]=m.group(1) if m else None
    for role in roles:
        m=re.search(r'^  '+role+r': \{([^}]+)\}',txt,re.M)
        if not m:continue
        gm=re.search(r'guid: ([0-9a-f]{32})',m.group(1));sp=guid_to_path.get(gm.group(1)) if gm else None
        source=sorted(pngs(sp))
        for pic in source:
            role_entry={'asset':rel(p),'role':role,'displayHeight':row['displayHeight'],'reachableFromSceneRoots':p in reachable}
            png_roles[pic].append(role_entry)
        row['images'].append({'role':role,'spriteAsset':rel(sp) if sp else None,'pngs':[rel(s) for s in source]})
    objects.append(row)

world_folder=A/'Art/World/Exploration'
folder_pngs=set(world_folder.glob('*.png'))
world_pngs={p for p in folder_pngs if not p.name.startswith('T_UI_Room_')}
popup_roles=defaultdict(list)
event_data=sorted((A/'Data/Dungeon/Events').glob('*.asset'))+sorted((A/'Data/Dungeon/NpcApproaches').glob('*.asset'))
for p in event_data:
    txt=texts.get(p,'')
    for ln,line in enumerate(txt.splitlines(),1):
        if not re.search(r'^\s+illustration:',line):continue
        gm=re.search(r'guid: ([0-9a-f]{32})',line)
        if not gm:continue
        sp=guid_to_path.get(gm.group(1))
        for pic in pngs(sp):popup_roles[pic].append({'asset':rel(p),'line':ln,'spriteAsset':rel(sp),'reachableFromSceneRoots':p in reachable})
for p in roots:
    for ln,line in enumerate(texts.get(p,'').splitlines(),1):
        fieldmatch=re.search(r'^\s+(campIllustration|goldEventSprite|fountainEventSprite|goddessEventSprite|merchantEventSprite):',line)
        if not fieldmatch:continue
        gm=re.search(r'guid: ([0-9a-f]{32})',line)
        sp=guid_to_path.get(gm.group(1)) if gm else None
        for pic in pngs(sp):popup_roles[pic].append({'asset':rel(p),'line':ln,'spriteAsset':rel(sp),'role':fieldmatch.group(1),'reachableFromSceneRoots':True})

companion_data=sorted((A/'Data/Characters/Companions').glob('*.asset'))
companion_pngs=set()
for p in companion_data:companion_pngs |= pngs(p)
explicit=set((A/'Art/Combat/Lore01').glob('*후드행상변이*.png'))
explicit|=set((A/'Art/Characters/Companions').glob('*.png'))
explicit|=set((A/'Art/UI/Icons').glob('*회수견*.png'))
allpics=world_pngs | set(popup_roles) | companion_pngs | explicit
entries=[]
previous=json.loads((O/'Inventory.json').read_text(encoding='utf-8')) if (O/'Inventory.json').exists() else {}
previous_indices={R/e['png']:e['index'] for e in previous.get('entries',[])}
for n,p in enumerate(sorted(allpics,key=lambda p:(previous_indices.get(p,1000000),str(p))),1):
    im=Image.open(p).convert('RGBA');ar=np.asarray(im);mask=ar[...,3]>=180
    rgb=ar[...,:3]/255.;lin=np.where(rgb<=.04045,rgb/12.92,((rgb+.055)/1.055)**2.4);y=lin@np.array([.2126,.7152,.0722])
    values=y[mask & (ar[...,:3].max(axis=2)>25)]
    b=im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox()
    dst=O/'Before'/rel(p);dst.parent.mkdir(parents=True,exist_ok=True)
    if not dst.exists():shutil.copy2(p,dst)
    meta=Path(str(p)+'.meta');bm=Path(str(dst)+'.meta')
    if meta.exists() and not bm.exists():shutil.copy2(meta,bm)
    entries.append({'index':n,'png':rel(p),'guid':path_to_guid.get(p),'size':im.size,'alpha180Box':b,
        'currentSha256':sha(p),'metaSha256':sha(meta) if meta.exists() else None,
        'reachableFromSceneRoots':p in reachable,'inWorldExploration':p in world_pngs,
        'roomObjectRoles':png_roles.get(p,[]),'popupRoles':popup_roles.get(p,[]),'directConsumers':incoming.get(p,[]),
        'nonblackOpaqueMedianY':float(np.median(values)) if len(values) else None,'opaqueP90Y':float(np.percentile(y[mask],90)) if mask.any() else None,
        'categories':(['world'] if p in world_pngs else [])+(['popup'] if p in popup_roles else [])+(['companion'] if p in companion_pngs else [])+(['related-merchant-or-dog'] if p in explicit else [])})
(O/'Inventory.json').write_text(json.dumps({'roots':[rel(p) for p in roots],'roomObjectAssets':objects,'entries':entries,'counts':{
    'worldFolderPngs':len(folder_pngs),'worldNonRoomPngs':len(world_pngs),'roomObjectData':len(objects),'sceneReachableRoomObjectData':sum(e['reachableFromSceneRoots'] for e in objects),
    'roomObjectPngs':len(png_roles),'roomObjectPngsOutsideNonRoomAudit':[rel(p) for p in sorted(set(png_roles)-allpics)],'uniquePopupPngs':len(popup_roles),'uniqueCompanionPngs':len(companion_pngs),'auditUniquePngs':len(entries),'sceneReachableAuditPngs':sum(e['reachableFromSceneRoots'] for e in entries)}},ensure_ascii=False,indent=2),encoding='utf-8')

review=O/'Review';review.mkdir(exist_ok=True)
for start in range(0,len(entries),12):
    group=entries[start:start+12];board=Image.new('RGB',(1920,1260),(22,23,24));d=ImageDraw.Draw(board)
    for k,e in enumerate(group):
        im=Image.open(R/e['png']).convert('RGBA');b=e['alpha180Box'];pic=im.crop(b) if b else im
        pic.thumbnail((456,350),Image.Resampling.LANCZOS)
        x=(k%4)*480;y=(k//4)*420
        board.paste(pic,(x+(480-pic.width)//2,y+55+(350-pic.height)//2),pic)
        title=f"{e['index']:03d} {Path(e['png']).stem}"
        for j in range(0,len(title),37):d.text((x+8,y+3+(j//37)*21),title[j:j+37],font=small,fill=(230,230,230))
        d.text((x+8,y+402),('SCENE ROOT ' if e['reachableFromSceneRoots'] else 'not scene-root reachable ')+str(e['size']),font=small,fill=(175,175,175))
    board.save(review/f'Source-{start//12+1:02d}.jpg',quality=95)
print(json.dumps({'counts':json.loads((O/'Inventory.json').read_text(encoding='utf-8'))['counts'],'sourceBoards':math.ceil(len(entries)/12)}))
