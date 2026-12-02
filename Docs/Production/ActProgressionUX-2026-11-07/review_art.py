import json
from pathlib import Path
from PIL import Image,ImageDraw
p=Path(__file__).parent
entries=json.loads((p/'ArtInstallation.json').read_text(encoding='utf-8'))
out=Image.new('RGB',(1200,((len(entries)+7)//8)*180),(104,104,104));draw=ImageDraw.Draw(out)
for i,entry in enumerate(entries):
    im=Image.open(p.parents[2]/entry['path']).convert('RGBA');im.thumbnail((140,150))
    out.paste(im,(i%8*150+(150-im.width)//2,i//8*180+3),im)
    draw.text((i%8*150+5,i//8*180+157),str(i),fill='white')
out.save(p/'Installed-Art-QA.jpg')
