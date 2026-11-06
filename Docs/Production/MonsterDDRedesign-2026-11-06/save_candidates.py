"""Copy generated source files and record reviewed candidates; no art retouch."""
from pathlib import Path
from PIL import Image
import hashlib,json,shutil,sys

folder=Path(__file__).resolve().parent
project=folder.parents[2]
inventory=json.loads((folder.parent/'MonsterSkills-2026-11-05/Inventory.json').read_text(encoding='utf-8'))['monsters']
manifest=json.loads((folder/'Install.json').read_text(encoding='utf-8'))
batch=json.loads((folder/(sys.argv[1] if len(sys.argv)>1 else 'BatchCandidates.json')).read_text(encoding='utf-8'))
for candidate in batch:
    name=candidate['species'];source=Path(candidate['source']);output=folder/'Sheets'/f'{name}.png'
    shutil.copy2(source,output)
    painting=Image.open(output).convert('RGBA');w,h=painting.size;cw,ch=w//3,h//2
    review=Image.new('RGB',(w,h),(90,94,96));review.paste(painting,(0,0),painting);review.save(output.with_name(name+'-AlphaReview.jpg'))
    crops=candidate.get('crops',[dict(state=state,x=(i%3)*cw,y=(i//3)*ch,width=cw,height=ch) for i,state in enumerate(['Idle','Ready','Attack','Stunned','Dead'])])
    digest=hashlib.sha256(output.read_bytes()+json.dumps(crops,sort_keys=True).encode()+b'common-physical-scale-1').hexdigest()
    row=dict(species=name,monster=next(x['data'] for x in inventory if x['species']==name),sheet=str(output),sourceHash=digest,crops=crops)
    manifest['items']=[x for x in manifest['items'] if x['species']!=name]+[row]
    report=dict(species=name,status='source candidate inspected; runtime pending',builtinImageGen=True,promptFile=candidate['promptFile'],references=['References/Web/'+x for x in candidate['refs']],sourceSha256=hashlib.sha256(output.read_bytes()).hexdigest(),design=candidate['design'],runtime=None)
    output.with_suffix('.review.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
(folder/'Install.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
print('Saved candidates:',', '.join(x['species'] for x in batch),'manifest count',len(manifest['items']))
