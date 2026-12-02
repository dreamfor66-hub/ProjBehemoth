"""QA contact sheets only: identical fixed screen crops/scales, no art edits."""
from PIL import Image,ImageDraw
from pathlib import Path
O=Path(__file__).resolve().parent
roi=(600,700,1450,1080)
cells=[('Before / Idle',O/'Before/Idle.png'),('After / Idle',O/'After/Idle.png'),('Existing / Ready',O/'After/Ready-RightToLeft.png'),('Existing / Attack',O/'After/Attack-RightToLeft.png'),('Existing / Guard',O/'After/Guard.png')]
b=Image.new('RGB',(1700,1230),(30,29,28));d=ImageDraw.Draw(b)
for i,(label,path) in enumerate(cells):
 x=(i%2)*850;y=(i//2)*410
 d.text((x+12,y+10),label,fill=(235,225,205))
 b.paste(Image.open(path).crop(roi),(x,y+30))
b.save(O/'Play-Comparison.png')
cells=[(s+' / '+v,O/'After'/f'{s}-{v}.png')for v in ['LeftToRight','TopToBottom','BottomToTop']for s in ['Ready','Attack']]
b=Image.new('RGB',(1700,1230),(30,29,28));d=ImageDraw.Draw(b)
for i,(label,path)in enumerate(cells):
 x=(i%2)*850;y=(i//2)*410
 d.text((x+12,y+10),label,fill=(235,225,205));b.paste(Image.open(path).crop(roi),(x,y+30))
b.save(O/'Play-Directions.png')
