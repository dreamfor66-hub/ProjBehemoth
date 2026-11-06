"""Read-only source palette/ROI diagnostics. Does not alter any original image."""
from pathlib import Path
import json,colorsys
from PIL import Image,ImageDraw,ImageFont,ImageOps
import numpy as np
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[2]
refs=ROOT/'Assets/Art/References/DarkestDungeonVisual'
b1=ROOT/'Docs/Production/ExistingArtMood-2026-11-01/Background/Before/Assets/Art/World/Angular/Restoration01/B1-Walls.png'
dd1=refs/'Images/01-DarkDungeonCombat.jpg';dd3=refs/'Images/03-ColdRuinsCombat.png';user=refs/'ProjectContext/B1-01-Original.png'
regions=[
 ('B1 unlit rear stone',b1,(747,280,813,340)),
 ('B1 floor',b1,(732,653,800,700)),
 ('B1 torch-facing stone (exclude holder)',b1,(542,365,550,415)),
 ('DD01 rear diagnostic',dd1,(320,59,336,72)),
 ('DD01 floor diagnostic',dd1,(427,183,447,197)),
 ('DD03 old ROI MIXES JAMB AND WOOD',dd3,(917,196,937,212)),
 ('DD03 visible rear stone face',dd3,(150,198,169,212)),
 ('DD03 rear stone shadow/mortar',dd3,(179,192,193,206)),
 ('DD03 floor away from figures',dd3,(1042,408,1075,425)),
 ('DD03 cyan window light core',dd3,(660,205,664,233)),
]
rows=[];font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
board=Image.new('RGB',(1500,260*len(regions)),(20,20,20));d=ImageDraw.Draw(board)
for i,(name,path,box) in enumerate(regions):
 im=Image.open(path).convert('RGB');crop=im.crop(box);a=np.asarray(crop,dtype=float);rgb=np.median(a.reshape(-1,3),axis=0)
 lin=rgb/255;lin=np.where(lin<=.04045,lin/12.92,((lin+.055)/1.055)**2.4)
 h,s,v=colorsys.rgb_to_hsv(*(rgb/255))
 rows.append(dict(name=name,source=str(path),boxXYXY=box,medianRGB=rgb.tolist(),linearY=float(lin@np.array([.2126,.7152,.0722])),medianRGB_HSV=[h*360,s,v],note='Single local diagnostic area. Material/lighting context matters; not a universal target.'))
 y=i*260;thumb=ImageOps.contain(im,(580,225));sx=thumb.width/im.width;sy=thumb.height/im.height
 board.paste(thumb,(10,y+25));bd=ImageDraw.Draw(board);bd.rectangle((10+box[0]*sx,y+25+box[1]*sy,10+box[2]*sx,y+25+box[3]*sy),outline='red',width=2)
 bd.text((610,y+12),name+' '+str(box),font=font,fill='white')
 zoom=ImageOps.contain(crop,(300,180),Image.Resampling.NEAREST);board.paste(zoom,(610,y+45))
 bd.rectangle((950,y+65,1070,y+185),fill=tuple(int(x) for x in rgb))
 bd.text((1090,y+75),'RGB '+str(rgb.astype(int).tolist()),font=font,fill='white')
 bd.text((1090,y+100),'Y '+str(round(rows[-1]['linearY'],4)),font=font,fill='white')
(HERE/'IndependentPalette-ROI.json').write_text(json.dumps(dict(limitation='Read-only ROI sampling of supplied screenshots/original B1. Unmatched camera, pixels, exposure and materials. No global brightness ratio inferred.',samples=rows),ensure_ascii=False,indent=2),encoding='utf-8')
board.save(HERE/'IndependentPalette-ROI.jpg',quality=95)
print(json.dumps(rows,ensure_ascii=False,indent=2))
