from pathlib import Path
from PIL import Image
import re,json,shutil
R=Path('E:/Github/Proj_Behemoth');O=R/'Docs/Production/AppliedColorDirection-2026-11-01/Root';evidence=[]
for act in ['B2','B3']:
 path='Assets/Data/Presentation/Angular/'+act+'.asset';p=R/path;current=p.read_text('utf-8');original=(O/'Before'/path).read_text('utf-8')
 block=re.search(r'  openingPlacement:\n(.*?)  floorObjectCorners:',original,re.S).group(1)
 vals=[dict((k,float(v)) for k,v in re.findall(r'(x|y|width|height): ([\d.Ee+-]+)',b)) for b in block.split('  - serializedVersion: 2')[1:]]
 frames=[]
 for d,rect in zip(['Forward','Left','Right'],vals):
  img='Assets/Art/World/Angular/Backdrops/'+act+'-'+d+'.png';before=R/'Docs/Production/AppliedColorDirection-2026-11-01'/act/'Before'/img
  old=Image.open(before);new=Image.open(R/img);a=old.getchannel('A').point(lambda x:255 if x>=180 else 0).getbbox();b=new.getchannel('A').point(lambda x:255 if x>=180 else 0).getbbox();w,h=old.size;nw,nh=new.size
  sx=rect['width']/((a[2]-a[0])/w);sy=rect['height']/((a[3]-a[1])/h);ox=rect['x']-a[0]/w*sx;oy=rect['y']-(1-a[3]/h)*sy
  frame={'x':ox+b[0]/nw*sx,'y':oy+(1-b[3]/nh)*sy,'width':(b[2]-b[0])/nw*sx,'height':(b[3]-b[1])/nh*sy};frames.append(frame)
  evidence.append({'asset':path,'direction':d,'originalAuthored':rect,'originalPhysicalTransform':[sx,sy,ox,oy],'sourceAlpha180Before':a,'sourceAlpha180After':b,'newAuthored':frame})
 oldblock='  openingPlacement:\n'+block+'  floorObjectCorners:'
 if oldblock not in current:raise RuntimeError('Preserve changed authored layout: '+path)
 replacement='  openingPlacement:\n'+''.join('  - serializedVersion: 2\n'+''.join('    '+k+': '+format(v,'.10g')+'\n' for k,v in f.items()) for f in frames)+'  floorObjectCorners:'
 p.write_text(current.replace(oldblock,replacement,1),encoding='utf-8')
path='Assets/Data/Presentation/RoomThemes/Data_RoomTheme_잊힌서약실.asset';p=R/path;backup=O/'Before'/path;backup.parent.mkdir(parents=True,exist_ok=True)
if not backup.exists():shutil.copy2(p,backup)
t=p.read_text('utf-8');actblock=re.search(r'  acts:\n(.*?)  wallMarks:',t,re.S).group(1);guids=re.findall(r'guid: ([a-f0-9]+)',actblock)
if guids!=['6230db0b1e29ad145bfd7753e8baf787']*3:raise RuntimeError('Preserve user theme binding changes')
for name in ['B2_서약실','B3_서약실']:
 g=re.search('guid: ([a-f0-9]+)',(R/('Assets/Art/World/Angular/RoomThemes/T_UI_Room_'+name+'.png.meta')).read_text()).group(1)
 at=actblock.find('guid: 6230db0b1e29ad145bfd7753e8baf787',actblock.find('guid: 6230db0b1e29ad145bfd7753e8baf787')+1)
 actblock=actblock[:at]+actblock[at:].replace('guid: 6230db0b1e29ad145bfd7753e8baf787','guid: '+g,1)
t=re.sub(r'  acts:\n.*?  wallMarks:','  acts:\n'+actblock+'  wallMarks:',t,flags=re.S).replace('  useFloorLighting: 1','  useFloorLighting: 0');p.write_text(t,encoding='utf-8')
(O/'BackgroundBindingEvidence.json').write_text(json.dumps(evidence,indent=2),encoding='utf-8');print('Six door mounting rectangles retargeted to preserve original physical canvas transforms; oath now uses3 baked act paintings, no duplicate tint. Derived contours pending existing Editor preparation.')
