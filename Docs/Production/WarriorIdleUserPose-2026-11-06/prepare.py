from pathlib import Path
from PIL import Image
import json, shutil

OUT=Path(__file__).parent
ROOT=OUT.parents[2]
refs=OUT/'References'
refs.mkdir(exist_ok=True)
images={
 'User-Pose-Wide.png':'C:/Users/user/AppData/Local/Temp/codex-clipboard-6eb5fb72-d85f-468c-961e-bcdfe1011150.png',
 'User-Pose-Rear.png':'C:/Users/user/AppData/Local/Temp/codex-clipboard-c0b9d7c4-2a77-41c8-afee-2d95542e071d.png'
}
for name, source in images.items():
 shutil.copy2(source,refs/name)
# Crops only expose the supplied pixels; no generated/reconstructed pose reference.
photo=Image.open(refs/'User-Pose-Rear.png')
photo.crop((745,410,1155,895)).save(refs/'User-Pose-UpperBody.png')
photo.crop((745,545,910,890)).save(refs/'User-Pose-ShieldGrip.png')
for rel in ['Art/Characters/Combat/Warrior/T_Sprite_Character_Warrior_Idle.png','Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png']:
 src=ROOT/'Assets'/rel
 dest=OUT/'Before'/rel
 dest.parent.mkdir(parents=True,exist_ok=True)
 shutil.copy2(src,dest)
 shutil.copy2(str(src)+'.meta',str(dest)+'.meta')
shutil.copy2(OUT.parent/'WarriorIdleNaturalGrip-2026-11-06/ProtectedHashes.json',OUT/'ProtectedHashes.json')
(refs/'Sources.json').write_text(json.dumps(images,indent=2),encoding='utf-8')
print('Saved both supplied originals, exact crops and pre-edit Idle backups.')
