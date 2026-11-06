"""Install individually reviewed paintings. Mechanical uniform canvas fit and exact old portrait crop only."""
from pathlib import Path
from PIL import Image, ImageOps, ImageDraw, ImageFont
import json, hashlib, os, shutil

F = Path(__file__).resolve().parent
ROOT = F.parents[4]
ASSETS = ROOT / 'Assets'
MONSTERS = F.parent
actors = json.loads((MONSTERS / 'Delegate-B2B3.json').read_text('utf-8'))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()

portrait_boxes = {
    '쌍각 파수꾼': (274,86,904,716), '결정 성게': (337,337,942,942),
    '깃바늘 정령': (475,237,1042,804), '엄니 순례자': (337,111,967,741),
    '장막 예언자': (475,61,955,541), '일식의 키메라': (350,212,1005,867),
    '해 우상': (350,274,992,917), '핏빛 백작': (475,24,904,453),
    '뱀 수문장': (387,11,917,541), '왕관 거신': (412,11,879,478)
}

# These resources contain geometry, hitboxes, weak-point placement and tuning. Never change them.
protected_path = F / 'Protected.json'
if not protected_path.exists():
    protected = {}
    for actor in actors:
        paths = [ASSETS/actor['data'], ASSETS/actor['animation']]
        for role in actor['roles'].values():
            png = ASSETS/role['png']; paths += [png.with_suffix('.png.meta'), ASSETS/role['wrapper'], (ASSETS/role['wrapper']).with_suffix('.asset.meta')]
        for path in paths:
            if path.exists(): protected[str(path.relative_to(ROOT)).replace('\\','/')] = sha(path)
    protected_path.write_text(json.dumps(protected,ensure_ascii=False,indent=2)+'\n','utf-8')
protected = json.loads(protected_path.read_text('utf-8'))
for path, digest in protected.items(): assert sha(ROOT/path)==digest, path

selected = json.loads((F/'Selected.json').read_text('utf-8'))
records = []
for item in selected:
    target = ASSETS/item['target']; old_path = MONSTERS/'Before'/'Assets'/item['target']
    old = Image.open(old_path).convert('RGBA'); source = Image.open(item['source']).convert('RGBA')
    assert source.getchannel('A').getextrema()==(0,255), item['id']
    fitted = ImageOps.contain(source,old.size,Image.Resampling.LANCZOS)
    offset = ((old.width-fitted.width)//2,(old.height-fitted.height)//2)
    result = Image.new('RGBA',old.size,(0,0,0,0)); result.alpha_composite(fitted,offset)
    ready = F/'Ready'/item['target']; ready.parent.mkdir(parents=True,exist_ok=True); result.save(ready)
    record = {**item,'ready':str(ready),'beforeSHA256':sha(old_path),'sourceCanvas':source.size,'productionCanvas':old.size,'uniformFitCanvas':fitted.size,'offset':offset,'sha256':sha(ready),'sourceAlphaBounds':source.getchannel('A').getbbox(),'beforeAlphaBounds':old.getchannel('A').getbbox(),'afterAlphaBounds':result.getchannel('A').getbbox(),'method':'Uniform whole-canvas contain and center only. No paint, color edit, silhouette masking, anisotropic scaling, pivot or data changes.'}
    records.append(record)
    if item['state']=='idle':
        actor = next(a for a in actors if a['monster']==item['monster']); rel = actor['roles']['portrait']['png']; previous = MONSTERS/'Before'/'Assets'/rel
        old_portrait = Image.open(previous).convert('RGBA'); box = portrait_boxes[item['monster']]
        assert old.crop(box).tobytes()==old_portrait.tobytes(), (item['monster'],'portrait was not exact original Idle crop')
        portrait = result.crop(box); assert portrait.size==old_portrait.size
        out = F/'Ready'/rel;out.parent.mkdir(parents=True,exist_ok=True);portrait.save(out)
        records.append({'id':item['monster'].replace(' ','')+'-portrait','monster':item['monster'],'state':'portrait','target':rel,'source':str(ready),'ready':str(out),'productionCanvas':old_portrait.size,'beforeSHA256':sha(previous),'sha256':sha(out),'crop':box,'method':'Same exact crop coordinates as the before Portrait, proven pixel-identical to the original Idle crop. New editable standalone PNG, no painted changes.'})

for item in records:
    target = (ASSETS/item['target']).resolve(); assert target.is_relative_to(ASSETS.resolve())
    if sha(target)==item['sha256']: continue
    temporary = F/'InstallPayload.tmp';shutil.copyfile(item['ready'],temporary);os.replace(temporary,target)
for path,digest in protected.items():assert sha(ROOT/path)==digest,path
(F/'Installation.json').write_text(json.dumps(records,ensure_ascii=False,indent=2)+'\n','utf-8')
(MONSTERS/'DelegateMonsterAssetFiles.json').write_text(json.dumps([str(ASSETS/r['target']) for r in records],ensure_ascii=False,indent=2)+'\n','utf-8')

font = ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',17)
for monster in dict.fromkeys(r['monster'] for r in records):
    rows = [r for r in records if r['monster']==monster]; board = Image.new('RGB',(290*len(rows),625),(24,27,27)); draw = ImageDraw.Draw(board)
    for i,r in enumerate(rows):
        draw.text((i*290+6,4),monster+' '+r['state'],font=font,fill='white')
        for row,path in enumerate([MONSTERS/'Before'/'Assets'/r['target'],Path(r['ready'])]):
            im=Image.open(path).convert('RGBA'); im=ImageOps.contain(im,(278,278),Image.Resampling.LANCZOS);board.paste(im,(i*290+(290-im.width)//2,30+row*295+(278-im.height)//2),im)
    board.save(F/(monster.replace(' ','')+'-BeforeAfter.jpg'),quality=96)
print('Installed reviewed independent PNGs:',len(records),'; protected resources unchanged:',len(protected))
