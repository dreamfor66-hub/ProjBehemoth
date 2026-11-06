"""Semantic data/GUID/import validation after the explicit Editor UI binding step."""
from pathlib import Path
import json,re,hashlib,datetime
import yaml
from PIL import Image
stage=Path(__file__).parent;project=stage.parents[2]
def unity(p):return yaml.safe_load('\n'.join(p.read_text(encoding='utf-8-sig').splitlines()[3:]))['MonoBehaviour']
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
audit=json.loads((stage/'Spells/Inventory.json').read_text(encoding='utf-8-sig'))
rows=[]
for row in audit:
    data=row['spellDataPath'];current=unity(project/data);before=unity(stage/'BeforeUiBindings'/data)
    path=f"Assets/Art/UI/Icons/Items/T_UI_Icon_{current['id']}.png";image=project/path;meta=Path(str(image)+'.meta')
    guid=re.search(r'^guid: (.+)$',meta.read_text(encoding='utf-8-sig'),re.M)[1]
    oldmeta=stage/'BeforeUiBindings'/Path(path+'.meta');priorguid=re.search(r'^guid: (.+)$',oldmeta.read_text(encoding='utf-8-sig'),re.M)[1]
    changed=[k for k in set(before)|set(current) if before.get(k)!=current.get(k)]
    settings=yaml.safe_load(meta.read_text(encoding='utf-8-sig'))['TextureImporter']
    size=Image.open(image).size
    rows.append(dict(id=current['id'],data=data,png=path,sha256=sha(image),guid=guid,bindingsMatch=current['icon'].get('guid')==guid,guidPreserved=guid==priorguid,
        changedDataFields=changed,onlyIconChanged=set(changed)<= {'icon'},canvas=list(size),fullPaintedResolution=min(size)>=512,
        bilinear=settings['textureSettings']['filterMode']==1,uncompressed=next(s for s in settings['platformSettings'] if s['buildTarget']=='DefaultTexturePlatform')['textureCompression']==0,textureIsSprite=settings['textureType']==8))
failures=[r for r in rows if not all(r[k] for k in ['bindingsMatch','guidPreserved','onlyIconChanged','fullPaintedResolution','bilinear','uncompressed','textureIsSprite'])]
result=dict(checkedUTC=datetime.datetime.now(datetime.timezone.utc).isoformat(),scope='16 active spell icons; gameplay data fields preserved except explicit icon identity corrections',entries=rows,failures=failures)
(stage/'UiBindingIntegrity.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(spells=len(rows),failures=len(failures)),ensure_ascii=False))
if failures:raise SystemExit(1)
