import json,shutil,hashlib,sys
from pathlib import Path
from PIL import Image
folder=Path(__file__).parent;root=folder.parents[2]
plans=json.loads((folder/'ArtPlan.json').read_text(encoding='utf-8'))
requested={int(x)for x in sys.argv[1:]}
manifest=folder/'ArtInstallation.json'
installed=json.loads(manifest.read_text(encoding='utf-8')) if manifest.exists() else []
for p in plans:
    index=p['index'];spec=folder/f'Generation-{index}.json'
    if requested and index not in requested:continue
    if not spec.exists():continue
    job=json.loads(spec.read_text(encoding='utf-8'));source=Path(job['source']);im=Image.open(source).convert('RGBA')
    dest=folder/'Generated'/f'{index:02d}-{source.stem}.png';dest.parent.mkdir(exist_ok=True)
    if not dest.exists():shutil.copy2(source,dest)
    count=len(p['paths']);cols=job.get('columns',min(3,count));rows=job.get('rows',(count+cols-1)//cols)
    for n,filename in enumerate(p['paths']):
        original=Path(filename);backup=folder/'BeforeArt'/original.relative_to(root/'Assets')
        if original.exists() and not backup.exists():backup.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(original,backup)
        cell=n+job.get('startCell',0)
        cuts=job.get('rowCuts',[round(r*im.height/rows) for r in range(rows+1)])
        columnCuts=job.get('columnCuts',[[round(c*im.width/cols) for c in range(cols+1)]for r in range(rows)])[cell//cols]
        box=(columnCuts[cell%cols],cuts[cell//cols],columnCuts[cell%cols+1],cuts[cell//cols+1])
        frame=im.crop(box);bounds=frame.getchannel('A').getbbox()
        if not bounds:raise ValueError('empty generated cell')
        if frame.getchannel('A').getextrema()[0]>0:raise ValueError('opaque generated background')
        frame=frame.crop(bounds);size=Image.open(backup).size if backup.exists() else tuple(job.get('canvas',[512,640]));frame.thumbnail((int(size[0]*.92),int(size[1]*.92)),Image.Resampling.LANCZOS)
        canvas=Image.new('RGBA',size);canvas.alpha_composite(frame,((size[0]-frame.width)//2,int((size[1]-frame.height)*.65)))
        canvas.save(original)
        relative=str(original.relative_to(root));installed=[entry for entry in installed if entry['path']!=relative]
        installed.append({'path':relative,'source':str(dest),'cell':cell,'sha256':hashlib.sha256(original.read_bytes()).hexdigest()})
    if index==21:
        # The departed merchant's bags are independent artwork; do not synthesize a cropped live body as aftermath.
        pass
(folder/'ArtInstallation.json').write_text(json.dumps(installed,ensure_ascii=False,indent=2),encoding='utf-8')
print(len(installed),'independent editable PNG paintings installed')
