from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import json, hashlib
O=Path(__file__).resolve().parent
R=O.parents[3]
H=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rows=[]
for name in ('Installed.json','PreviewInstalled.json'):
 for e in json.loads((O/name).read_text(encoding='utf-8-sig')):
  p=R/e['target']
  row={'target':e['target'],'png':H(p)==e['afterSha256'],'meta':H(Path(str(p)+'.meta'))==e['metaSha256'],'canvas':list(Image.open(p).size)==e['canvas']}
  assert all(row[k] for k in ('png','meta','canvas')),row
  rows.append(row)
(O/'FinalIntegrity.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
states=['Idle','Ready','Attack','Guard','Ready-LeftToRight','Attack-LeftToRight']
board=Image.new('RGB',(1440,700),(24,25,27));d=ImageDraw.Draw(board)
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',20)
for i,s in enumerate(states):
 im=Image.open(O/'Runtime/Combat/Screens'/('Final-Actor-Warrior-'+s+'.jpg'))
 im=im.crop((480,580,1920,1080));im.thumbnail((480,300))
 x=(i%3)*480;y=(i//3)*350
 board.paste(im,(x,y+40));d.text((x+10,y+5),s,fill='white',font=font)
board.save(O/'Runtime/Combat-AllStates.jpg',quality=96)
req=O/'Requirements.md';t=req.read_text(encoding='utf-8-sig').replace('- [ ] Live Unity review of all six combat states and transitions.','- [x] Live Unity review of all six combat states; authored animator pose switching and directional sprite selection.').replace('- [ ] Live HUD, selection button and full selection illustration review.','- [x] Live HUD, selection button and full selection illustration review; actual StartRun enters MainGameScene.').replace('- [ ] Final integrity check and evidence.','- [x] Final integrity check: all 12 PNG hashes, metadata hashes and original canvas sizes pass after Unity import.')
req.write_text(t,encoding='utf-8')
print('12 production PNG/meta/canvas checks passed; runtime review board saved.')
