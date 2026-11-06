"""Read-only art audit. Writes ONLY documentation/evidence in this directory."""
from pathlib import Path
from collections import defaultdict,Counter,deque
from PIL import Image,ImageDraw,ImageFont,ImageOps
import json,re,hashlib,yaml
H=Path(__file__).resolve().parent;R=H.parents[3];A=R/'Assets'
H.mkdir(exist_ok=True);(H/'Boards').mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def rel(p):return str(Path(p).relative_to(R)).replace('\\','/')
gm={}
for p in A.rglob('*.meta'):
 t=p.read_text('utf-8',errors='replace');m=re.search(r'^guid: (\w+)',t,re.M)
 if m:gm[m[1]]=p.with_suffix('')
def asset(p):
 t=Path(p).read_text('utf-8');t=re.sub(r'^%.*\n','',t,flags=re.M);t=re.sub(r'^--- !u!\d+ &[-\d]+','---',t,flags=re.M);return yaml.safe_load(t)['MonoBehaviour']
def imagepath(g):
 p=gm.get(g)
 if p and p.suffix=='.asset':
  t=p.read_text('utf-8',errors='replace');refs=re.findall(r'guid: (\w+)',t)
  png=[gm.get(q) for q in refs if gm.get(q) and gm[q].suffix=='.png']
  if len(png)==1:return png[0]
 return p
def info(p):
 im=Image.open(p);m=Path(str(p)+'.meta').read_text('utf-8');get=lambda s:re.search(s,m,re.M).group(1) if re.search(s,m,re.M) else None
 return {'path':rel(p),'canvas':list(im.size),'mode':im.mode,'alphaBounds':im.convert('RGBA').getchannel('A').getbbox(),'sha256':sha(p),'metaSHA256':sha(str(p)+'.meta'),'spriteMode':get(r'^  spriteMode: (\d+)'),'filterMode':get(r'^    filterMode: (\d+)'),'maxTextureSize':get(r'^  maxTextureSize: (\d+)'),'pixelsToUnits':get(r'^  spritePixelsToUnits: (.+)'),'guid':get(r'^guid: (\w+)')}
contentPath=A/'Data/Data_GameContent_게임_콘텐츠_목록.asset';c=asset(contentPath);rows=[]
for group in ['equipment','perks','spells']:
 for link in c[group]:
  p=gm[link['guid']];d=asset(p);ip=imagepath(d.get('icon',{}).get('guid'))
  if not ip:continue
  item={'catalog':group,'category': 'Spells' if group=='spells' else ip.parent.name,'dataPath':rel(p),'dataSHA256':sha(p),'id':d.get('id'),'displayName':d.get('displayName'),'description':d.get('description'),'iconBinding':d.get('icon'),'icon':info(ip),'effectInputs':{k:v for k,v in d.items() if k not in ['textKeys','m_Name','m_ObjectHideFlags','m_CorrespondingSourceObject','m_PrefabInstance','m_PrefabAsset','m_GameObject','m_Enabled','m_EditorHideFlags','m_Script','m_EditorClassIdentifier','textOwnerGuid','id','displayName','description','icon']},'visualStatus':'PENDING_DIRECT_REVIEW'};rows.append(item)
(H/'CurrentContentInventory.json').write_text(json.dumps({'source':rel(contentPath),'sourceSHA256':sha(contentPath),'counts':dict(Counter(e['category'] for e in rows)),'rows':rows},ensure_ascii=False,indent=2),encoding='utf-8')
# Current serialized reachability, independent from the old audit's judgments.
roots=[A/'Scenes/MainGameScene.unity',A/'Scenes/OutGameScene.unity',contentPath];seen=set();queue=deque(roots);consumers=defaultdict(set)
while queue:
 p=queue.popleft()
 if p in seen:continue
 seen.add(p)
 if p.suffix not in ['.asset','.unity','.prefab','.mat','.controller','.overrideController']:continue
 try:t=p.read_text('utf-8')
 except Exception:continue
 for g in set(re.findall(r'guid: (\w+)',t)):
  q=gm.get(g)
  if q:consumers[q].add(p);queue.append(q)
ui=[];known={e['icon']['path'] for e in rows}
for p in sorted(seen):
 if p.suffix=='.png' and str(p).startswith(str(A/'Art/UI')):
  x=info(p);x['serializedConsumers']=[rel(q) for q in sorted(consumers[p])];x['catalogIcon']=x['path'] in known;x['visibilityCaveat']='Serialized reachability includes inactive legacy UI. Inspect current UI consumer hierarchy before declaring player-visible.';ui.append(x)
(H/'CurrentReachableUI.json').write_text(json.dumps({'roots':[rel(p) for p in roots],'reachableAssets':len(seen),'uiPngs':len(ui),'images':ui},ensure_ascii=False,indent=2),encoding='utf-8')
# Scene/prefab UI image hierarchy evidence; current inactive pages can be shown by game flow.
surface=[]
for p in sorted(q for q in seen if q.suffix in ['.unity','.prefab']):
 try:text=p.read_text('utf-8')
 except Exception:continue
 docs={};go={};tr={}
 for block in re.split(r'(?=^--- !u!)',text,flags=re.M):
  m=re.match(r'--- !u!(\d+) &([-\d]+)\n',block)
  if not m:continue
  cid,fid=map(int,m.groups());docs[fid]=(cid,block)
  if cid==1:
   n=re.search(r'^  m_Name: (.*)',block,re.M);active=re.search(r'^  m_IsActive: (\d+)',block,re.M);go[fid]={'name':n[1] if n else '', 'selfActive':active[1] if active else None}
  if cid in [4,224]:
   gid=re.search(r'^  m_GameObject: \{fileID: ([-\d]+)',block,re.M);parent=re.search(r'^  m_Father: \{fileID: ([-\d]+)',block,re.M);sz=re.search(r'^  m_SizeDelta: (.*)',block,re.M)
   if gid:tr[fid]={'go':int(gid[1]),'parent':int(parent[1]) if parent else 0,'sizeDelta':sz[1] if sz else None}
 go_to_tr={e['go']:k for k,e in tr.items()}
 for fid,(cid,block) in docs.items():
  m=re.search(r'^  m_Sprite: \{fileID: ([-\d]+), guid: (\w+)',block,re.M)
  if not m:continue
  ip=imagepath(m[2])
  if not ip or ip.suffix!='.png' or not str(ip).startswith(str(A/'Art/UI')):continue
  gid=re.search(r'^  m_GameObject: \{fileID: ([-\d]+)',block,re.M);gid=int(gid[1]) if gid else 0;tid=go_to_tr.get(gid);parts=[];states=[];cursor=tid
  while cursor and cursor in tr:
   g=go.get(tr[cursor]['go'],{});parts.append(g.get('name','?'));states.append(g.get('selfActive'));cursor=tr[cursor]['parent']
  surface.append({'asset':rel(p),'componentFileID':fid,'icon':rel(ip),'hierarchy':'/'.join(reversed(parts)),'selfActive':go.get(gid,{}).get('selfActive'),'activeFlagsFromSelfToRoot':states,'sizeDelta':tr.get(tid,{}).get('sizeDelta'),'visibilityCaveat':'Inactive menu/modal pages can become visible at runtime; inactive legacy alternatives need code/hierarchy confirmation.'})
(H/'CurrentUISurfaces.json').write_text(json.dumps(surface,ensure_ascii=False,indent=2),encoding='utf-8')
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',17);small=ImageFont.truetype('C:/Windows/Fonts/consola.ttf',14)
boards=[]
for category in ['Relics','Perks','Potions','Spells','Icons']:
 entries=sorted([e for e in rows if e['category']==category],key=lambda e:e['id'] or '')
 for off in range(0,len(entries),15):
  subset=entries[off:off+15];b=Image.new('RGB',(1650,1700),(13,14,15));d=ImageDraw.Draw(b);d.text((10,6),'CURRENT SOURCE DISPLAY SCALES 50 / 76 / 96 / 176 — NOT UNITY CAPTURE — '+category,font=font,fill='white')
  for i,e in enumerate(subset):
   x=(i%3)*550;y=(i//3)*330+40;d.text((x+10,y+4),e['id']+' / '+e['displayName'],font=font,fill=(230,227,212));d.text((x+10,y+32),Path(e['icon']['path']).name,font=small,fill=(160,160,152));im=Image.open(R/e['icon']['path']).convert('RGBA')
   for xx,s in [(10,50),(90,76),(200,96),(345,176)]:
    fit=ImageOps.contain(im,(s,s),Image.Resampling.LANCZOS);b.paste(fit,(x+xx+(s-fit.width)//2,y+85+(176-fit.height)//2),fit);d.text((x+xx,y+65),str(s),font=small,fill=(175,175,166))
   e['reviewBoard']='Boards/'+category+'-'+str(off//15+1)+'.jpg';e['reviewCell']=i+1
  name='Boards/'+category+'-'+str(off//15+1)+'.jpg';b.save(H/name,quality=96);boards.append({'path':name,'category':category,'entries':[e['id'] for e in subset]})
(H/'CurrentContentInventory.json').write_text(json.dumps({'source':rel(contentPath),'sourceSHA256':sha(contentPath),'counts':dict(Counter(e['category'] for e in rows)),'rows':rows},ensure_ascii=False,indent=2),encoding='utf-8')
(H/'Boards.json').write_text(json.dumps(boards,ensure_ascii=False,indent=2),encoding='utf-8')
scope=set([R/e['icon']['path'] for e in rows]+[R/e['dataPath'] for e in rows]+[R/e['path'] for e in ui]);scope.update([Path(str(p)+'.meta') for p in list(scope) if Path(str(p)+'.meta').exists()]);(H/'ReadOnly-StartHashes.json').write_text(json.dumps({rel(p):sha(p) for p in sorted(scope)},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'catalogRows':len(rows),'counts':dict(Counter(e['category'] for e in rows)),'boards':len(boards),'serializedReachableUI':len(ui),'sceneUISurfaces':len(surface),'extraGUI':len([e for e in ui if not e['catalogIcon']])},ensure_ascii=False))
