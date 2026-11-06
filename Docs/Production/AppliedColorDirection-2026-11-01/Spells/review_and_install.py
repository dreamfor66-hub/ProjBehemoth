import argparse, hashlib, json, math, re, shutil
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
ROOT=Path('E:/Github/Proj_Behemoth')
HERE=ROOT/'Docs/Production/AppliedColorDirection-2026-11-01/Spells'
INV=json.loads((HERE/'Inventory.json').read_text(encoding='utf-8-sig'))
SHA=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
def fit(im,size):
    im=im.convert('RGBA'); s=min(size[0]/im.width,size[1]/im.height)
    im=im.resize((round(im.width*s),round(im.height*s)),Image.Resampling.LANCZOS)
    out=Image.new('RGBA',size,(0,0,0,0));out.alpha_composite(im,((size[0]-im.width)//2,(size[1]-im.height)//2));return out
def read_selected(final=False):
    if final:return json.loads((HERE/'Selected.json').read_text(encoding='utf-8-sig'))
    arr=[]
    for p in sorted(HERE.glob('Selected-*-v*.json')):
        j=json.loads(p.read_text(encoding='utf-8-sig'));j['variant']=p.stem.split('-')[-1];arr.append(j)
    return arr
def boards(final=False):
    sel=read_selected(final);outdir=HERE/'Review';outdir.mkdir(exist_ok=True)
    staged=HERE/'Staged';staged.mkdir(exist_ok=True)
    font=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',17)
    small=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',14)
    refpaths=[ROOT/'Assets/Art/UI/Items2D/Perks/T_UI_Icon_HeavyWeapon.png',ROOT/'Assets/Art/UI/Items2D/Relics/T_UI_Icon_GuardianBell.png']
    refs=[Image.open(p).convert('RGBA') for p in refpaths]
    screen=Image.open(ROOT/'Docs/Production/AppliedColorDirection-2026-11-01/Runtime/Backgrounds/Screens/Final-Applied-B1-Base-Player-Doors.jpg').convert('RGB')
    result=[]
    for page in range(math.ceil(len(sel)/4)):
        chunk=sel[page*4:page*4+4];im=Image.new('RGB',(1120,80+len(chunk)*220),(15,16,16));d=ImageDraw.Draw(im)
        d.text((15,10),'SOURCE COMPOSITE ONLY - not a Unity capture | old binding / 50 / 76 / 96 / 176 / current item reference',font=font,fill=(219,216,204))
        for ri,j in enumerate(chunk):
            inv=next(x for x in INV if x['id']==j['id']);y=65+ri*220
            p=Path(j['source']);new=fit(Image.open(p),(512,512));new.save(staged/f"{j['id']}-{j.get('variant','selected')}.png")
            old=Image.open(ROOT/inv['currentResolvedPNG']).convert('RGBA')
            d.text((14,y+7),j['id']+' '+j.get('variant','selected'),font=font,fill=(222,215,197))
            positions=[(210,76,old,'current binding'),(320,50,new,'50'),(400,76,new,'76'),(500,96,new,'96'),(620,176,new,'176')]
            for x,size,src,label in positions:
                tile=Image.new('RGBA',(size,size),(24,25,24,255));tile.alpha_composite(fit(src,(size,size)));im.paste(tile.convert('RGB'),(x,y+28+(176-size)//2));d.text((x,y+198),label,font=small,fill=(177,177,170))
            for k,r in enumerate(refs):
                tile=Image.new('RGBA',(96,96),(24,25,24,255));tile.alpha_composite(fit(r,(96,96)));im.paste(tile.convert('RGB'),(825+k*110,y+68))
            # A 96px UI tile on the actual new room, not a claim of actual engine integration.
            tile=screen.copy();tile.thumbnail((180,120));im.paste(tile,(825,y+168));mini=fit(new,(50,50));im.paste(mini,(950,y+165),mini)
        path=outdir/f"{'Final' if final else 'Candidates'}-{page+1}.jpg";im.save(path,quality=95);result.append(str(path))
    (HERE/('Final-Boards.json' if final else 'Candidate-Boards.json')).write_text(json.dumps(result,indent=2),encoding='utf-8');print(json.dumps(result))
def install():
    selected=read_selected(True);assert len(selected)==16 and len({x['id'] for x in selected})==16
    # Complete all guards before changing any production PNG.
    for inv in INV:
        p=ROOT/inv['intendedPNG']
        if inv['newPNG']: assert not p.exists(),str(p)+' unexpectedly exists'
        else:
            assert SHA(p)==inv['intendedBeforeSHA256'],str(p)+' changed since backup'
            assert SHA(str(p)+'.meta')==inv['intendedMetaSHA256'],str(p)+'.meta changed'
    manifest=[]
    for inv in INV:
        j=next(x for x in selected if x['id']==inv['id']);p=ROOT/inv['intendedPNG'];img=fit(Image.open(j['source']),(512,512));assert img.getextrema()[3][0]==0
        img.save(p)
        row={**inv,'generatedSource':j['source'],'selectedKey':j['key'],'installedSHA256':SHA(p),'installedCanvas':list(img.size),'installedMode':img.mode,'method':'Builtin independent imagegen; uniform resize and transparent padding only; alpha preserved','agentChangedMeta':False,'runtimeStatus':'Root must import512/Bilinear/uncompressed, rebind SpellData.icon, and inspect actual UI'}
        if not inv['newPNG']:assert SHA(str(p)+'.meta')==inv['intendedMetaSHA256']
        assert row['installedSHA256']!=inv['intendedBeforeSHA256'];manifest.append(row)
    (HERE/'Installed.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps({'installed':len(manifest),'existingMetaPreserved':11,'newPNGs':5}))
if __name__=='__main__':
    a=argparse.ArgumentParser();a.add_argument('--final',action='store_true');a.add_argument('--install',action='store_true');args=a.parse_args()
    if args.install:install()
    else:boards(args.final)
