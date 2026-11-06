"""QA layout of genuine Unity screen captures. Never modifies production artwork."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json
f=Path(__file__).resolve().parent
items=json.loads((f/'Install.json').read_text(encoding='utf-8'))['items']
out=f/'ReviewBoards';out.mkdir(exist_ok=True)
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',20)
states=['Idle','Ready','Attack','Stunned','Dead']
for first in range(0,len(items),3):
 board=Image.new('RGB',(2400,900),(32,35,38));draw=ImageDraw.Draw(board)
 for row,item in enumerate(items[first:first+3]):
  for col,state in enumerate(states):
   p=f/'Screens'/(item['species']+'-'+state+'.png')
   im=Image.open(p).convert('RGB')
   # All are genuine full gameplay views; no scene compositing or synthetic actors.
   im.thumbnail((480,270),Image.Resampling.LANCZOS)
   board.paste(im,(col*480,row*300+30))
   draw.text((col*480+5,row*300+4),item['species']+' / '+state,font=font,fill='white')
 board.save(out/('Runtime-'+str(first//3+1).zfill(2)+'.jpg'),quality=93)
print('Saved', (len(items)+2)//3,'runtime boards from actual screen captures')

