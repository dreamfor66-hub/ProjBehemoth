from pathlib import Path
import json,hashlib,shutil,datetime
from PIL import Image
r=Path('E:/Github/Proj_Behemoth');d=r/'Docs/Production/DDDrawingDirection-2026-11-01';a=r/'Docs/Production/AppliedColorDirection-2026-11-01/Runtime'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
rows=[]
for manifest in sorted(d.glob('*/Installed.json')):
 for x in json.loads(manifest.read_text('utf-8')):
  p=r/x['target'];rows.append(dict(group=manifest.parent.name,key=x['key'],target=x['target'],pngMatches=sha(p)==x['afterSha256'],metaPreserved=sha(Path(str(p)+'.meta'))==x['metaSha256'],canvasPreserved=list(Image.open(p).size)==x['canvas']))
(d/'InstalledIntegrity.json').write_text(json.dumps(rows,indent=2,ensure_ascii=False),encoding='utf-8')
changed=[];frozen=json.loads((d/'FrozenOtherCharacters.json').read_text('utf-8'))
for x in frozen:
 p=r/x['path']
 if not p.exists() or sha(p)!=x['sha256']:changed.append(x['path'])
f=dict(checked=len(frozen),changed=len(changed),paths=changed,verifiedUtc=datetime.datetime.now(datetime.timezone.utc).isoformat())
(d/'FrozenOtherCharacters-Verified.json').write_text(json.dumps(f,indent=2,ensure_ascii=False),encoding='utf-8')
assert len(rows)==131 and all(all(x[k] for k in ['pngMatches','metaPreserved','canvasPreserved']) for x in rows)
assert not changed
for mode in ['Backgrounds','world','npcs','objects','events','merchant-monster']:
 out=d/'Runtime'/mode;out.mkdir(exist_ok=True);shutil.copy2(a/mode/'AppliedReview.txt',out/'Review.txt')
selected={'Backgrounds':['Final-Applied-B1-Base-Player-Doors.jpg','Final-Applied-B1-Data_RoomTheme_잊힌서약실.jpg'],'world':['Final-World-Data_RoomObject_상자-1-Used.jpg'],'merchant-monster':['Final-Monster-가시등 시련수-Ready.jpg'],'events':['Final-Event-QuietPrayer-Opening.jpg','Final-Event-RecoveryCutpurse-Opening.jpg','Final-Event-Banner-Opening.jpg']}
for mode,names in selected.items():
 out=d/'Runtime'/mode/'Screens';out.mkdir(exist_ok=True)
 for name in names:
  src=a/mode/'Screens'/name
  if not src.exists():raise FileNotFoundError(src)
  shutil.copy2(src,out/name)
print(json.dumps(dict(installed=len(rows),protected=f),ensure_ascii=True))
