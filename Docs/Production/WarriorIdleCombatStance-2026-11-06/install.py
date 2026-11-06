"""Technical framing only; all painting/pose changes are from built-in imagegen."""
from pathlib import Path
from PIL import Image
import hashlib, json, shutil

ROOT = Path(__file__).resolve().parents[3]
OUT = Path(__file__).resolve().parent
source = Path('C:/Users/user/.codex/generated_images/01a1a7ac-acf5-7472-ad38-882419eee974/exec-a08fcac2-61e9-4c32-af7e-bf13c4aacec1.png')
shutil.copy2(source, OUT / 'Generated-Idle.png')
im = Image.open(source).convert('RGBA')
# Same rear helmet scale/anchor as the old tight input, not a pose transform.
scale = 1390 / im.width
painting = im.resize((1390, round(im.height * scale)), Image.Resampling.LANCZOS)
world = Image.new('RGBA', (2896, 2704))
world.alpha_composite(painting, (850, 890))
world_path = ROOT / 'Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png'
combat_path = ROOT / 'Assets/Art/Characters/Combat/Warrior/T_Sprite_Character_Warrior_Idle.png'
world.save(world_path)
# The independently editable smaller source follows the very same painting.
combat = Image.new('RGBA', (518, 432))
combat.alpha_composite(painting.resize((405, round(painting.height * 405 / 1390)), Image.Resampling.LANCZOS), (88, 116))
combat.save(combat_path)
painting.save(OUT / 'Idle-Review.png')
digest = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
checks = {p: digest(ROOT / 'Assets' / p) == sha for p, sha in json.loads((OUT.parent / 'WarriorIdleRelaxed-2026-11-06' / 'ProtectedHashes.json').read_text()).items()}
assert all(checks.values()), [p for p, ok in checks.items() if not ok]
for p in (world_path, combat_path):
    before = OUT.parent / 'WarriorIdleRelaxed-2026-11-06' / 'Before' / p.relative_to(ROOT / 'Assets')
    assert digest(Path(str(p)+'.meta')) == digest(Path(str(before)+'.meta'))
record = dict(mode='built-in imagegen edit', source=str(source),
    changes='Restored original first; balanced vigilant Warrior Idle, coherent left shoulder/elbow/wrist/grip/shield; other poses untouched',
    framing=dict(uniformScale=scale, worldCanvas=[2896,2704], worldOffset=[850,890], combatCanvas=[518,432]),
    outputs={str(p):digest(p) for p in [world_path,combat_path]},
    protectedFilesUnchanged=len(checks), metadataPreserved=True)
(OUT / 'Installation.json').write_text(json.dumps(record,indent=2,ensure_ascii=False),encoding='utf-8')
print(json.dumps(record,indent=2,ensure_ascii=False))
