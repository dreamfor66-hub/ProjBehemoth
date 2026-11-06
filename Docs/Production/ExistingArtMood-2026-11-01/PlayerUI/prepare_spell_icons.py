"""Frame generated paintings to 512px canvases for fixed-size UI. No repainting.

Unity installation/import settings and semantic SpellData bindings are applied by
the scoped editor installer. This script never changes gameplay data or meta.
"""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,shutil,argparse
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3]
p=argparse.ArgumentParser();p.add_argument('--install',action='store_true');args=p.parse_args()
rows=json.loads((HERE/'SpellIconSelection.json').read_text('utf-8'));report=[]
board=Image.new('RGB',(1000,140*len(rows)),(23,25,26));d=ImageDraw.Draw(board);font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',17);sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
for i,row in enumerate(rows):
 target=ROOT/row['originalTarget'];backup=HERE/'Before'/row['originalTarget'];backup.parent.mkdir(parents=True,exist_ok=True)
 if not backup.exists():shutil.copy2(target,backup);shutil.copy2(Path(str(target)+'.meta'),Path(str(backup)+'.meta'))
 old=Image.open(backup).convert('RGBA');painting=Image.open(row['source']).convert('RGBA')
 # Aspect matches the existing fixed-rect UI, while replacing the old 32px import.
 size=(512,round(512*old.height/old.width));scale=min(size[0]/painting.width,size[1]/painting.height);painting=painting.resize((round(painting.width*scale),round(painting.height*scale)),Image.Resampling.LANCZOS)
 normalized=Image.new('RGBA',size,(0,0,0,0));normalized.paste(painting,((size[0]-painting.width)//2,(size[1]-painting.height)//2));ready=HERE/'Ready'/Path(row['target']).name;normalized.save(ready)
 if args.install:shutil.copyfile(ready,target)
 assert Path(str(target)+'.meta').read_bytes()==Path(str(backup)+'.meta').read_bytes()
 report.append({**row,'sourceSha256':sha(Path(row['source'])),'beforeSha256':sha(backup),'readySha256':sha(ready),'beforeMetaSha256':sha(Path(str(backup)+'.meta')),'originalCanvas':list(old.size),'newCanvas':list(size),'uniformFraming':True,'installedPainting':args.install,'unityImportAndBinding':'PENDING'})
 d.text((8,i*140+8),row['spellId'],font=font,fill=(217,213,200))
 for painting,box,x in [(old,(80,80),255),(normalized,(80,80),455),(normalized,(128,128),695)]:
  painting=painting.copy();painting.thumbnail(box);board.paste(painting,(x+(box[0]-painting.width)//2,i*140+5+(130-painting.height)//2),painting)
board.save(HERE/'SpellIcons-SourceReview.jpg',quality=95)
(HERE/'SpellIcons-Prepared.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps({'count':len(rows),'installedPaintings':args.install,'pending':'Unity importer, four GUID-preserving renames and semantic SpellData bindings'}))
