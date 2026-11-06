from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,shutil,hashlib
O=Path(__file__).resolve().parent;R=O.parents[3]
installed=O/'Installed.json';stamp=installed.stat().st_mtime
src=R/'Docs/Production/AppliedColorDirection-2026-11-01';dest=O/'Runtime';dest.mkdir(exist_ok=True)
evidence=[]
for mode in ['actors','outgame-start']:
 folder=src/'Runtime'/mode;report=folder/'AppliedReview.txt'
 assert report.stat().st_mtime>stamp,(mode,'stale runtime report')
 assert '0 failures.' in report.read_text('utf-8-sig'),(mode,'runtime failure')
 target=dest/mode;target.mkdir(exist_ok=True);shutil.copy2(report,target/report.name)
 for p in (folder/'Screens').glob('*.jpg'):
  if p.stat().st_mtime<stamp:continue
  if mode=='actors' and 'Warrior' not in p.name:continue
  shutil.copy2(p,target/p.name)
  evidence.append({'file':str((target/p.name).relative_to(O)),'capturedMtime':p.stat().st_mtime,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
shutil.copy2(src/'Imported.txt',dest/'Imported.txt')
(dest/'Evidence.json').write_text(json.dumps(evidence,ensure_ascii=False,indent=2),encoding='utf-8')
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',22)
board=Image.new('RGB',(1440,1180),(30,32,35));draw=ImageDraw.Draw(board)
poses=['Idle','Ready','Attack','Guard','Ready-LeftToRight','Attack-LeftToRight']
for i,key in enumerate(poses):
 im=Image.open(dest/'actors'/('Final-Actor-Warrior-'+key+'.jpg')).convert('RGB')
 # Actual captured frame only, crop lower combat band (no repaint/composite).
 im=im.crop((480,680,1840,1080));im.thumbnail((470,300))
 x=i%3*480;y=i//3*200
 board.paste(im,(x,y+35));draw.text((x+10,y+5),key,font=font,fill='white')
matches=list((dest/'outgame-start').glob('*워리어*.jpg'))
assert matches,'Expected actual Warrior selection capture'
im=Image.open(matches[0]);im.thumbnail((1420,740));board.paste(im,((1440-im.width)//2,420))
board.save(O/'Runtime-Review.jpg',quality=95)
print('Fresh runtime evidence copied:',len(evidence),'screenshots; both reports have zero failures.')
