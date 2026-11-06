from PIL import Image
from pathlib import Path
import re
root=Path('Art/Combat/NativeMonsterFrames')
for species in ['해골전사','폭풍해파리']:
 for state in ['Idle','Ready','Attack','Stunned','Dead']:
  p=root/f'T_Sprite_Monster_{species}_{state}.png'; b=Path('../Docs/Production/MonsterSkills-2026-11-05/Before/Assets')/p
  if not p.exists():continue
  im=Image.open(p); old=Image.open(b)if b.exists()else im
  s=p.with_suffix('.asset');t=s.read_text(encoding='utf-8-sig')if s.exists()else ''
  print(species,state,'new',im.size,im.getchannel('A').point(lambda a:255 if a>12 else 0).getbbox(),'old',old.size,old.getchannel('A').point(lambda a:255 if a>12 else 0).getbbox(),'ppu',re.search('m_PixelsToUnits: ([0-9.]+)',t).group(1)if t else '')
