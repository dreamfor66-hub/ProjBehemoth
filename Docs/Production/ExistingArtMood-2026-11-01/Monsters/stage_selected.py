"""Mechanical canvas fitting and independent portrait crops only; no paint/color edits."""
import json,hashlib,shutil,sys,os,time
from pathlib import Path
from PIL import Image,ImageOps,ImageDraw,ImageFont
folder=Path(__file__).resolve().parent;root=folder.parents[3];assets=root/'Assets'
selected=json.loads((folder/'Selected.json').read_text(encoding='utf-8'))
inventory=json.loads((folder/'Inventory.json').read_text(encoding='utf-8'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def backup(p):
 target=folder/'Before'/p.relative_to(root);target.parent.mkdir(parents=True,exist_ok=True)
 if not target.exists():shutil.copy2(p,target)
 return target
records=[];protected={}
for item in selected:
 target=assets/item['target'];before=backup(target)
 for p in (target.with_suffix('.png.meta'),target.with_suffix('.asset'),target.with_suffix('.asset.meta')):
  if p.exists():backup(p);protected[str(p.relative_to(assets))]=sha(p)
 old=Image.open(before).convert('RGBA');source=Image.open(item['source']).convert('RGBA')
 assert source.getchannel('A').getextrema()==(0,255),item
 result=Image.new('RGBA',old.size,(0,0,0,0))
 if item.get('fitOriginalInkBounds'):
  # Static framing only: tiny old puppet PNGs carry significant source padding.
  oldBox=old.getchannel('A').point(lambda a:255 if a>128 else 0).getbbox()
  newBox=source.getchannel('A').point(lambda a:255 if a>128 else 0).getbbox()
  fitted=ImageOps.contain(source.crop(newBox),(oldBox[2]-oldBox[0],oldBox[3]-oldBox[1]),Image.Resampling.LANCZOS)
  offset=((oldBox[0]+oldBox[2]-fitted.width)//2,oldBox[3]-fitted.height)
 else:
  fitted=ImageOps.contain(source,old.size,Image.Resampling.LANCZOS)
  offset=((old.width-fitted.width)//2,(old.height-fitted.height)//2)
 result.alpha_composite(fitted,offset)
 ready=folder/'Ready'/item['target'];ready.parent.mkdir(parents=True,exist_ok=True);result.save(ready)
 records.append({**item,'ready':str(ready),'originalCanvas':old.size,'sourceCanvas':source.size,'fittedCanvas':fitted.size,'offset':offset,'sha256':sha(ready)})
 # Source-identical old Idle/Dead files retain that preexisting appearance reuse.
 if item['state']=='idle':
  actor=next(e for e in inventory if e['monster']==item['monster'])
  dead=actor['roles'].get('dead',{}).get('png')
  if dead and dead!=item['target'] and not any(s['target']==dead for s in selected):
   p=assets/dead;im=Image.open(backup(p)).convert('RGBA')
   if im.size==old.size and im.tobytes()==old.tobytes():
    backup(p)
    for q in (p.with_suffix('.png.meta'),p.with_suffix('.asset'),p.with_suffix('.asset.meta')):
     if q.exists():backup(q);protected[str(q.relative_to(assets))]=sha(q)
    out=folder/'Ready'/dead;out.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ready,out)
    records.append({**item,'state':'dead','target':dead,'ready':str(out),'originalCanvas':old.size,'sha256':sha(out),'derivation':'Original Idle and separate Dead PNG were byte-identical RGBA; identical appearance reuse preserved.'})
 # Preserve independent editable portrait painting, mechanically cropped from new identity.
 if item['state']=='idle':
  actor=next(e for e in inventory if e['monster']==item['monster']);p=assets/actor['roles']['portrait']['png']
  if p==target:continue
  oldPortrait=Image.open(backup(p));crop={'미궁 스핑크스':(.345,.13,.64,.72),'겨울의 일각수':(.09,.00,.86,.62),'해골 전사':(.29,.13,.96,.80),'경종 사냥개':(.18,.12,.73,.68),'거미':(.22,.30,.79,.87),'쌍두 문지기':(.22,.02,.83,.63),'폭풍의 대붕':(.30,.00,.99,.70),'거울나방':(.23,.12,.74,.77),'재 가고일':(.38,.19,.90,.79),'가시등 시련수':(.43,.26,.98,.86),'경량 훈련 인형':(.34,.06,.68,.44),'수정 등딱지':(.20,.26,.83,.90)}.get(item['monster'])
  if crop:
   for q in (p.with_suffix('.png.meta'),p.with_suffix('.asset'),p.with_suffix('.asset.meta')):
    if q.exists():backup(q);protected[str(q.relative_to(assets))]=sha(q)
   box=tuple(round(v*(result.width if i%2==0 else result.height)) for i,v in enumerate(crop));out=folder/'Ready'/p.relative_to(assets);out.parent.mkdir(parents=True,exist_ok=True)
   ImageOps.fit(result.crop(box),oldPortrait.size,Image.Resampling.LANCZOS).save(out)
   records.append({'monster':item['monster'],'state':'portrait','source':str(ready),'target':str(p.relative_to(assets)).replace('\\','/'),'ready':str(out),'originalCanvas':oldPortrait.size,'crop':box,'sha256':sha(out),'derivation':'Independent editable portrait crop from new Idle, no paint/color alteration.'})
# Existing three difficulty puppet assets are the same authored image per pose.
# Synchronize ONLY exact original RGBA matches; never invent cross-pose reuse.
for r in list(records):
 if r['monster']!='경량 훈련 인형':continue
 for actor in inventory:
  if actor['monster'] not in ('균형 훈련 인형','중량 훈련 인형'):continue
  target=assets/actor['roles'][r['state']]['png'];old=Image.open(backup(target)).convert('RGBA')
  original=Image.open(folder/'Before'/'Assets'/r['target']).convert('RGBA')
  assert old.size==original.size and old.tobytes()==original.tobytes(),str(target)
  for q in (target.with_suffix('.png.meta'),target.with_suffix('.asset'),target.with_suffix('.asset.meta')):
   if q.exists():backup(q);protected[str(q.relative_to(assets))]=sha(q)
  out=folder/'Ready'/target.relative_to(assets);out.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(r['ready'],out)
  records.append({**r,'monster':actor['monster'],'target':str(target.relative_to(assets)).replace('\\','/'),'ready':str(out),'sha256':sha(out),'derivation':'Same-pose original RGBA identical across the three difficulty puppet assets; separate editable PNG/GUID preserved.'})
if '--install' in sys.argv:
 for r in records:
  target=(assets/r['target']).resolve();assert target.is_relative_to(assets.resolve())
  if sha(target)==r['sha256']:continue
  temporary=folder/'InstallPayload.tmp';shutil.copyfile(r['ready'],temporary)
  for attempt in range(5):
   try:os.replace(temporary,target);break
   except OSError:
    if attempt==4:raise
    time.sleep(.5)
 for p,h in protected.items():assert sha(assets/p)==h,p
 (folder/'Installation.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
 (folder/'MonsterAssetFiles.json').write_text(json.dumps([str(assets/r['target']) for r in records],ensure_ascii=False,indent=2),encoding='utf-8')
 (folder/'PreservedGeometry.json').write_text(json.dumps(protected,ensure_ascii=False,indent=2),encoding='utf-8')
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',18)
for name in dict.fromkeys(r['monster'] for r in records):
 rows=[r for r in records if r['monster']==name];board=Image.new('RGB',(300*len(rows),650),(28,30,29));d=ImageDraw.Draw(board)
 for i,r in enumerate(rows):
  d.text((i*300+7,5),name+' '+r['state'],font=font,fill='white')
  for row,p in enumerate([folder/'Before'/'Assets'/r['target'],Path(r['ready'])]):
   im=Image.open(p).convert('RGBA');im=ImageOps.contain(im,(286,278),Image.Resampling.LANCZOS);board.paste(im,(i*300+(300-im.width)//2,38+row*305+(278-im.height)//2),im)
 board.save(folder/(name.replace(' ','')+'-BeforeAfter.jpg'),quality=95)
(folder/'ReadyManifest.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
print('Staged',len(records),'independent PNG files; installed=', '--install' in sys.argv)
