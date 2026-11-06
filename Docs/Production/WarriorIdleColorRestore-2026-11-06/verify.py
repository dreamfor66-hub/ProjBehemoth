"""Independent read-only pixel invariants; produces JSON evidence only."""
from pathlib import Path
from PIL import Image
import numpy as np,json,hashlib

OUT=Path(__file__).parent
ROOT=OUT.parents[2]
digest=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
prepared=json.loads((OUT/'Prepared.json').read_text(encoding='utf-8-sig'))
records=[]
for item in prepared['Targets']:
 before=np.asarray(Image.open(item['Backup']).convert('RGBA'))
 after=np.asarray(Image.open(item['Prepared']).convert('RGBA'))
 assert before.shape==after.shape
 assert np.array_equal(before[:,:,3],after[:,:,3]),'Alpha changed'
 ink=(np.max(before[:,:,:3],axis=2)<=48)&(before[:,:,3]>0)
 assert np.array_equal(before[:,:,:3][ink],after[:,:,:3][ink]),'Original ink RGB changed'
 assert np.array_equal(np.max(before[:,:,:3],axis=2)<=48,np.max(after[:,:,:3],axis=2)<=48),'Ink mask changed'
 assert digest(item['Target'])==digest(item['Backup']),'Production changed since backup; preserve designer edits'
 assert digest(item['Target']+'.meta')==digest(item['Backup']+'.meta')
 records.append(dict(target=item['Target'],beforeSha256=digest(item['Backup']),preparedSha256=digest(item['Prepared']),metaSha256=digest(item['Target']+'.meta'),alphaPixelsIdentical=True,inkRgbIdentical=True,inkMaskIdentical=True,dimensions=list(before.shape[:2][::-1]),changedRgbPixels=int(np.any(before[:,:,:3]!=after[:,:,:3],axis=2).sum())))
protected=json.loads((OUT.parent/'WarriorIdleLockedPose-2026-11-06/ProtectedHashes.json').read_text())
assert all(digest(ROOT/'Assets'/p)==h for p,h in protected.items())
result=dict(ok=True,method='Pointwise RGB material grade; no redraw, resampling or alpha change',targets=records,otherProtectedFilesUnchanged=len(protected))
(OUT/'Verification.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(result,indent=2))
