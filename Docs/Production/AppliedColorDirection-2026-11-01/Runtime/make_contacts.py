"""QA contact sheets of actual Unity GameView captures; never edits production art."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import sys
root=Path(__file__).parent
folder=root/sys.argv[1]
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
files=sorted((folder/'Screens').glob('*.jpg'))
for start in range(0,len(files),6):
    board=Image.new('RGB',(1920,780),(28,28,30))
    draw=ImageDraw.Draw(board)
    for j,p in enumerate(files[start:start+6]):
        x=(j%3)*640;y=(j//3)*390
        im=Image.open(p).convert('RGB');im.thumbnail((640,360),Image.Resampling.LANCZOS)
        board.paste(im,(x+(640-im.width)//2,y+25))
        draw.text((x+6,y+3),p.stem.removeprefix('Final-'),font=font,fill=(225,225,220))
    board.save(folder/f'Contact-{start//6+1}.jpg',quality=93)
print(f'{len(files)} actual Unity screenshots, {(len(files)+5)//6} boards')
