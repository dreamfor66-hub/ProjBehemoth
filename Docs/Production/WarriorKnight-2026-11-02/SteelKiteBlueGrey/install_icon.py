from pathlib import Path
from PIL import Image,ImageOps
import hashlib,json,shutil,os,sys
O=Path(__file__).resolve().parent;R=O.parents[3]
H=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=R/'Assets/Art/UI/Items2D/Relics/T_UI_Icon_StarterWarrior.png';meta=Path(str(p)+'.meta');data=R/'Assets/Data/Items/Relics/Data_Relic_수호자의_방패.asset'
backup=O/'Before/StarterIcon';backup.mkdir(parents=True,exist_ok=True)
record=O/'StarterIcon-Scope.json'
if not record.exists():
 for q in [p,meta,data]:shutil.copy2(q,backup/q.name)
 e={'target':str(p.relative_to(R)),'beforeSha256':H(p),'metaSha256':H(meta),'dataSha256':H(data),'canvas':list(Image.open(p).size)}
 record.write_text(json.dumps(e,ensure_ascii=False,indent=2),encoding='utf-8')
e=json.loads(record.read_text('utf-8'))
if len(sys.argv)>1:
 source=Path(sys.argv[1]);im=Image.open(source).convert('RGBA');out=Image.new('RGBA',e['canvas']);im=ImageOps.contain(im,e['canvas'],Image.Resampling.LANCZOS);out.alpha_composite(im,((out.width-im.width)//2,(out.height-im.height)//2));ready=O/'Ready'/p.name;out.save(ready)
 assert H(p)==e['beforeSha256'] and H(meta)==e['metaSha256'] and H(data)==e['dataSha256']
 tmp=p.with_suffix('.png.install');shutil.copy2(ready,tmp);os.replace(tmp,p)
 assert list(Image.open(p).size)==e['canvas'] and H(meta)==e['metaSha256'] and H(data)==e['dataSha256']
 e.update({'source':str(source),'afterSha256':H(p),'ready':str(ready)})
 (O/'StarterIcon-Installed.json').write_text(json.dumps(e,ensure_ascii=False,indent=2),encoding='utf-8')
 print('Starter icon installed; existing GUID, canvas and EquipmentData unchanged.')
