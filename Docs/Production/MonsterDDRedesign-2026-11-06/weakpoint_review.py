"""Read-only QA contact sheets of installed Ready PNGs and authored weakpoints.
No production artwork is edited. Optional authored pixel placements update positions only."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,re,hashlib,sys,shutil,math
f=Path(__file__).resolve().parent; project=f.parents[2]; assets=project/'Assets'
inventory=json.loads((f.parent/'MonsterSkills-2026-11-05/Inventory.json').read_text(encoding='utf-8'))['monsters']
manifest=json.loads((f/'Install.json').read_text(encoding='utf-8'))
guid={}
for p in (assets/'Data').rglob('*.asset.meta'):
 m=re.search(r'^guid: (\w+)',p.read_text(encoding='utf-8'),re.M)
 if m:guid[m[1]]=p.with_suffix('')
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',19); small=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
def values(pattern,text):return [float(x) for x in re.search(pattern,text).groups()]
reports=[];tiles=[]
for item in manifest['items']:
 name=item['species'];inv=next(x for x in inventory if x['species']==name)
 frame=inv['frames']['ready'];png=project/frame['png'];sp=project/frame['sprite']
 im=Image.open(png).convert('RGBA');w,h=im.size
 st=sp.read_text(encoding='utf-8') if sp.suffix=='.asset' else Path(str(png)+'.meta').read_text(encoding='utf-8')
 if sp.suffix=='.asset':
  ppu=values(r'm_PixelsToUnits: ([^\r\n]+)',st)[0];px,py=values(r'm_Pivot: \{x: ([^,]+), y: ([^}]+)',st)
 else:
  ppu=values(r'spritePixelsToUnits: ([^\r\n]+)',st)[0];px,py=values(r'spritePivot: \{x: ([^,]+), y: ([^}]+)',st)
 data=(project/item['monster']).read_text(encoding='utf-8')
 block=data.split('  attacks:')[1].split('  normalAttackSequence:')[0]
 attacks=[]
 for g in re.findall(r'guid: (\w+)',block):
  p=guid[g];t=p.read_text(encoding='utf-8')
  if not re.search(r'^  type: 1$',t,re.M):continue
  points=[]
  for m in re.finditer(r'localPosition: \{x: ([^,]+), y: ([^}]+)\}\s+hitRadius: ([^\r\n]+)',t):
   x,y,r=map(float,m.groups());u=x*ppu/100+px*w;v=h-y*ppu/100-py*h
   points.append(dict(local=[x,y],radius=r,pixel=[u,v],alpha=im.getpixel((max(0,min(w-1,round(u))),max(0,min(h-1,round(v)))))[3] if 0<=u<w and 0<=v<h else 0))
  attacks.append(dict(path=str(p.relative_to(project)).replace('\\','/'),points=points))
 report=dict(species=name,png=str(png),width=w,height=h,ppu=ppu,pivot=[px,py],attacks=attacks)
 reports.append(report)
 # One separate tile for every charge pattern, including attackless supports.
 for ai,atk in enumerate(attacks or [dict(points=[])]):
  tile=Image.new('RGB',(450,560),(66,70,73));d=ImageDraw.Draw(tile)
  d.text((8,5),name+('  #'+str(ai) if len(attacks)>1 else ''),font=font,fill='white')
  scale=min(420/w,440/h);sz=(round(w*scale),round(h*scale));origin=((450-sz[0])//2,45)
  preview=im.resize(sz,Image.Resampling.LANCZOS);tile.paste(preview,origin,preview)
  for i,p in enumerate(atk['points']):
   x=origin[0]+p['pixel'][0]*scale;y=origin[1]+p['pixel'][1]*scale;rad=p['radius']*ppu/100*scale
   color=(255,195,65) if p['alpha']>120 else (255,80,75)
   d.ellipse((x-rad,y-rad,x+rad,y+rad),outline=color,width=2)
   d.text((x+3,y-12),str(i),font=font,fill=color,stroke_width=2,stroke_fill='black')
  label='  '.join(str(i)+':'+str(round(p['pixel'][0]))+','+str(round(p['pixel'][1])) for i,p in enumerate(atk['points']))
  d.text((8,510),label,font=small,fill=(255,235,195))
  tiles.append(tile)
(f/'WeakPointGeometry.json').write_text(json.dumps(reports,ensure_ascii=False,indent=2),encoding='utf-8')
out=f/'ReviewBoards';out.mkdir(exist_ok=True)
for k in range(0,len(tiles),8):
 board=Image.new('RGB',(1800,1120),(40,43,45))
 for i,tile in enumerate(tiles[k:k+8]):board.paste(tile,((i%4)*450,(i//4)*560))
 board.save(out/('WeakPoints-'+str(k//8+1).zfill(2)+'.jpg'))
print('Read',len(reports),'species;',len(tiles),'pattern tiles')
if '--apply' in sys.argv:
 placements=json.loads((f/'WeakPointPlacements.json').read_text(encoding='utf-8'));receipts=[]
 for name,design in placements.items():
  r=next(x for x in reports if x['species']==name)
  for ai,atk in enumerate(r['attacks']):
   chosen=design['patterns'][ai]
   assert len(chosen)==len(atk['points']),(name,ai)
   p=project/atk['path'];t=p.read_text(encoding='utf-8');backup=f/'BeforeWeakPoints'/atk['path'];backup.parent.mkdir(parents=True,exist_ok=True)
   if not backup.exists():shutil.copy2(p,backup)
   n=0;changes=[]
   def replace(m):
    global n
    u,v=chosen[n];old=atk['points'][n];x=(u-r['pivot'][0]*r['width'])*100/r['ppu'];y=(r['height']-v-r['pivot'][1]*r['height'])*100/r['ppu'];n+=1
    changes.append(dict(index=n-1,before=old['local'],after=[round(x,3),round(y,3)],pixel=[u,v]))
    if abs(x-old['local'][0])<.001 and abs(y-old['local'][1])<.001:return m.group(0)
    return 'localPosition: {x: '+str(round(x,3))+', y: '+str(round(y,3))+'}'
   new=re.sub(r'localPosition: \{x: ([^,]+), y: ([^}]+)\}',replace,t)
   assert n==len(chosen)
   if new!=t:p.write_text(new,encoding='utf-8')
   receipts.append(dict(species=name,path=atk['path'],parts=design['parts'],changes=changes))
 (f/'WeakPointChanges.json').write_text(json.dumps(receipts,ensure_ascii=False,indent=2),encoding='utf-8')
 print('Updated positions only in',len(receipts),'charge patterns')

