from pathlib import Path
from PIL import Image
import json,hashlib

O=Path(__file__).resolve().parent;R=O.parents[3]
audit=json.loads((O.parent/'WorldAudit/Inventory.json').read_text(encoding='utf-8'))
byid={e['index']:e for e in audit['entries']}
jobs=[('GoddessFront',99),('GoddessSide',100),('FountainFront',89),('FountainSide',90),('FountainRear',129),('FountainUsedFront',91),('FountainUsedSide',92),('FountainUsedRear',130),('ChestFront',79),('ChestSide',81),('ChestRear',80),('ChestUsedFront',82),('ChestUsedSide',84),('ChestUsedRear',83)]
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
rows=[]
(O/'Generated').mkdir(parents=True,exist_ok=True)
for key,ix in jobs:
    e=byid[ix];source=O.parent/'WorldAudit/Before'/e['png'];target=R/e['png']
    assert sha(source)==e['currentSha256'] and sha(target)==e['currentSha256']
    assert sha(str(target)+'.meta')==e['metaSha256']
    im=Image.open(source).convert('RGBA');box=e['alpha180Box']
    crop=O/'CropInputs'/f'{key}.png';crop.parent.mkdir(exist_ok=True);im.crop(box).save(crop)
    rows.append({'key':key,'target':e['png'],'original':str(source),'inputCrop':str(crop),'canvas':e['size'],'alpha180Box':box,'beforeSha256':e['currentSha256'],'metaSha256':e['metaSha256'],'roomObjectRoles':e['roomObjectRoles'],'index':ix})
(O/'Scope.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
print('Scope ready: 14 exact original PNGs/meta backed up, crop inputs mechanically extracted.')
