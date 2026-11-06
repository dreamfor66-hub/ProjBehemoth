from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import hashlib,json,shutil
S=Path(__file__).parent;P=S.parents[3]
names=['길위의노마법사','노마법사의수정지팡이','노마법사의펼친책','예약받는짐꾼','버려진호위용병','이름돌의순례자','금니의도박꾼']
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rows=[]
for name in names:
    for pose in ['Front','Side','Rear']:
        target=P/f'Assets/Art/World/Exploration/T_Sprite_Character_{name}_{pose}.png'
        assert target.exists(),target
        before=S/'Before'/target.relative_to(P);before.parent.mkdir(parents=True,exist_ok=True)
        for src,dst in [(target,before),(Path(str(target)+'.meta'),Path(str(before)+'.meta'))]:
            if not dst.exists():shutil.copyfile(src,dst)
        assert sha(target)==sha(before),'Preserve concurrent designer change'
        im=Image.open(before).convert('RGBA');alpha=im.getchannel('A').point(lambda a:255 if a>=180 else 0);box=alpha.getbbox();margin=12
        box=(max(0,box[0]-margin),max(0,box[1]-margin),min(im.width,box[2]+margin),min(im.height,box[3]+margin))
        crop=S/'Inputs'/f'{name}-{pose}.png';crop.parent.mkdir(exist_ok=True);im.crop(box).save(crop)
        rows.append(dict(key=f'{name}-{pose}',subject=name,pose=pose,target=target.relative_to(P).as_posix(),before=str(before),input=str(crop),crop=list(box),canvas=list(im.size),beforeSha256=sha(before),metaSha256=sha(Path(str(target)+'.meta'))))
(S/'Scope.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',19)
for index,name in enumerate(names,1):
    board=Image.new('RGB',(1500,860),(32,33,36));d=ImageDraw.Draw(board)
    for j,r in enumerate(x for x in rows if x['subject']==name):
        im=Image.open(r['input']).convert('RGBA');im.thumbnail((485,800),Image.Resampling.LANCZOS);x=j*500
        board.paste(im,(x+(500-im.width)//2,45+(800-im.height)//2),im);d.text((x+8,8),r['key'],font=font,fill=(230,230,222))
    board.save(S/f'Original-{index}.jpg',quality=94)
print('21 original PNG/meta backed up, seven original triplet review boards prepared; no production art changed')
