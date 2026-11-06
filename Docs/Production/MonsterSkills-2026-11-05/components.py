# Numeric alpha inspection only; never modifies artwork.
from PIL import Image
import numpy as np,sys
for path in sys.argv[1:]:
 im=Image.open(path); a=np.asarray(im.getchannel('A'))>12
 h,w=a.shape; regions=[]
 for y,x in zip(*np.nonzero(a)):
  if not a[y,x]:continue
  a[y,x]=False; stack=[(x,y)];count=0;left=right=x;top=bottom=y
  while stack:
   x,y=stack.pop();count+=1;left=min(left,x);right=max(right,x);top=min(top,y);bottom=max(bottom,y)
   for xx,yy in ((x-1,y),(x+1,y),(x,y-1),(x,y+1)):
    if 0<=xx<w and 0<=yy<h and a[yy,xx]:a[yy,xx]=False;stack.append((xx,yy))
  if count>=50:regions.append((count,(left,top,right+1,bottom+1)))
 print(path)
 for region in sorted(regions,reverse=True)[:8]:print(region)
