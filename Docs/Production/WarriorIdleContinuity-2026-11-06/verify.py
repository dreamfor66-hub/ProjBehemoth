"""Read-only pixel/hash checks. No painting edits."""
from PIL import Image
from pathlib import Path
import numpy as np,json,hashlib
O=Path(__file__).resolve().parent
R=O.parents[2]; A=R/'Assets'
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
manifest=json.loads((O/'Before-Manifest.json').read_text())
checks={}
for rel,v in manifest.items():
 p=A/rel.replace('\\','/')
 assert h(Path(str(p)+'.meta'))==v['metaSha256'],p
 if not rel.endswith('Warrior_Idle.png'):assert h(p)==v['sha256'],p
checks['otherWorldPaintingsAndAllImportersUnchanged']=True
old=np.array(Image.open(O.parent/'WarriorIdleRelaxed-2026-11-06/Before/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png').convert('RGBA'))
new=np.array(Image.open(O/'Prepared/World.png').convert('RGBA'))
prior=np.array(Image.open(O/'BeforeAssets/World.png').convert('RGBA'))
assert np.array_equal(new[840:1165,1160:1550],old[800:1125,1160:1550])
checks['nativeHelmetRgbaExactNoResampling']=True
checks['helmetTranslationPixels']=[0,40]
assert np.array_equal(new[1230:,:,3],prior[1230:,:,3])
checks['bodyAndEquipmentAlphaUnchangedBelowNeck']=True
checks['outputSizes']={n:Image.open(O/'Prepared'/f'{n}.png').size for n in ['World','Combat']}
checks['outputSha256']={n:h(O/'Prepared'/f'{n}.png')for n in ['World','Combat']}
(O/'Verification.json').write_text(json.dumps(checks,indent=2))
print(json.dumps(checks,indent=2))
