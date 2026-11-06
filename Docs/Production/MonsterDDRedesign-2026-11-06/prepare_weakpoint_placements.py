from pathlib import Path
from PIL import Image
import json
f=Path(__file__).resolve().parent
r=json.loads((f/'WeakPointGeometry.json').read_text(encoding='utf-8'))
edits=json.loads((f/'WeakPointEdits.json').read_text(encoding='utf-8'))
out={};errors=[]
for name,e in edits.items():
 x=next(x for x in r if x['species']==name)
 patterns=[[p['pixel'] for p in a['points']] for a in x['attacks']]
 im=Image.open(x['png']).convert('RGBA')
 for ai,change in enumerate(e['patterns']):
  for i,p in change.items():
   patterns[ai][int(i)]=p
   if im.getpixel(tuple(p))[3]<120:errors.append((name,ai,i,p))
 out[name]=dict(parts=e['parts'],patterns=patterns)
(f/'WeakPointPlacements.json').write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')
print('Selected empty pixels:',errors)

