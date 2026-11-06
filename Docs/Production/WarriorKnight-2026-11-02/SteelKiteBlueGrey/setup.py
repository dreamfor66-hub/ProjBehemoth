from pathlib import Path
from PIL import Image
import json,hashlib,shutil
O=Path(__file__).resolve().parent;R=O.parents[3]
H=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
old=json.loads((O.parent/'DDDesignOriginalAngles/Installed.json').read_text('utf-8'))
records=[]
for e in old:
 p=R/e['target'];key=e['key'];folder=O/'Before'/key;folder.mkdir(parents=True,exist_ok=True)
 for q in [p,Path(str(p)+'.meta')]:shutil.copy2(q,folder/q.name)
 im=Image.open(p).convert('RGBA');bbox=im.getchannel('A').point(lambda v:255 if v>=128 else 0).getbbox()
 crop=(max(0,bbox[0]-40),max(0,bbox[1]-40),min(im.width,bbox[2]+40),min(im.height,bbox[3]+40))
 if key in ['Portrait','Selection']:crop=(0,0,im.width,im.height)
 inputs=O/'Inputs';inputs.mkdir(exist_ok=True);im.crop(crop).save(inputs/(key+'.png'))
 records.append({'key':key,'target':e['target'],'canvas':list(im.size),'beforeSha256':H(p),'metaSha256':H(Path(str(p)+'.meta')),'crop':crop})
(O/'Scope.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
tracked={}
for folder in ['Assets/Data/Characters','Assets/Scripts/Combat','Assets/Scripts/Presentation']:
 for p in (R/folder).rglob('*'):
  if p.is_file():tracked[str(p.relative_to(R)).replace('\\','/')]=H(p)
(O/'UnchangedGameplay-Before.json').write_text(json.dumps(tracked,ensure_ascii=False,indent=2),encoding='utf-8')
print('Snapshotted',len(records),'PNGs and',len(tracked),'gameplay/data files.')
