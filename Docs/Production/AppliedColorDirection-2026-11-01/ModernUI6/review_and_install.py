import argparse,hashlib,json,math
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
ROOT=Path('E:/Github/Proj_Behemoth');HERE=ROOT/'Docs/Production/AppliedColorDirection-2026-11-01/ModernUI6'
INV=json.loads((HERE/'Inventory.json').read_text(encoding='utf-8-sig'))
SHA=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
def fit(im,size):
 im=im.convert('RGBA');s=min(size[0]/im.width,size[1]/im.height);im=im.resize((round(im.width*s),round(im.height*s)),Image.Resampling.LANCZOS);out=Image.new('RGBA',size,(0,0,0,0));out.alpha_composite(im,((size[0]-im.width)//2,(size[1]-im.height)//2));return out
def selected():return [json.loads((HERE/f"Selected-{j['id']}-v1.json").read_text()) for j in INV]
def prepare():
 (HERE/'Staged').mkdir(exist_ok=True);(HERE/'Review').mkdir(exist_ok=True)
 sel=selected();(HERE/'Selected.json').write_text(json.dumps(sel,indent=2),encoding='utf-8');font=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',17);small=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',14);paths=[]
 for page in range(2):
  im=Image.new('RGB',(1180,780),(16,17,17));d=ImageDraw.Draw(im);d.text((12,10),'SOURCE COMPOSITE ONLY - original / revised at 176, 76, 96, 50 pixels. Current project references at right.',font=font,fill=(220,217,206))
  for ri,j in enumerate(sel[page*3:page*3+3]):
   inv=next(x for x in INV if x['id']==j['id']);old=Image.open(HERE/'Before'/inv['targetPNG']).convert('RGBA');new=fit(Image.open(j['source']),tuple(inv['canvas']));new.save(HERE/'Staged'/Path(inv['targetPNG']).name);y=50+ri*240;d.text((12,y),j['id'],font=font,fill=(222,215,199))
   placements=[(12,176,old,'original176'),(200,176,new,'revised176'),(400,76,old,'old76'),(488,76,new,'new76'),(585,96,old,'old96'),(693,96,new,'new96'),(815,50,old,'old50'),(880,50,new,'new50')]
   for x,n,src,label in placements:
    tile=Image.new('RGBA',(n,n),(26,26,25,255));tile.alpha_composite(fit(src,(n,n)));im.paste(tile.convert('RGB'),(x,y+25+(176-n)//2));d.text((x,y+208),label,font=small,fill=(180,180,170))
   for k,(folder,name) in enumerate([('Perks','HeavyWeapon'),('Relics','GuardianBell')]):
    tile=Image.new('RGBA',(96,96),(26,26,25,255));tile.alpha_composite(fit(Image.open(ROOT/f'Assets/Art/UI/Items2D/{folder}/T_UI_Icon_{name}.png'),(96,96)));im.paste(tile.convert('RGB'),(965+k*108,y+55))
  p=HERE/'Review'/f'Compare-{page+1}.jpg';im.save(p,quality=96);paths.append(str(p))
 (HERE/'Review-Boards.json').write_text(json.dumps(paths,indent=2));print(json.dumps(paths))
def install():
 sel=selected()
 for inv in INV:
  p=ROOT/inv['targetPNG'];assert SHA(p)==inv['sourceSHA256'];assert SHA(str(p)+'.meta')==inv['metaSHA256'];assert SHA(ROOT/inv['consumerData'])==inv['consumerSHA256']
 out=[]
 for inv in INV:
  j=next(x for x in sel if x['id']==inv['id']);p=ROOT/inv['targetPNG'];im=Image.open(HERE/'Staged'/p.name);assert im.size==tuple(inv['canvas']) and im.mode=='RGBA';im.save(p);assert SHA(str(p)+'.meta')==inv['metaSHA256'];out.append({**inv,'generatedSource':j['source'],'installedSHA256':SHA(p),'installedCanvas':list(im.size),'selectedKey':j['key'],'method':'Builtin imagegen selective color/light edit; uniform fit/padding only; generated alpha preserved','runtimeStatus':'Root-owned actual reward/shop/HUD verification pending'})
 (HERE/'Installed.json').write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')
 start=json.loads((HERE/'AllModern-StartHashes.json').read_text());changed=[p for p,s in start.items() if SHA(ROOT/p)!=s];assert set(changed)=={j['targetPNG'] for j in INV}
 checks={'installedCount':len(out),'actualPNGChecks':[{'id':j['id'],'PNG':Image.open(ROOT/j['targetPNG']).format=='PNG','canvasPreserved':list(Image.open(ROOT/j['targetPNG']).size)==j['canvas'],'metaPreserved':SHA(str(ROOT/j['targetPNG'])+'.meta')==j['metaSHA256'],'consumerDataPreserved':SHA(ROOT/j['consumerData'])==j['consumerSHA256'],'hashChanged':SHA(ROOT/j['targetPNG'])!=j['sourceSHA256']} for j in out],'modernPNGTotal':len(start),'changedPNG':changed,'unchangedOtherCount':len(start)-len(changed),'allPass':True};assert all(all(v for k,v in j.items() if k!='id') for j in checks['actualPNGChecks']);(HERE/'Installation-Verification.json').write_text(json.dumps(checks,indent=2));print(json.dumps({'installed':len(out),'otherModernUnchanged':len(start)-len(changed),'allPass':True}))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--install',action='store_true');a=p.parse_args();install() if a.install else prepare()
