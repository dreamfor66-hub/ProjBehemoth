from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,shutil
O=Path(__file__).resolve().parent;R=O.parents[3]
H=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
records=json.loads((O/'Installed.json').read_text('utf-8-sig'));rows=[]
for e in records:
 p=R/e['target'];row={'target':e['target'],'png':H(p)==e['afterSha256'],'meta':H(Path(str(p)+'.meta'))==e['metaSha256'],'canvas':list(Image.open(p).size)==e['canvas']}
 assert all(row[k] for k in ('png','meta','canvas')),row
 rows.append(row)
(O/'FinalIntegrity.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
# Side-by-side installation review: matching head pixel size, no independent bbox-fit scale.
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',24)
board=Image.new('RGB',(1440,630),(31,32,35));d=ImageDraw.Draw(board)
for i,(key,version,label) in enumerate([('Guard','Before','Guard - Before'),('Guard','Ready','Guard - Applied'),('Portrait','Ready','Portrait - Applied')]):
 e=next(x for x in records if x['key']==key);p=O/version/(key if version=='Before' else '')/Path(e['target']).name
 im=Image.open(p).convert('RGBA');b=im.getchannel('A').point(lambda v:255 if v>=180 else 0).getbbox()
 im=im.crop(b);im.thumbnail((455,560));x=i*480
 board.paste(im,(x+(480-im.width)//2,55),im);d.text((x+12,15),label,font=font,fill='white')
board.save(O/'Correction-Review.jpg',quality=96)
print('All 12 production PNG/metadata/canvas checks pass.')
before=json.loads((O/'UnchangedGameplay-Before.json').read_text('utf-8-sig'))
changed=[p for p,h in before.items() if not (R/p).exists() or H(R/p)!=h]
(O/'GameplayIntegrity.json').write_text(json.dumps({'checked':len(before),'changed':changed},ensure_ascii=False,indent=2),encoding='utf-8')
assert not changed,changed
print(str(len(before))+' snapshotted gameplay/data files remain unchanged.')
iconRecord=O/'StarterIcon-Installed.json'
if iconRecord.exists():
 e=json.loads(iconRecord.read_text('utf-8'));p=R/e['target'];assert H(p)==e['afterSha256'];assert H(Path(str(p)+'.meta'))==e['metaSha256'];assert list(Image.open(p).size)==e['canvas']
 data=R/'Assets/Data/Items/Relics/Data_Relic_수호자의_방패.asset';assert H(data)==e['dataSha256']
 print('Starter shield icon PNG/meta/canvas and unchanged EquipmentData pass (13 production PNGs total).')
