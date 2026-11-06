import json,re,hashlib
from pathlib import Path
import yaml
from PIL import Image,ImageOps,ImageDraw,ImageFont

folder=Path(__file__).resolve().parent
root=folder.parents[3]
assets=root/'Assets'
guid={}
for meta in assets.rglob('*.meta'):
    match=re.search(r'^guid: ([0-9a-f]{32})$',meta.read_text(encoding='utf-8-sig'),re.M)
    if match:guid[match[1]]=meta.with_suffix('')
def load(path):
    t=path.read_text(encoding='utf-8-sig')
    t=re.sub(r'^%.*\n','',t,flags=re.M)
    t=re.sub(r'^--- !u!\d+ &\d+.*$', '---',t,flags=re.M)
    docs=list(yaml.safe_load_all(t))
    return next((next(iter(d.values())) for d in docs if isinstance(d,dict)),{})
content=next(p for p in assets.glob('Data/*GameContent*.asset'))
reachable=set();queue=[content,assets/'Data/Presentation/Data_Exploration_탐험.asset',assets/'Data/Combat/Monsters/Data_Monster_Special_철니미믹.asset']
while queue:
    path=queue.pop()
    if path in reachable or path.suffix!='.asset':continue
    reachable.add(path)
    if 'Data' not in path.parts:continue
    for g in re.findall(r'guid: ([0-9a-f]{32})',path.read_text(encoding='utf-8-sig')):
        target=guid.get(g)
        if target is not None and target.suffix=='.asset' and 'Data' in target.parts:queue.append(target)
def resolve(ref):
    p=guid.get((ref or {}).get('guid'))
    if p is None:return None,None
    if p.suffix=='.png':return p,None
    if p.suffix=='.asset':
        png=p.with_suffix('.png')
        if png.exists():return png,p
    return p,None
entries=[]
for path in sorted(p for p in reachable if p.name.startswith('Data_Monster_')):
    data=load(path);animation=guid.get(data.get('combatAnimation',{}).get('guid'))
    if animation is None:continue
    a=load(animation);roles={}
    for role,ref in {'portrait':data.get('portrait'),**{k:a.get(k) for k in ('idle','ready','attack','dead','stunned','guard','readyLeftToRight','attackLeftToRight')}}.items():
        png,wrapper=resolve(ref)
        if png is not None:
            roles[role]={'png':str(png.relative_to(assets)).replace('\\','/'),'wrapper':str(wrapper.relative_to(assets)).replace('\\','/') if wrapper else None}
    entries.append({'monster':data.get('displayName'), 'data':str(path.relative_to(assets)).replace('\\','/'), 'animation':str(animation.relative_to(assets)).replace('\\','/'), 'roles':roles, 'combatScale':data.get('combatScale'), 'hitBoxes':data.get('hitBoxes')})
(folder/'Inventory.json').write_text(json.dumps(entries,ensure_ascii=False,indent=2),encoding='utf-8')
unique=sorted(set(r['png'] for e in entries for r in e['roles'].values()))
manifest=[]
for p in unique:
    path=assets/p
    im=Image.open(path)
    manifest.append({'path':p,'size':im.size,'mode':im.mode,'sha256':hashlib.sha256(path.read_bytes()).hexdigest()})
(folder/'BeforeManifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',18)
for page in range((len(entries)+14)//15):
    batch=entries[page*15:(page+1)*15];board=Image.new('RGB',(1500,1050),(26,28,30));d=ImageDraw.Draw(board)
    for i,e in enumerate(batch):
        x=(i%5)*300;y=(i//5)*350
        role=e['roles'].get('idle') or e['roles'].get('portrait')
        im=Image.open(assets/role['png']).convert('RGBA');im=ImageOps.contain(im,(284,296),Image.Resampling.LANCZOS)
        board.paste(im,(x+(300-im.width)//2,y+35+(296-im.height)//2),im)
        d.text((x+8,y+6),e['monster'],font=font,fill=(230,226,214))
    board.save(folder/f'Before-Idle-{page+1}.jpg',quality=94)
bound=[]
for e in entries:
    seen=set()
    for role,r in e['roles'].items():
        if r['png'] in seen:continue
        seen.add(r['png']);bound.append((e['monster'],role,r))
for page in range((len(bound)+24)//25):
    board=Image.new('RGB',(1500,1500),(26,28,30));d=ImageDraw.Draw(board)
    for i,(name,role,r) in enumerate(bound[page*25:(page+1)*25]):
        x=i%5*300;y=i//5*300
        im=Image.open(assets/r['png']).convert('RGBA');im=ImageOps.contain(im,(284,255),Image.Resampling.LANCZOS)
        board.paste(im,(x+(300-im.width)//2,y+38+(255-im.height)//2),im)
        d.text((x+6,y+5),name+' '+role,font=font,fill=(230,226,214))
    board.save(folder/f'Before-AllPoses-{page+1}.jpg',quality=94)
print(json.dumps({'activeMonsters':len(entries),'roleBindings':sum(len(e['roles']) for e in entries),'uniquePng':len(unique),'nativeWrapperBindings':sum(r['wrapper'] is not None for e in entries for r in e['roles'].values()),'names':[e['monster'] for e in entries]},ensure_ascii=False))
