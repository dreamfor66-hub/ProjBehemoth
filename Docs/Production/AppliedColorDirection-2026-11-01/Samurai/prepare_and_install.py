"""Mechanical framing/crops/QA only. The selected imagegen PNGs supply every color edit."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import json, hashlib, shutil, sys
import numpy as np

O = Path(__file__).resolve().parent
R = O.parents[3]
scope = json.loads((O / 'Scope.json').read_text(encoding='utf-8-sig'))
selected = json.loads((O / 'Selected.json').read_text(encoding='utf-8-sig'))
font = ImageFont.truetype('C:/Windows/Fonts/consola.ttf', 15)
rear = {'idle', 'ready', 'attack', 'guard'}
review = O / 'Review'
review.mkdir(exist_ok=True)

def sha(p):
    return hashlib.sha256(Path(p).read_bytes()).hexdigest()

def bounds(im):
    return im.getchannel('A').point(lambda a: 255 if a >= 180 else 0).getbbox()

def neutral(im):
    bg = Image.new('RGBA', im.size, (26, 27, 28, 255))
    bg.alpha_composite(im)
    return bg.convert('RGB')

def luminance(im):
    ar = np.asarray(im.convert('RGBA'))
    rgb = ar[..., :3].astype(float) / 255
    linear = np.where(rgb <= .04045, rgb / 12.92, ((rgb + .055) / 1.055) ** 2.4)
    y = linear @ np.array([.2126, .7152, .0722])
    vals = y[(ar[..., 3] >= 180) & (ar[..., :3].max(axis=2) > 25)]
    return {'nonblackOpaqueMedianY': float(np.median(vals)), 'nonblackOpaqueP90Y': float(np.percentile(vals, 90))}

results = []
for s in selected:
    e = next(e for e in scope if e['target'] == s['target'])
    old = Image.open(e['original']).convert('RGBA')
    src = Image.open(s['source']).convert('RGBA')
    a = e['alpha180Box']
    size = tuple(e['canvas'])
    out = Image.new('RGBA', size)
    if s['role'] in rear:
        b = bounds(src)
        scale = min((a[2]-a[0])/(b[2]-b[0]), (a[3]-a[1])/(b[3]-b[1]))
        fit = src.crop(b)
        fit = fit.resize((round(fit.width*scale), round(fit.height*scale)), Image.Resampling.LANCZOS)
        xy = (round((a[0]+a[2]-fit.width)/2), a[3]-fit.height)
        method = 'Uniform alpha-bounds framing into original authored actor bounds; horizontal center and lower boundary aligned. No nonuniform scaling.'
    else:
        scale = min(size[0]/src.width, size[1]/src.height)
        fit = src.resize((round(src.width*scale), round(src.height*scale)), Image.Resampling.LANCZOS)
        xy = ((size[0]-fit.width)//2, (size[1]-fit.height)//2)
        method = 'Uniform whole-canvas framing/padding; original image crop retained.'
    out.alpha_composite(fit, xy)
    ready = O / 'Ready' / e['target']
    ready.parent.mkdir(parents=True, exist_ok=True)
    if s.get('keepOriginal'):
        shutil.copy2(e['original'],ready)
        out=old.copy()
        method='Original approved selection kept byte-identical after direct visual review; no generation or re-encoding.'
    else:
        out.save(ready)
    b = bounds(out)
    drift = max(abs(x-y)/d for x,y,d in zip(a,b,[size[0],size[1],size[0],size[1]]))
    aa = np.asarray(old.getchannel('A')) >= 180
    bb = np.asarray(out.getchannel('A')) >= 180
    iou = float((aa & bb).sum() / max(1,(aa | bb).sum()))
    if s['role'] in rear:
        assert drift <= .023, (s['role'], drift)
    assert sha(str(R/e['target'])+'.meta') == e['metaSha256']
    results.append({'role':s['role'], 'target':e['target'], 'source':s['source'], 'canvas':size,
        'beforeSha256':e['beforeSha256'], 'afterSha256':sha(ready), 'sourceSha256':sha(s['source']),
        'metaSha256':e['metaSha256'], 'metaUnchanged':True, 'mechanicalFraming':method,
        'uniformScale':scale, 'keptOriginal':s.get('keepOriginal',False), 'beforeAlpha180Box':a, 'afterAlpha180Box':b,
        'maxNormalizedBoundsDrift':drift, 'alpha180IoU':iou,
        'beforeValues':luminance(old), 'afterValues':luminance(out),
        'runtimeStatus':'Pending root actual Unity pose, HUD and outgame verification; source boards are not runtime acceptance.'})
    board = Image.new('RGB', (1600, 475), (16, 17, 18))
    draw = ImageDraw.Draw(board)
    for k,(im,label) in enumerate([(old,'ORIGINAL'),(out,'APPLIED COLOR')]):
        pic = neutral(im.crop(a) if s['role'] in rear else im)
        pic.thumbnail((780, 430), Image.Resampling.LANCZOS)
        board.paste(pic, (k*800+(800-pic.width)//2, 35))
        draw.text((k*800+8, 8),s['role']+' / '+label,font=font,fill='white')
    board.save(review/(s['role']+'-Prepared-Compare.jpg'),quality=95)
    if s['role'] in rear:
        board = Image.new('RGB', (1440, 1280), (16,17,18))
        draw = ImageDraw.Draw(board)
        for act in range(1,4):
            bgpath = O.parent / ('Runtime/Backgrounds/Screens/Final-Applied-B%d-Base-Doors.jpg'%act)
            bg = Image.open(bgpath).convert('RGBA')
            for k,(im,label) in enumerate([(old,'ORIGINAL'),(out,'APPLIED COLOR')]):
                scene = bg.copy()
                body = im.crop(a)
                scale2 = bg.height*.64/body.height
                body = body.resize((round(body.width*scale2),round(body.height*scale2)), Image.Resampling.LANCZOS)
                scene.alpha_composite(body,(round((bg.width-body.width)/2+bg.width*.045),round(bg.height*.47)))
                scene = scene.convert('RGB'); scene.thumbnail((715,395),Image.Resampling.LANCZOS)
                board.paste(scene,(k*720,act*420-390))
                draw.text((k*720+8,act*420-415),f'B{act} {s["role"]} {label} - SOURCE COMPOSITION',font=font,fill='white')
        board.save(review/(s['role']+'-3Act-SourceComposition.jpg'),quality=95)

e = next(e for e in scope if e['role'] == 'HUD')
p = next(e for e in results if e['role'] == 'portrait')
out = Image.open(O/'Ready'/p['target']).convert('RGBA').crop((55,20,425,390))
assert out.size == tuple(e['canvas'])
ready = O/'Ready'/e['target'];ready.parent.mkdir(parents=True,exist_ok=True);out.save(ready)
results.append({'role':'HUD','target':e['target'],'source':p['target'],'sourceSha256':p['afterSha256'],
    'authoritativeCropLTRB':[55,20,425,390],'canvas':out.size,'beforeSha256':e['beforeSha256'],
    'afterSha256':sha(ready),'metaSha256':e['metaSha256'],'metaUnchanged':sha(str(R/e['target'])+'.meta')==e['metaSha256'],
    'method':'Exact original designer crop from corrected WorldPortrait. No separate generation or painting.',
    'runtimeStatus':'Pending root actual Unity HUD verification.'})
board=Image.new('RGB',(800,415),(16,17,18))
board.paste(neutral(Image.open(e['original']).convert('RGBA')),(12,35));board.paste(neutral(out),(412,35))
ImageDraw.Draw(board).text((8,8),'ORIGINAL HUD / SAME SOURCE CORRECTED HUD',font=font,fill='white')
board.save(review/'HUD-Prepared-Compare.jpg',quality=95)
(O/'Prepared.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
if '--install' in sys.argv:
    for e in results:
        dst=R/e['target']
        assert sha(dst)==e['beforeSha256'],('Concurrent production edit, stop',e['target'])
        assert sha(str(dst)+'.meta')==e['metaSha256']
        if not e.get('keptOriginal'):
            shutil.copy2(O/'Ready'/e['target'],dst)
        assert sha(dst)==e['afterSha256']
        assert sha(str(dst)+'.meta')==e['metaSha256']
        e['installed']=not e.get('keptOriginal',False)
    (O/'Installed.json').write_text(json.dumps({'method':'Six built-in imagegen color-only edits; mechanical framing and exact portrait HUD crop. Approved Selection byte-identical keep. No raster color/alpha brush scripts.','entries':results},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'prepared':len(results),'installed':'--install' in sys.argv,'framing':[(e['role'],e.get('maxNormalizedBoundsDrift'),e.get('alpha180IoU')) for e in results]}))
