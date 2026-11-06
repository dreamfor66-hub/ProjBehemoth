from PIL import Image,ImageDraw
from pathlib import Path
O=Path(__file__).resolve().parent;(O/'Review').mkdir(exist_ok=True)
for key in ['Dog002','Dog003','Dog004','Dog005']:
 src=O/'Generated'/('Dog003-InitialHalo.png' if key=='Dog003' else key+'.png')
 im=Image.open(src).convert('RGBA')
 white=Image.new('RGB',im.size,'white');white.paste(im,mask=im.getchannel('A'));white.save(O/'Review'/f'Extraction-{key}.png')
 print(key,im.size,im.getchannel('A').getextrema())

