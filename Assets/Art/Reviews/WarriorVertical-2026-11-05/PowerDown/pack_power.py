"""Mechanical packing and review composition only; no painting or alpha editing.

All pose, hand, equipment and blade changes come from built-in image_gen.
Installation touches only two already-wired PNGs and preserves their metadata.
"""
from pathlib import Path
from PIL import Image, ImageDraw
import hashlib
import json
import os
import shutil
import sys

root = Path(__file__).resolve().parent
assets = root.parents[3]
production = assets / 'Art/World/Angular/States/Heroes'
selection = json.loads((root / 'Selection.json').read_text(encoding='utf-8'))
stage = root / 'Staging'
stage.mkdir(exist_ok=True)
digest = lambda p: hashlib.sha256(p.read_bytes()).hexdigest().upper()
canvas = (2896, 2704)
expected = {'ReadyTopToBottom', 'AttackTopToBottom'}
assert set(selection) == expected
library = assets / 'Data/Presentation/Angular/Animations/Hero-Warrior.asset'
library_hash = digest(library)
records = {}
for state, spec in selection.items():
    source = Path(spec['source'])
    painting = Image.open(source).convert('RGBA')
    belt_x, belt_y = spec['beltCenter']
    # Keep anatomical scale and hip baseline. The authored head drop and torso
    # foreshortening MUST survive; apex-to-hem normalization would erase them.
    scale = 230 / spec['helmetWidth']
    size = tuple(round(v * scale) for v in painting.size)
    image = painting.resize(size, Image.Resampling.LANCZOS)
    # A fixed transparent-canvas framing correction can keep the folded actor
    # readable above the existing HUD. No transform animation or pose scaling.
    framing_y = spec.get('staticFramingOffsetY', 0)
    offset = (round(1356 - belt_x * scale), round(1595 - belt_y * scale + framing_y))
    bounds = image.getchannel('A').point(lambda a: 255 if a >= 180 else 0).getbbox()
    assert 0 <= offset[0] + bounds[0] < offset[0] + bounds[2] <= canvas[0], (state, bounds, offset)
    assert 0 <= offset[1] + bounds[1] < offset[1] + bounds[3] <= canvas[1], (state, bounds, offset)
    packed = Image.new('RGBA', canvas)
    packed.alpha_composite(image, offset)
    target = stage / f'T_Sprite_Character_Warrior_{state}.png'
    packed.save(target)
    records[state] = dict(source=str(source), sourceSha256=digest(source), helmetWidth=spec['helmetWidth'], beltCenter=spec['beltCenter'], staticFramingOffsetY=framing_y,
        uniformScale=scale, offset=offset, outputSha256=digest(target), canvas=canvas)

# Review only, not a claimed game capture: common canvas/scale beside actual DD.
sheet = Image.new('RGB', (1600, 1100), (47, 49, 53))
draw = ImageDraw.Draw(sheet)
for i, state in enumerate(['Idle', 'ReadyTopToBottom', 'AttackTopToBottom']):
    path = production / f'T_Sprite_Character_Warrior_{state}.png' if state == 'Idle' else stage / f'T_Sprite_Character_Warrior_{state}.png'
    im = Image.open(path).convert('RGBA').crop((550, 0, 2250, 2300))
    im.thumbnail((510, 760), Image.Resampling.LANCZOS)
    matte = Image.new('RGBA', im.size, (62, 64, 68, 255))
    matte.alpha_composite(im)
    sheet.paste(matte.convert('RGB'), (i * 535, 30))
    draw.text((i * 535 + 10, 8), state, fill='white')
for i, number in enumerate([1, 2, 3]):
    im = Image.open(assets / f'Art/References/DarkestDungeonVisual/WarriorKnight/{number:02}-User-Knight.webp').convert('RGB')
    im.thumbnail((260, 300))
    sheet.paste(im, (i * 380 + 100, 790))
    draw.text((i * 380 + 100, 770), f'Actual DD {number}', fill='white')
sheet.save(root / 'WholeReview.jpg', quality=94)
(root / 'Packing.json').write_text(json.dumps(records, indent=2), encoding='utf-8')
if '--install' in sys.argv:
    before = json.loads((root / 'Before.json').read_text(encoding='utf-8-sig'))
    for state in expected:
        source = stage / f'T_Sprite_Character_Warrior_{state}.png'
        destination = production / source.name
        temporary = destination.with_suffix('.png.tmp')
        shutil.copyfile(source, temporary)
        os.replace(temporary, destination)
    checks = []
    for row in before:
        path = production / row['Name']
        state = path.stem.removeprefix('T_Sprite_Character_Warrior_')
        meta_unchanged = digest(Path(str(path) + '.meta')) == row['MetaHash']
        painting_unchanged = digest(path) == row['Hash']
        assert meta_unchanged, path
        assert state in expected or painting_unchanged, path
        checks.append(dict(name=path.name, sha256=digest(path), metadataPreserved=meta_unchanged,
            paintingPreserved=painting_unchanged, replacementRequested=state in expected))
    assert digest(library) == library_hash
    report = dict(productionChecks=checks, animationLibraryPreserved=True, librarySha256=library_hash,
        installation='Only ReadyTopToBottom and AttackTopToBottom PNGs atomically replaced. No other files written by installer.')
    (root / 'Preservation.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    print('Installed two downward PNGs; other 8 paintings, all 10 sprite metadata, and animation library preserved.')
else:
    print('Staged two PNGs and alpha-composited whole-result review; not installed.')
