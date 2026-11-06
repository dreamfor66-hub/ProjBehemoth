"""Read-only installation integrity. Does not author/modify any game assets."""
from pathlib import Path
import json,hashlib,datetime
from PIL import Image
stage=Path(__file__).parent
project=stage.parents[2]
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def entries(p):
    obj=read(p)
    return obj if isinstance(obj,list) else obj.get('entries',[obj])
def get(row,*keys):
    for key in keys:
        if key in row:return row[key]
rows=[]
for category,groups in [('Backgrounds',['B1Rooms/Installation.json','B2/Installed.json','B3/Installed.json']),('Actors',['Actors/Warrior-Idle-Installed.json','Warrior/Installed.json','Barbarian/Installed.json','Wizard/Installed.json','Rogue/Installed.json','Samurai/Installed.json','Monk/Installed.json'])]:
    for group in groups:
        for r in entries(stage/group):
            path=get(r,'target','path')
            if not path:continue
            rows.append(dict(category=category,path=path,manifest=group,expected=get(r,'afterSha256','afterSHA256','installedSha256'),meta=get(r,'metaSha256','metaSHA256'),canvas=r.get('canvas'),keptOriginal=r.get('keptOriginal',False)))
protected=read(stage/'Rogue/ProtectedFrontRoles.json')
for r in protected:
    rows.append(dict(category='Actors',path=r['target'],manifest='Rogue/ProtectedFrontRoles.json',expected=r['beforeSha256'],meta=r['metaSha256'],canvas=r['canvas'],keptOriginal=True))
rootBefore={r['path']:r['sha256'] for r in read(stage/'Root/BeforeManifest.json')}
for name,source in [('Walls',project/'Docs/Production/ArtReset-2026-11-01/B1-ColorOnly.png'),('Forward',stage/'Root/Ready/B1-Forward.png'),('Left',stage/'Root/Ready/B1-Left.png'),('Right',stage/'Root/Ready/B1-Right-Occluded.png')]:
    path=f'Assets/Art/World/Angular/Restoration01/B1-{name}.png'
    rows.append(dict(category='Backgrounds',path=path,manifest='Root/FinalInstalled.json',expected=sha(source),meta=rootBefore[path+'.meta'],canvas=[1672,941],keptOriginal=False))
# The first root Idle record predates consolidated meta/canvas fields.
idle=next(r for r in rows if r['manifest']=='Actors/Warrior-Idle-Installed.json')
idle['meta']=sha(stage/'Actors/Before'/Path(idle['path']+'.meta'))
for r in rows:
    p=project/r['path'];actual=sha(p);meta=sha(Path(str(p)+'.meta'));canvas=list(Image.open(p).size)
    r.update(actualSha256=actual,actualMetaSha256=meta,actualCanvas=canvas,pngMatches=actual==r['expected'],metaUnchanged=meta==r['meta'] if r['meta'] else None,canvasMatches=canvas==r['canvas'] if r['canvas'] else None)
    if not r['meta']:raise ValueError('Missing before meta evidence '+r['path'])
unique={r['path']:r for r in rows}
assert len(unique)==len(rows),'Duplicate installation manifest entries'
summary={c:dict(roles=sum(r['category']==c for r in rows),changed=sum(r['category']==c and not r['keptOriginal'] for r in rows),kept=sum(r['category']==c and r['keptOriginal'] for r in rows)) for c in ['Backgrounds','Actors']}
failures=[r for r in rows if not r['pngMatches'] or not r['metaUnchanged'] or r['canvasMatches'] is False]
result=dict(checkedUTC=datetime.datetime.now(datetime.timezone.utc).isoformat(),scope='Backgrounds and six player classes only; world/monster/UI work remains separate',summary=summary,failures=failures,entries=rows)
(stage/'InstalledIntegrity.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
(stage/'Root/FinalInstalled.json').write_text(json.dumps([r for r in rows if r['manifest']=='Root/FinalInstalled.json'],ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(summary=summary,failures=len(failures)),ensure_ascii=False))
if failures:raise SystemExit(1)
