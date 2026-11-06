"""QA-only source compositing. Runtime tint simulation is not a production PNG edit."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import json,re
import numpy as np

O=Path(__file__).resolve().parent;R=O.parents[3]
j=json.loads((O/'Inventory.json').read_text(encoding='utf-8'))
entries={e['index']:e for e in j['entries']}
obj={e['asset']:e for e in j['roomObjectAssets']}
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',15)
gamut={}
for act in range(1,4):
    t=(R/f'Assets/Data/Presentation/Angular/B{act}.asset').read_text(encoding='utf-8-sig')
    m=re.search(r'objectIllumination: \{r: ([^,]+), g: ([^,]+), b: ([^,]+)',t)
    gamut[act]=[float(v) for v in m.groups()]

def geometry(asset,guid):
    txt=(R/asset).read_text(encoding='utf-8-sig')
    for block in re.split(r'^  - sprite:',txt,flags=re.M)[1:]:
        if f'guid: {guid}' not in block.split('\n',1)[0]:continue
        vals=re.findall(r'^      (x|y|width|height): ([^\n]+)',block,re.M)
        if len(vals)>=8:return dict((k,float(v)) for k,v in vals[:4]),dict((k,float(v)) for k,v in vals[4:8])
    return None

def simulate(im,tint,mode):
    if mode=='RAW SOURCE':return im.copy()
    ar=np.array(im);rgb=ar[...,:3].astype(float)/255.
    if mode=='RGB PRODUCT':rgb*=np.array(tint)
    else:
        rgb=np.where(rgb<=.04045,rgb/12.92,((rgb+.055)/1.055)**2.4)*np.array(tint)
        rgb=np.where(rgb<=.0031308,rgb*12.92,1.055*(rgb**(1/2.4))-.055)
    ar[...,:3]=np.clip(np.round(rgb*255),0,255).astype(np.uint8)
    return Image.fromarray(ar,'RGBA')

ids=[79,82,89,91,99,53,54,17,35,38,47,29,3,107,108,113,122,131,67,141,147,135]
outputs=[]
for ix in ids:
    e=entries[ix];im=Image.open(R/e['png']).convert('RGBA')
    role=e['roomObjectRoles'][0] if e['roomObjectRoles'] else None
    data=obj[role['asset']] if role else None
    g=geometry(role['asset'],e['guid']) if role else None
    board=Image.new('RGB',(1800,1425),(16,17,18));draw=ImageDraw.Draw(board)
    for act in range(1,4):
        bg=Image.open(O.parent/f'Runtime/Backgrounds/Screens/Final-Applied-B{act}-Base-Doors.jpg').convert('RGBA')
        wall=data and data['wallMounted']=='1'
        anchor=(.24,.29) if wall else (.70,.235)
        persp=.70+(.38-anchor[1])*1.45
        height=float(data['displayHeight']) if data else 360
        if g:
            bounds,foot=g;scale=height*persp*bg.height/1000./(im.height*bounds['height'])
            px=im.width*(foot['x']+foot['width']/2);py=im.height*(1-foot['y'])
        else:
            box=e['alpha180Box'];scale=height*persp*bg.height/1000./(box[3]-box[1]);px=(box[0]+box[2])/2;py=box[3]
        for k,mode in enumerate(['RAW SOURCE','RGB PRODUCT','LINEAR-LIGHT PRODUCT']):
            pic=simulate(im,gamut[act],mode)
            pic=pic.resize((round(pic.width*scale),round(pic.height*scale)),Image.Resampling.LANCZOS)
            scene=bg.copy();point=(bg.width*anchor[0],bg.height*(1-anchor[1]))
            scene.alpha_composite(pic,(round(point[0]-px*scale),round(point[1]-py*scale)))
            # A local context crop preserves original display pixels, unlike a zoomed asset icon.
            cx,cy=point[0],point[1]-height*persp*bg.height/1000./2
            crop=scene.crop((round(cx-300),round(cy-210),round(cx+300),round(cy+210))).convert('RGB')
            x=k*600;y=(act-1)*475
            board.paste(crop,(x,y+50))
            draw.text((x+8,y+3),f'{ix:03d} B{act} {mode}',font=font,fill='white')
            if k:draw.text((x+8,y+25),'RGB '+','.join(f'{v:.3f}' for v in gamut[act]),font=font,fill=(180,180,180))
    dst=O/'Review'/f'Tint-{ix:03d}.jpg';board.save(dst,quality=95)
    outputs.append({'index':ix,'png':e['png'],'board':str(dst),'placement':'Approximate original-data footprint/height and authored shared corner; no actor occlusion, contact shadow or doorway mesh. Color comparison only, not GameView.','role':role})
(O/'TintComposition.json').write_text(json.dumps({'productionEdits':False,'tints':gamut,'projectActiveColorSpace':1,'caveat':'Raw RGB-product and linear-light-product variants bracket the material/Canvas vertex-color transfer. Neither is claimed as the exact Unity screenshot; root actual GameView decides. Shared source PNG also appears untinted in popups. No texture colors were saved back to production.','outputs':outputs},ensure_ascii=False,indent=2),encoding='utf-8')
print('QA-only tint boards: '+str(len(outputs)))
