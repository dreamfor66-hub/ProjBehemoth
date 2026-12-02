import json,hashlib
from pathlib import Path
from PIL import Image,ImageOps,ImageDraw
out=Path(__file__).parent;root=out.parents[2];assets=root/'Assets'
objects=json.loads((out/'Objects.json').read_text(encoding='utf-8'))
plates=out/'ArtInputs';plates.mkdir(exist_ok=True)
plan=[]
for i,obj in enumerate(objects):
    if '비밀벽' in obj['path']:continue
    paths=[]
    for key in ['front','side','rear','usedFront','usedSide','usedRear']:
        p=Path(obj.get(key)or'')
        if p.is_file()and p.suffix.lower()=='.png' and str(p)not in paths:paths.append(str(p))
    if not paths:continue
    plate=Image.new('RGB',(384*len(paths),576),(65,62,59));draw=ImageDraw.Draw(plate)
    for n,p in enumerate(paths):
        im=Image.open(p).convert('RGBA');im.thumbnail((360,520));plate.paste(im,(n*384+(384-im.width)//2,34+(520-im.height)//2),im)
        draw.text((n*384+14,12),str(n+1),(240,230,200))
    platepath=plates/f'{i:02d}-Source.png';plate.save(platepath)
    plan.append(dict(index=i,object=obj['path'],source=str(platepath),paths=paths,columns=len(paths)))
(out/'ArtPlan.json').write_text(json.dumps(plan,ensure_ascii=False,indent=2),encoding='utf-8')
thumbs=Image.new('RGB',(1200,((len(plan)+7)//8)*210),(45,43,40));d=ImageDraw.Draw(thumbs)
for n,row in enumerate(plan):
    im=Image.open(row['paths'][0]).convert('RGBA');im.thumbnail((140,180));x=n%8*150+(150-im.width)//2;y=n//8*210+20;thumbs.paste(im,(x,y),im);d.text((n%8*150+4,n//8*210+2),str(row['index']),(240,230,200))
thumbs.save(out/'ArtInventory.jpg')
users=list((root/'Docs/Production/MonsterDDRedesign-2026-11-06/References/User').glob('*'))
users=[p for p in users if p.suffix.lower()in['.png','.jpg','.webp']]
board=Image.new('RGB',(1500,((len(users)+2)//3)*400),(40,38,35))
for n,p in enumerate(users):
    im=Image.open(p).convert('RGB');im.thumbnail((496,396));board.paste(im,(n%3*500+(500-im.width)//2,n//3*400+(400-im.height)//2))
board.save(plates/'DD-UserNine.jpg')
print(len(plan),'object identity sheets prepared')
