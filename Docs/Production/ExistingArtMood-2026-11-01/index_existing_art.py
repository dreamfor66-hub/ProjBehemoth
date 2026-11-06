"""Read-only serialized production dependency inventory; no art editing."""
from pathlib import Path
import re,json,hashlib,subprocess,collections
from PIL import Image,ImageOps,ImageDraw,ImageFont
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[2]
ASSETS=ROOT/'Assets'
guids={}
for rel in subprocess.check_output(['rg','--files','-g','*.meta'],cwd=ASSETS,text=True,encoding='utf-8').splitlines():
    meta=ASSETS/rel
    match=re.search(r'^guid: ([0-9a-f]{32})',meta.read_text(encoding='utf-8-sig',errors='replace')[:400],re.M)
    if match:guids[match[1]]=meta.with_suffix('')
def relative(path):return path.relative_to(ROOT).as_posix()
roots=[ASSETS/'Scenes/MainGameScene.unity',ASSETS/'Scenes/OutGameScene.unity']
# These are the only production Resources.Load data roots in Scripts, not old trials.
roots += [p for p in ASSETS.rglob('*.asset') if p.name in ('CombatStatusCatalog.asset','BehemothKr.asset') and 'Resources' in p.parts]
queue=collections.deque(roots);seen=set();incoming=collections.defaultdict(set);missing=set()
yaml_extensions={'.unity','.prefab','.asset','.mat','.controller','.overrideController','.playable'}
while queue:
    path=queue.popleft()
    if path in seen:continue
    seen.add(path)
    if not path.exists():continue
    if path.suffix.lower() not in yaml_extensions:continue
    data=path.read_text(encoding='utf-8-sig',errors='replace')
    for guid in set(re.findall(r'guid:\s*([0-9a-f]{32})',data)):
        target=guids.get(guid)
        if target is None:
            if not guid.startswith('0000000000000000'):missing.add(guid)
            continue
        incoming[target].add(path)
        if target not in seen:queue.append(target)
    # Native Sprite wrappers must be backed by their independently editable PNG.
    sibling=path.with_suffix('.png')
    if path.suffix=='.asset' and sibling.exists() and 'Sprite:' in data:
        incoming[sibling].add(path);queue.append(sibling)
paths=sorted(p for p in seen if p.suffix.lower() in {'.png','.jpg','.jpeg','.webp'} and p.is_relative_to(ASSETS/'Art'))
def category(path):
    name=relative(path)
    if '/References/' in name:return 'ReferenceOrLegacyReachability'
    if '/Monsters/' in name or '/NativeMonsterFrames/' in name:return 'Monsters'
    if any(s in name for s in ['/Heroes/','T_UI_CharacterSelection_','T_UI_CharacterButton_']):return 'Players'
    if '/World/Exploration/' in name or '/UI/Events/' in name or '/Combat/Lore01/' in name:return 'WorldEvent'
    if '/World/Angular/' in name:return 'Background'
    return 'UIOther'
rows=[]
for path in paths:
    im=Image.open(path)
    rows.append({'path':relative(path),'category':category(path),'canvas':list(im.size),'mode':im.mode,
                 'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),
                 'consumers':[relative(c) for c in sorted(incoming[path])],
                 'status':'REQUIRES_VISUAL_REVIEW'})
report={'roots':[relative(p) for p in roots],'serializedReachableCount':len(seen),'imageCount':len(rows),
        'limits':'Conservative serialized reachability includes inactive scene UI and debug catalogs; identify these before claiming a visible art defect. Reference originals are never production edit targets.',
        'unresolvedGuids':sorted(missing),'files':rows}
(HERE/'ExistingArtIndex.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',13)
for group in sorted(set(r['category'] for r in rows)):
    entries=[r for r in rows if r['category']==group]
    for start in range(0,len(entries),30):
        page=entries[start:start+30];board=Image.new('RGB',(1500,((len(page)+4)//5)*230),(24,25,26));draw=ImageDraw.Draw(board)
        for i,row in enumerate(page):
            x=i%5*300;y=i//5*230
            art=Image.open(ROOT/row['path']).convert('RGBA')
            if art.getbbox():art=art.crop(art.getbbox())
            art.thumbnail((290,187));board.paste(art,(x+(300-art.width)//2,y+4+(187-art.height)//2),art)
            label=Path(row['path']).stem
            draw.text((x+5,y+193),label[:33],font=font,fill=(216,213,202))
            draw.text((x+5,y+211),str(start+i+1)+'  '+str(row['canvas']),font=font,fill=(150,150,150))
        board.save(HERE/(group+'-Before-'+str(start//30+1)+'.jpg'),quality=94)
print(json.dumps({'reachableImages':len(rows),'categories':dict(collections.Counter(r['category'] for r in rows)),'unresolvedGuids':len(missing)},ensure_ascii=False))
