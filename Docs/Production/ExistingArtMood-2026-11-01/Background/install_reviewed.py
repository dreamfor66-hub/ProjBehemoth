"""Install explicitly visually-reviewed full-room paintings; mechanical canvas fit only.
No color, texture, alpha masking, paint, downsampling, or material corrections here.
"""
from pathlib import Path
from PIL import Image
import sys, json, shutil, hashlib

FOLDER = Path(__file__).resolve().parent
ROOT = FOLDER.parents[3]
INVENTORY = json.loads((FOLDER / 'Inventory.json').read_text(encoding='utf-8'))
BASELINES = {v['path']: v for v in INVENTORY['entries']}

for batch in sys.argv[1:]:
    path = FOLDER / batch
    jobs = json.loads(path.read_text(encoding='utf-8'))
    installed = 0
    for job in jobs:
        if job['type'] != 'wall' or job['status'].startswith('REJECT'):
            continue
        src = Path(job['output'])
        target = ROOT / job['path']
        baseline = BASELINES[job['path']]
        meta = Path(str(target) + '.meta')
        assert hashlib.sha256(meta.read_bytes()).hexdigest() == baseline['metaSHA256']
        painting = Image.open(src)
        desired = tuple(baseline['canvas'])
        ready = FOLDER / 'Ready' / (job['id'] + '.png')
        job['sourceCanvas'] = list(painting.size)
        job['productionCanvas'] = list(desired)
        if painting.size == desired:
            shutil.copy2(src, ready)
            job['mechanicalFraming'] = 'None; exact source canvas.'
        elif painting.size == (desired[0] - 1, desired[1]):
            fit = Image.new(painting.mode, desired, 0)
            fit.paste(painting, (0, 0))
            assert fit.crop((0, 0, painting.width, painting.height)).tobytes() == painting.tobytes()
            fit.save(ready)
            job['mechanicalFraming'] = 'One black rightmost canvas column appended. Original pixels unchanged, no scaling or paint.'
        elif painting.size == (desired[0], desired[1] + 1):
            painting.crop((0, 0, desired[0], desired[1])).save(ready)
            job['mechanicalFraming'] = 'One surplus bottom canvas row removed; no scaling, color edit or repaint.'
        else:
            raise ValueError((job['id'], painting.size, desired))
        shutil.copy2(ready, target)
        assert hashlib.sha256(meta.read_bytes()).hexdigest() == baseline['metaSHA256']
        assert Image.open(target).size == desired
        job['status'] = 'Installed after direct generated visual review; actual Unity composition pending root.'
        job['decision'] = 'Existing room and fixed floor/camera preserved. Large internal ink and restrained contextual light replace even factory-clean exposure; no excessive texture/noise.'
        job['installedSHA256'] = hashlib.sha256(target.read_bytes()).hexdigest()
        job['metaUnchanged'] = True
        installed += 1
    path.write_text(json.dumps(jobs, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    print(batch, 'installed', installed)
