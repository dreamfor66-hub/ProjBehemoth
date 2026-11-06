from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import json,sys
O=Path(__file__).resolve().parent;g=json.loads((O/'Generation.json').read_text('utf-8'))
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',22)
out=Image.new('RGB',(1800,1000),(30,32,35))
for i,e in enumerate(g):
 if e['key'] in ('Portrait','Selection'):continue
 im=Image.open(O/'Inputs'/(e['key']+'.png') if '--original' in sys.argv else e['source']).convert('RGBA');board=Image.new('RGBA',im.size,(30,32,35,255));board.alpha_composite(im);d=ImageDraw.Draw(board)
 for x in range(0,im.width,100):d.line((x,0,x,700),fill=(80,90,90));d.text((x,30),str(x),font=font,fill='white')
 for y in range(0,700,100):d.line((0,y,im.width,y),fill=(80,90,90));d.text((30,y),str(y),font=font,fill='white')
 board=board.crop((0,0,im.width,700));board.thumbnail((590,440))
 j=['Idle','Guard','Ready','Attack','ReadyLeftToRight','AttackLeftToRight'].index(e['key']);x=j%3*600;y=j//3*500
 out.paste(board,(x,y+35));ImageDraw.Draw(out).text((x,y),e['key'],font=font,fill='white')
out.save(O/('Original-Head-Coordinates.jpg' if '--original' in sys.argv else 'Head-Coordinates.jpg'),quality=96)
