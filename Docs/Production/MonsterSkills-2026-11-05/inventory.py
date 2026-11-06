from pathlib import Path
import re,json
root=Path(r'E:/Github/Proj_Behemoth/Assets')
guids={}
for p in root.rglob('*.meta'):
 try:
  m=re.search(r'^guid: (\w+)',p.read_text(encoding='utf-8-sig'),re.M)
  if m: guids[m[1]]=p.with_suffix('')
 except: pass
rows=[]
def ref(text,key):
 m=re.search(r'^  '+key+r': \{fileID: .*?guid: (\w+)',text,re.M)
 return guids.get(m[1]) if m else None
for p in sorted((root/'Data/Combat/Monsters').glob('*.asset')):
 t=p.read_text(encoding='utf-8-sig'); a=ref(t,'combatAnimation'); pt=ref(t,'portrait')
 row={'data':str(p.relative_to(root.parent)).replace('\\','/'),'species':p.stem.split('_')[-1],'animation':str(a.relative_to(root.parent)).replace('\\','/') if a else '', 'portrait':str(pt.relative_to(root.parent)).replace('\\','/') if pt else '', 'frames':{}}
 if a:
  at=a.read_text(encoding='utf-8-sig')
  for key in ['idle','ready','attack','stunned','dead']:
   s=ref(at,key)
   if s:
    st=s.read_text(encoding='utf-8-sig') if s.suffix=='.asset' else ''
    texm=re.search(r'texture: \{fileID: .*?guid: (\w+)',st)
    tex=guids.get(texm[1]) if texm else s
    row['frames'][key]={'sprite':str(s.relative_to(root.parent)).replace('\\','/'),'png':str(tex.relative_to(root.parent)).replace('\\','/')}
 rows.append(row)
out=root.parent/'Docs/Production/MonsterSkills-2026-11-05/Inventory.json';out.write_text(json.dumps({'monsters':rows},ensure_ascii=False,indent=2),encoding='utf-8')
print('rows',len(rows),'unique anims',len(set(r['animation'] for r in rows)))
for r in rows:print(r['species'], r['frames'].get('idle',{}).get('png','MISSING'),r['portrait'])
