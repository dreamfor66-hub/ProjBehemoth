"""Mechanical framing/copy only; artwork is exclusively built-in imagegen output.
Each accepted candidate is manually viewed before invoking this helper. Uniform
subject-height/centre/support fit preserves its aspect and old full canvas. No
colour transforms, paint, mask erasure, nonuniform scale or synthetic shadows.
"""
from pathlib import Path
from PIL import Image
import argparse, hashlib, json, os, shutil

ROOT = Path(__file__).resolve().parents[4]
OUT = Path(__file__).resolve().parent

def install(index, view, source):
    inventory = json.loads((OUT / 'Inventory.json').read_text(encoding='utf8'))
    target = Path(next(row['path'] for row in inventory['worlds'][index]['fields'] if row['field'] == view))
    backup = OUT / 'Before' / target.name
    backup.parent.mkdir(exist_ok=True)
    if not backup.exists():
        shutil.copy2(target, backup)
        shutil.copy2(Path(str(target) + '.meta'), Path(str(backup) + '.meta'))
    old = Image.open(backup).convert('RGBA')
    src = Image.open(source).convert('RGBA')
    ob = old.getchannel('A').point(lambda v: 255 if v > 24 else 0).getbbox()
    sb = src.getchannel('A').point(lambda v: 255 if v > 24 else 0).getbbox()
    scale = min((ob[3] - ob[1]) / (sb[3] - sb[1]), (ob[2] - ob[0]) / (sb[2] - sb[0]))
    raster = (round(src.width * scale), round(src.height * scale))
    offset = (round((ob[0] + ob[2]) / 2 - (sb[0] + sb[2]) / 2 * scale), round(ob[3] - sb[3] * scale))
    framed = Image.new('RGBA', old.size, (0, 0, 0, 0))
    framed.paste(src.resize(raster, Image.Resampling.LANCZOS), offset)
    ready = OUT / 'Ready' / target.name
    ready.parent.mkdir(exist_ok=True)
    framed.save(ready)
    metadata = Path(str(target) + '.meta').read_bytes()
    staging = target.with_name(target.name + '.staging')
    shutil.copyfile(ready, staging)
    os.replace(staging, target)
    assert Path(str(target) + '.meta').read_bytes() == metadata
    nb = framed.getchannel('A').point(lambda v: 255 if v > 24 else 0).getbbox()
    entry = dict(index=index, view=view, target=str(target), source=str(source), sourceSize=list(src.size),
        targetSize=list(old.size), uniformScale=scale, uniformRasterSize=raster, paddingOffset=offset,
        oldBBox=ob, newBBox=nb, metaUnchanged=True, sha256=hashlib.sha256(target.read_bytes()).hexdigest(),
        oldSHA256=hashlib.sha256(backup.read_bytes()).hexdigest(),
        status='Installed after direct source review; final runtime verification pending')
    path = OUT / 'Installed.json'
    entries = json.loads(path.read_text(encoding='utf8')) if path.exists() else []
    entries = [row for row in entries if row['target'] != str(target)]
    entries.append(entry)
    path.write_text(json.dumps(entries, ensure_ascii=True, indent=2), encoding='utf8')
    return entry

if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('index', type=int)
    p.add_argument('view')
    p.add_argument('source', type=Path)
    a = p.parse_args()
    print(json.dumps(install(a.index, a.view, a.source), ensure_ascii=True))
