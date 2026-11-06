from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import hashlib,json,shutil
stage=Path(__file__).parent;project=stage.parents[3]
job=json.loads((stage/'Selected-v1.json').read_text(encoding='utf-8-sig'))
target=project/job['target'];before=stage/'Before/AdventurerCamp.png';source=Path(job['source'])
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
meta=Path(str(target)+'.meta');assert sha(meta)==sha(stage/'Before/AdventurerCamp.png.meta')
im=Image.open(source).convert('RGB');canvas=Image.open(before).size
assert im.width==im.height
if im.size!=canvas:im=im.resize(canvas,Image.Resampling.LANCZOS)
ready=stage/'Ready.png';im.save(ready)
assert sha(target)==sha(before) or sha(target)==sha(ready),'Preserve unexpected concurrent edit'
shutil.copyfile(ready,target)
result=dict(**job,beforeSha256=sha(before),afterSha256=sha(target),metaSha256=sha(meta),canvas=list(canvas),status='Actual production PNG installed; actual popup check pending',method='Built-in imagegen; uniform mechanical resize only if needed')
(stage/'Installed.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',20)
board=Image.new('RGB',(1500,550),(24,24,27));d=ImageDraw.Draw(board)
for j,(p,label) in enumerate([(before,'BEFORE: active pixel popup'),(target,'AFTER: installed painted popup'),(project/'Assets/Art/World/Exploration/T_UI_Room_B1_Camp.png','Current installed camp room')]):
    x=j*500;im=Image.open(p).convert('RGB');im.thumbnail((490,490),Image.Resampling.LANCZOS);board.paste(im,(x+(500-im.width)//2,35+(490-im.height)//2));d.text((x+8,5),label,font=font,fill=(228,228,220))
board.save(stage/'SourceComparison.jpg',quality=94)
print(json.dumps(result,ensure_ascii=False))
