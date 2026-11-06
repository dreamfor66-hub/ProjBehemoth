from pathlib import Path
import json,hashlib
folder=Path(r'E:/Github/Proj_Behemoth/Docs/Production/MonsterSkills-2026-11-05')
inv=json.loads((folder/'Inventory.json').read_text(encoding='utf-8'))['monsters']
items=[]
for row in inv:
 sheet=folder/'Sheets'/f"{row['species']}.png"
 if not sheet.exists():continue
 item={'species':row['species'],'monster':row['data'],'sheet':str(sheet).replace('\\','/')}
 review=sheet.with_suffix('.review.json')
 if not review.exists():continue
 info=json.loads(review.read_text(encoding='utf-8-sig'))
 if not info.get('sourceReady',False):continue
 if not info.get('originalPoseReview',{}).get('passed',False):continue
 if info.get('crops'):item['crops']=info['crops']
 extra=b''.join(Path(c['source']).read_bytes() for c in item.get('crops',[]) if c.get('source'))
 item['sourceHash']=hashlib.sha256(sheet.read_bytes()+json.dumps(item.get('crops',[]),sort_keys=True).encode()+b'original-pose-raster-v3-separate-states'+extra).hexdigest()
 items.append(item)
(folder/'Install.json').write_text(json.dumps({'items':items},ensure_ascii=False,indent=2),encoding='utf-8')
print('Available sheets',len(items))
