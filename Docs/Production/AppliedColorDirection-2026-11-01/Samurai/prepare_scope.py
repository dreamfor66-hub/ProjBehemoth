from pathlib import Path
from PIL import Image, ImageDraw
import json, hashlib, shutil

O=Path(__file__).resolve().parent
R=O.parents[3]
catalog=json.loads((R/'Docs/Production/WorldRenewal-2026-11-01/GlobalPlayerOutgameAssets.json').read_text(encoding='utf-8-sig'))
actor=next(c for c in catalog['characters'] if c['index']==3)
roles={k:actor['images'][k] for k in ['Selection','Card','Portrait / Front','idle','ready','attack','guard']}
roles['HUD']='Assets/Art/UI/Portraits/Angular/T_UI_Portrait_Samurai.png'
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
rows=[]
board=Image.new('RGB',(1600,2000),(23,24,25));draw=ImageDraw.Draw(board)
for i,(role,t) in enumerate(roles.items()):
    p=R/t;b=O/'Before'/t;b.parent.mkdir(parents=True,exist_ok=True)
    if not b.exists():shutil.copy2(p,b)
    m=Path(str(p)+'.meta');bm=Path(str(b)+'.meta')
    if not bm.exists():shutil.copy2(m,bm)
    im=Image.open(b).convert('RGBA')
    box=im.getchannel('A').point(lambda a:255 if a>=180 else 0).getbbox()
    r={'role':role,'target':t,'original':str(b),'canvas':im.size,'alpha180Box':box,'beforeSha256':sha(b),'metaSha256':sha(bm),'alphaRange':im.getchannel('A').getextrema()}
    if role in ['idle','ready','attack','guard']:
        c=O/'CropInputs'/Path(t).name;c.parent.mkdir(parents=True,exist_ok=True);im.crop(box).save(c);r['inputCrop']=str(c)
        pic=im.crop(box)
    else:pic=im.copy()
    pic.thumbnail((780,460),Image.Resampling.LANCZOS)
    x=(i%2)*800+(800-pic.width)//2;y=(i//2)*500+30
    board.paste(pic,(x,y),pic);draw.text(((i%2)*800+10,(i//2)*500+8),role,fill='white')
    rows.append(r)
(O/'Scope.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
board.save(O/'Original-Review.jpg',quality=95)
print(json.dumps(rows))
