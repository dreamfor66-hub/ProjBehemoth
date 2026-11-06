"""Mechanical Unity canvas packing only. All painting/pose edits use image_gen.

Uniform resampling and transparent padding retain the actor's scale/baseline.
No masks, repainting, color/alpha adjustment, or equipment deformation.
"""
from pathlib import Path
from PIL import Image, ImageDraw
import hashlib
import json
import os
import re
import shutil
import sys
import uuid

assets = Path(__file__).resolve().parents[3]
review = Path(__file__).resolve().parent
generated = Path.home() / '.codex/generated_images/01a1a733-2033-7ce3-82c3-a4d51d238be8'
before = Path(os.environ['TEMP']) / 'Behemoth-WarriorVertical-2026-11-05-Before'
production = assets / 'Art/World/Angular/States/Heroes'
stage = review / 'Staging'
stage.mkdir(exist_ok=True)
digest = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()

# Visual anchors: rear helmet apex, natural upper-thigh cloth crop, helmet center.
# All coordinates refer to original generated PNG pixels, not weapon-inclusive bounds.
poses = {
    'Idle': ('exec-8e799c40-4b3c-4986-9300-edb5b27c4277.png', 316, 1048, 626),
    'ReadyTopToBottom': ('exec-98ed62a5-db18-4f5d-862e-3152978f59e8.png', 668, 1485, 511),
    'AttackTopToBottom': ('exec-4034f0bb-ee07-40f0-ae31-cd35ca23bbb1.png', 477, 1127, 685),
    'ReadyBottomToTop': ('exec-c90816c9-5fbd-40f8-ad9f-dfd231c02e61.png', 179, 1125, 682),
    'AttackBottomToTop': ('exec-651d77e1-972f-4268-a88a-61bb8f542d9c.png', 365, 1280, 572),
}
old_size = (2896, 1304)
top_padding, bottom_padding = 600, 800
canvas = (old_size[0], old_size[1] + top_padding + bottom_padding)
head_y, crop_y, head_x = 300 + top_padding, 1245 + top_padding, 1356
records = {}

for state, (filename, source_top, source_crop, source_head_x) in poses.items():
    source = generated / filename
    painting = Image.open(source).convert('RGBA')
    scale = (crop_y - head_y) / (source_crop - source_top)
    resized = painting.resize((round(painting.width * scale), round(painting.height * scale)), Image.Resampling.LANCZOS)
    offset = (round(head_x - source_head_x * scale), round(head_y - source_top * scale))
    bounds = resized.getchannel('A').point(lambda a: 255 if a >= 180 else 0).getbbox()
    assert 0 <= offset[0] + bounds[0] < offset[0] + bounds[2] <= canvas[0], (state, offset, bounds)
    assert 0 <= offset[1] + bounds[1] < offset[1] + bounds[3] <= canvas[1], (state, offset, bounds)
    output = Image.new('RGBA', canvas)
    output.alpha_composite(resized, offset)
    target = stage / f'T_Sprite_Character_Warrior_{state}.png'
    output.save(target)
    records[state] = dict(source=str(source), sourceSha256=digest(source), scale=scale, offset=offset,
                          outputSha256=digest(target), sourceAnchors=[source_top, source_crop, source_head_x])

# Expand unchanged authored frames without touching any painted pixels.
for state in ['Ready', 'Attack', 'ReadyLeftToRight', 'AttackLeftToRight', 'Guard']:
    name = f'T_Sprite_Character_Warrior_{state}.png'
    original = Image.open(before / name).convert('RGBA')
    assert original.size == old_size
    output = Image.new('RGBA', canvas)
    # paste with no mask is an exact RGBA byte copy, including transparent pixels.
    output.paste(original, (0, top_padding))
    assert output.crop((0, top_padding, old_size[0], top_padding + old_size[1])).tobytes() == original.tobytes()
    output.save(stage / name)
    records[state] = dict(unchangedPaintingPixels=True, addedTransparentTop=top_padding, addedTransparentBottom=bottom_padding)

# Existing saved preview is derived from this same repaired Idle painting.
preview = Image.open(generated / poses['Idle'][0]).convert('RGBA').resize((518, 432), Image.Resampling.LANCZOS)
preview.save(stage / 'PreviewIdle.png')

# Review-only composite: common actor scale, alpha composited, actual DD alongside.
order = list(poses)
sheet = Image.new('RGB', (1800, 960), (35, 38, 43))
draw = ImageDraw.Draw(sheet)
for index, state in enumerate(order):
    image = Image.open(stage / f'T_Sprite_Character_Warrior_{state}.png').convert('RGBA')
    image = image.crop((550, 0, 2250, 2600))
    image.thumbnail((350, 610), Image.Resampling.LANCZOS)
    backing = Image.new('RGBA', image.size, (74, 75, 77, 255))
    backing.alpha_composite(image)
    sheet.paste(backing.convert('RGB'), (index * 360, 28))
    draw.text((index * 360 + 8, 6), state, fill='white')
for index in range(1, 4):
    reference = Image.open(assets / f'Art/References/DarkestDungeonVisual/WarriorKnight/{index:02}-User-Knight.webp').convert('RGBA')
    reference.thumbnail((260, 260))
    sheet.paste(reference.convert('RGB'), (20 + (index - 1) * 300, 680))
    draw.text((20 + (index - 1) * 300, 658), f'Actual DD {index}', fill='white')
sheet.save(review / 'Final-ReferenceReview.jpg')

record = dict(canvas=canvas, originalCanvas=old_size, padding=[724, bottom_padding, 724, 218 + top_padding],
              method='Uniform scale and transparent canvas packing only; all art edited with built-in image_gen', poses=records)
(review / 'Packing.json').write_text(json.dumps(record, ensure_ascii=False, indent=2), encoding='utf-8')

if '--install' in sys.argv:
    library = assets / 'Data/Presentation/Angular/Animations/Hero-Warrior.asset'
    library_backup = before / 'Hero-Warrior.asset'
    if not library_backup.exists():
        shutil.copy2(library, library_backup)
    metadata_before = {p.name: digest(p) for p in production.glob('*Warrior*.png.meta')}
    for path in stage.glob('T_Sprite_Character_Warrior_*.png'):
        if '--revise-forward' in sys.argv and path.stem not in {
            'T_Sprite_Character_Warrior_AttackTopToBottom',
            'T_Sprite_Character_Warrior_ReadyBottomToTop',
            'T_Sprite_Character_Warrior_AttackBottomToTop'}:
            continue
        # Atomic replacement prevents an asset importer from reading a partial PNG.
        destination = production / path.name
        if destination.exists() and digest(destination) == digest(path):
            continue
        temporary = destination.with_suffix('.png.tmp')
        shutil.copyfile(path, temporary)
        os.replace(temporary, destination)
    template = (production / 'T_Sprite_Character_Warrior_Ready.png.meta').read_text(encoding='utf-8')
    assigned = {}
    fields = {'ReadyTopToBottom': 'readyTopToBottom', 'AttackTopToBottom': 'attackTopToBottom',
              'ReadyBottomToTop': 'readyBottomToTop', 'AttackBottomToTop': 'attackBottomToTop'}
    for state, field in fields.items():
        meta = production / f'T_Sprite_Character_Warrior_{state}.png.meta'
        if not meta.exists():
            guid = uuid.uuid4().hex
            contents = re.sub(r'(?m)^guid: [0-9a-f]+$', 'guid: ' + guid, template)
            contents = re.sub(r'(?m)^    spriteID: [0-9a-f]+$', '    spriteID: ' + uuid.uuid4().hex, contents)
            meta.write_text(contents, encoding='utf-8')
        assigned[field] = re.search(r'(?m)^guid: ([0-9a-f]+)', meta.read_text(encoding='utf-8')).group(1)
    contents = library.read_text(encoding='utf-8')
    for field, guid in assigned.items():
        line = f'  {field}: {{fileID: 21300000, guid: {guid}, type: 3}}'
        if re.search(r'(?m)^  ' + field + r':', contents):
            contents = re.sub(r'(?m)^  ' + field + r':.*$', line, contents)
        else:
            contents += line + '\n'
    contents = re.sub(r'(?m)^  canvasPaddingPixels:.*$', '  canvasPaddingPixels: {x: 724, y: 800, z: 724, w: 818}', contents)
    if library.read_text(encoding='utf-8') != contents:
        library.write_text(contents, encoding='utf-8')
    preview_path = assets / 'Art/Characters/Combat/Warrior/T_Sprite_Character_Warrior_Idle.png'
    preview_meta = Path(str(preview_path) + '.meta')
    preview_guid = digest(preview_meta)
    if digest(stage / 'PreviewIdle.png') != digest(preview_path):
        preview_temporary = preview_path.with_suffix('.png.tmp')
        shutil.copyfile(stage / 'PreviewIdle.png', preview_temporary)
        os.replace(preview_temporary, preview_path)
    assert digest(preview_meta) == preview_guid
    for name, hash_before in metadata_before.items():
        assert digest(production / name) == hash_before, name
    record['assignedGuids'] = assigned
    record['existingSpriteMetadataUnchanged'] = True
    record['installedLibrarySha256'] = digest(library)
    (review / 'Installed.json').write_text(json.dumps(record, ensure_ascii=False, indent=2), encoding='utf-8')
    print('Installed 4 vertical PNGs, repaired Idle/preview, exact padding on 5 existing frames; metadata preserved.')
else:
    print('Staged for whole-image reference and alpha-composited review. Production assets not yet changed.')
