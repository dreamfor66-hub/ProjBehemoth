from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json
HERE=Path(__file__).resolve().parent
jobs=json.loads((HERE/'Jobs.json').read_text(encoding='utf-8'))
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
groups=list(dict.fromkeys(j['monster'] for j in jobs))
for start in range(0,len(groups),2):
 board=Image.new('RGB',(1500,600),(27,27,29));d=ImageDraw.Draw(board)
 for row,monster in enumerate(groups[start:start+2]):
  for col,j in enumerate([q for q in jobs if q['monster']==monster]):
   im=Image.open(j['referenced_image_paths'][0]).convert('RGBA');bbox=im.getchannel('A').point(lambda x:255 if x>32 else 0).getbbox();im=im.crop(bbox);im.thumbnail((240,270),Image.Resampling.LANCZOS);board.paste(im,(col*250+(250-im.width)//2,row*300+25+(270-im.height)//2),im);d.text((col*250+2,row*300+2),j['key'],font=font,fill=(225,225,225))
 out=HERE/'Inputs'/f'Contact{start//2+1}.jpg';out.parent.mkdir(exist_ok=True);board.save(out,quality=94)
print('Built 7 unedited source contact boards')
