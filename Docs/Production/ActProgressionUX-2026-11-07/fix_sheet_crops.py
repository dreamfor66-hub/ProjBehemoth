import json
from pathlib import Path
from PIL import Image
p=Path(__file__).parent
for file in p.glob('Generation-[0-9]*.json'):
    job=json.loads(file.read_text(encoding='utf-8'));rows=job.get('rows',1)
    image=Image.open(job['source']).convert('RGBA');a=image.getchannel('A')
    occupied=[sum(v>64 for v in a.crop((0,y,a.width,y+1)).getdata())>8 for y in range(a.height)]
    gaps=[];start=None
    for y,full in enumerate(occupied+[True]):
        if not full and start is None:start=y
        if full and start is not None:
            if start>image.height*.025 and y<image.height*.975 and y-start>=3:gaps.append((start,y))
            start=None
    gaps=sorted(sorted(gaps,key=lambda g:g[1]-g[0],reverse=True)[:rows-1])
    if len(gaps)!=rows-1:raise ValueError(f'Cannot identify row split {file.name}: {gaps}')
    cuts=[0]+[(x+y)//2 for x,y in gaps]+[image.height]
    job['rowCuts']=cuts;columnCuts=[];cols=job.get('columns',3)
    for row in range(rows):
        band=a.crop((0,cuts[row],a.width,cuts[row+1]));gaps=[];start=None
        for x in range(band.width+1):
            full=x==band.width or sum(v>64 for v in band.crop((x,0,x+1,band.height)).getdata())>4
            if not full and start is None:start=x
            if full and start is not None:
                if start>band.width*.02 and x<band.width*.98 and x-start>=3:gaps.append((start,x))
                start=None
        count=2 if file.stem in ['Generation-7','Generation-40','Generation-42'] and row==1 else cols
        gaps=sorted(sorted(gaps,key=lambda g:g[1]-g[0],reverse=True)[:count-1])
        manual={'Generation-12':[[0,630,1261],[0,616,1261]],'Generation-29':[[0,615,1312],[0,555,1312]],'Generation-41':[[0,800,1792]]}
        if file.stem in manual:columnCuts.append(manual[file.stem][row]);continue
        if len(gaps)!=count-1:
            print('Retaining authored equal columns',file.name,row)
            columnCuts.append([round(c*image.width/cols) for c in range(cols+1)]);continue
        columnCuts.append([0]+[(x+y)//2 for x,y in gaps]+[image.width])
    job['columnCuts']=columnCuts;file.write_text(json.dumps(job,ensure_ascii=False,indent=2),encoding='utf-8')
    print(file.name,image.size,cuts,columnCuts)
