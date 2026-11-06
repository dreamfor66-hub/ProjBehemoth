from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import json
O=Path(__file__).resolve().parent
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',20)
rows=json.loads((O/'Prepared.json').read_text('utf-8'))[:6]
board=Image.new('RGB',(1800,2760),(30,32,35));d=ImageDraw.Draw(board)
for i,e in enumerate(rows):
 for j in range(2):
  p=(O/'Before'/e['key']/Path(e['target']).name) if j==0 else Path(e['ready'])
  im=Image.open(p).convert('RGBA');im.thumbnail((900,405))
  x=j*900;y=i*460
  board.paste(im,(x,y+30),im)
  d.text((x+10,y+5),e['key']+(' ORIGINAL' if j==0 else ' NEW'),font=font,fill='white')
board.save(O/'Framing-Review.jpg',quality=95)
