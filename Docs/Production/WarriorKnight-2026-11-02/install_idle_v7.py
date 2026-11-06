"""Install the requested v7 Idle with uniform scale/padding; never repaint pixels."""
from pathlib import Path
from PIL import Image
import hashlib, json, shutil

root = Path(__file__).resolve().parents[3]
folder = Path(__file__).resolve().parent / 'Install-v7'
folder.mkdir(exist_ok=True)
target = root / 'Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png'
source = root / 'Assets/Art/Trials/WarriorKnight/T_Sprite_Character_Warrior_Idle_v7.png'
meta = Path(str(target) + '.meta')
digest = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
backup = folder / target.name
if backup.exists():
    raise RuntimeError('Installation backup already exists; inspect current state before rerun')
shutil.copy2(target, backup)
shutil.copy2(meta, folder / meta.name)
old = Image.open(target).convert('RGBA')
new = Image.open(source).convert('RGBA')
bounds = lambda im: im.getchannel('A').point(lambda a: 255 if a >= 180 else 0).getbbox()
ob, nb = bounds(old), bounds(new)
# Preserve the installed top-of-head and lower crop heights. Scale isotropically.
scale = (ob[3] - ob[1]) / (nb[3] - nb[1])
painting = new.crop(nb)
painting = painting.resize((round(painting.width * scale), ob[3] - ob[1]), Image.Resampling.LANCZOS)
# Head/torso center is the center of the rear helmet, not weapon-inclusive bbox.
source_head_center = 744.0
old_head_center = 1375.0
xy = (round(old_head_center - (source_head_center - nb[0]) * scale), ob[1])
assert xy[0] >= 0 and xy[0] + painting.width <= old.width
out = Image.new('RGBA', old.size)
out.alpha_composite(painting, xy)
prepared = folder / 'Prepared-Idle-v7.png'
out.save(prepared)
meta_before = digest(meta)
record = dict(source=str(source), target=str(target), backup=str(backup),
              beforeSha256=digest(backup), sourceSha256=digest(source),
              metaSha256=meta_before, canvas=list(old.size), sourceBounds=nb,
              previousBounds=ob, scale=scale, offset=xy,
              method='Uniform resampling and transparent padding only; head center/top and crop baseline aligned',
              scope='Idle only; other authored poses, portrait and gameplay data untouched')
shutil.copyfile(prepared, target)
assert digest(meta) == meta_before
assert Image.open(target).size == old.size
record['installedSha256'] = digest(target)
(folder / 'Installed.json').write_text(json.dumps(record, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(record, ensure_ascii=False, indent=2))
