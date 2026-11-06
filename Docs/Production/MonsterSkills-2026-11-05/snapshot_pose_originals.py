from pathlib import Path
import re,json,shutil,hashlib
root=Path('E:/Github/Proj_Behemoth'); assets=root/'Assets'; folder=root/'Docs/Production/MonsterSkills-2026-11-05'
inventory=json.loads((folder/'Inventory.json').read_text(encoding='utf-8'))['monsters']
guids={}
for p in assets.rglob('*.meta'):
 try:
  m=re.search(r'^guid: (\w+)',p.read_text(encoding='utf-8-sig'),re.M)
  if m:guids[m[1]]=p.with_suffix('')
 except (OSError,UnicodeError):pass
def reference(text,key):
 m=re.search(r'^  '+key+r': \{fileID: .*?guid: (\w+)',text,re.M)
 return guids.get(m[1]) if m else None
rows=[]
for item in inventory:
 data=root/item['data']; animation=reference(data.read_text(encoding='utf-8-sig'),'combatAnimation')
 text=animation.read_text(encoding='utf-8-sig'); frames={}
 for state in item['frames']:
  sprite=reference(text,state)
  if sprite is None:continue
  png=sprite if sprite.suffix.lower()=='.png' else sprite.with_suffix('.png')
  before=folder/'Before'/png.relative_to(root)
  source=before if before.exists() else png
  target=folder/'PoseOriginals'/item['species']/(state.title()+'.png')
  target.parent.mkdir(parents=True,exist_ok=True)
  if not target.exists():shutil.copy2(source,target)
  frames[state]={'input':str(target),'production':str(png.relative_to(root)).replace('\\','/'),'source':str(source),'sha256':hashlib.sha256(target.read_bytes()).hexdigest()}
 rows.append({'species':item['species'],'monster':item['data'],'frames':frames})
(folder/'PoseOriginals.json').write_text(json.dumps({'monsters':rows},ensure_ascii=False,indent=2),encoding='utf-8')
print('Saved original pose inputs',len(rows),sum(len(r['frames']) for r in rows))
