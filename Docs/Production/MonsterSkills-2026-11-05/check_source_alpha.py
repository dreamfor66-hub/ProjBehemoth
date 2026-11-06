from PIL import Image
from pathlib import Path
import sys
for item in sys.argv[1:]:
 p=Path(item); im=Image.open(p).convert('RGBA'); a=im.getchannel('A'); w,h=im.size
 print(p.name, im.size, 'corners',[a.getpixel(pt)for pt in [(0,0),(w-1,0),(0,h-1),(w-1,h-1)]], 'empty center max',a.crop((int(w*.8),int(h*.7),int(w*.95),int(h*.9))).getextrema()[1])
 for i in range(5):
  crop=a.crop((i%3*w//3,i//3*h//2,(i%3+1)*w//3,(i//3+1)*h//2))
  print(i,crop.point(lambda x:255 if x>12 else 0).getbbox())
