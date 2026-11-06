"""Read-only production audit. Writes evidence boards/state docs only; never art/assets."""
import json, hashlib, re
from pathlib import Path
from collections import Counter
from PIL import Image, ImageDraw, ImageFont, ImageOps
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[3]
ASSETS=ROOT/'Assets'
M=HERE.parent/'Monsters'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
inv=read(M/'Inventory.json')
delegates={x['monster'] for f in ['Delegate-B2B3.json','Delegate-LoreBosses.json'] for x in read(M/f)}
ready={x['target']:x for x in read(M/'ReadyManifest.json')}
baseline={x['path']:x for x in read(M/'FullBeforeManifest.json')}
accepted={'납골당의 종','실인형','실짜는 공작부인','움직이는 갑옷','고블린사냥꾼','흡혈박쥐','가면 성가수','잿불 왕','재의 대사제','공허의 눈','숯불 도롱뇽','향로 망령','철니 미믹'}
rows=[]
for actor in inv:
 if actor['monster'] in delegates: continue
 for role,link in actor['roles'].items():
  p=link['png']; current=sha(ASSETS/p); r=ready.get(p)
  status='original-reviewed-maintain-candidate' if actor['monster'] in accepted else 'original-no-approved-staged-painting'
  if r: status='installed-matches-ready' if current==r['sha256'] else 'draft-staged-not-installed'
  rows.append(dict(monster=actor['monster'],role=role,path=p,status=status,currentSha256=current,originalSha256=baseline[p]['sha256'],candidate=r))
extra=[]
for state,key in [('ready','ec0866c8-b80c-479c-919f-cc7ebe8235de'),('attack','548edc30-6bb1-40e5-add4-b88a9fb37a6a'),('dead','1c87011e-6c56-4d75-a826-9421d3c51c94'),('stunned','1b617c19-2b2c-4006-aaf3-c7f8ca48d5bc')]:
 monster='폭풍의 대붕' if state=='stunned' else '수정 등딱지'
 p=Path('C:/Users/user/.codex/generated_images/01a1951d-1377-7631-bee1-057ac7b858de')/('exec-'+key+'.png')
 extra.append(dict(monster=monster,state=state,source=str(p),sha256=sha(p),status='generated-draft-not-staged-not-installed',review='Source-only inspection after resumption; no geometry/composed acceptance. Substantial broad shapes but some paper grain remains; reconsider only after background lock.'))
protected=[]
for actor in inv:
 if actor['monster'] in delegates: continue
 paths={actor['data'],actor['animation']}
 for link in actor['roles'].values():
  paths.add(link['png']+'.meta')
  if link.get('wrapper'): paths.update([link['wrapper'],link['wrapper']+'.meta'])
 for p in paths:
  if p in baseline and (ASSETS/p).exists(): protected.append(dict(path=p,unchanged=sha(ASSETS/p)==baseline[p]['sha256']))
unique={r['path']:r for r in rows}
snapshot=dict(status='PAUSED by user: background mood first, then actors, then objects, relic/perk UI last',mainSpecies=len({r['monster'] for r in rows}),uniquePng=len(unique),counts=dict(Counter(r['status'] for r in unique.values())),roles=rows,unstagedGeneratedDrafts=extra,protectedFiles=protected,protectedChanged=[r for r in protected if not r['unchanged']],runtimeVerified=False)
(M/'MainProductionSnapshot-Paused.json').write_text(json.dumps(snapshot,ensure_ascii=False,indent=2),encoding='utf-8')
lines=['# 몬스터 주 담당 생산 중지 스냅샷','',snapshot['status'],'',f"주 담당 {snapshot['mainSpecies']}종 / {snapshot['uniquePng']}고유 PNG. 현재 실파일 해시로 분류: `"+str(snapshot['counts'])+'`.','',f"보호 데이터/메타 대조 {len(protected)}건, 차이 {len(snapshot['protectedChanged'])}건. 실제 GameView 최종 검수 없음.",'','기존 Installation.json은 과거 설치 기록이다. 현재 상태는 이 시점의 실제 파일 해시를 ReadyManifest와 비교한 본 스냅샷을 우선한다. 원본 Before/와 모든 생성본/초안은 유지했다. 재개 직후 생성·설치·자동 staging 스크립트는 실행하지 않았다.','','|몬스터|역할|상태|PNG|','|---|---|---|---|']
lines += [f"|{r['monster']}|{r['role']}|{r['status']}|{r['path']}|" for r in rows]
lines += ['','## 마지막 생성됐으나 staging/설치되지 않은 네 초안','']+[f"- {r['monster']} {r['state']}: `{r['source']}`" for r in extra]
lines += ['','수정 등딱지 Ready/Attack/Dead와 대붕 Stunned의 마지막 생성 결과는 복구 확인했다. 원화만 열어보았고, 새 배경 기준의 합성·Unity 자세/약점·발접촉 검수는 하지 않았다. 다른 미선정 출력들은 생성 폴더에 그대로 남는다. 종토끼 등의 `original-no-approved-staged-painting`은 생성 여부 자체를 단정하지 않으며, 승인·선정표에 연결된 준비본이 없다는 뜻이다.','','분담17종은 본 스냅샷에서 제외했다. Delegate-B2B3.json 및 Delegate-LoreBosses.json 담당 기록을 합쳐야 전체235 PNG 상태가 된다.']
(M/'MainProductionSnapshot-Paused.md').write_text('\n'.join(lines),encoding='utf-8')
names=[('Relics','StarterWarrior'),('Relics','GuardianBell'),('Relics','AegisBattery'),('Relics','SpellEcho'),('Relics','LongDragon'),('Relics','TomeEnchantFire'),('Relics','IronFortress'),('Perks','Vitality'),('Perks','BoilingBlood'),('Perks','ThreeElements'),('Perks','ManaFlow'),('Perks','HeavyWeapon')]
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',16)
board=Image.new('RGB',(1200,len(names)*218+48),(17,18,18));d=ImageDraw.Draw(board)
d.text((16,10),'READ-ONLY source scale evidence: 76 HUD / 96 run HUD / 176 reward; not Unity capture',font=font,fill='white')
samples=[]
for i,(cat,name) in enumerate(names):
 p=ASSETS/'Art/UI/Items2D'/cat/('T_UI_Icon_'+name+'.png');im=Image.open(p).convert('RGBA');y=48+i*218
 d.text((16,y+8),cat+' / '+name,font=font,fill='white')
 for j,s in enumerate([76,96,176]):
  x=300+j*280;im2=ImageOps.contain(im,(s,s),Image.Resampling.LANCZOS)
  # Full source canvas, no alpha-tight crop: production preserveAspect uses imported full single Sprite.
  board.paste(im2,(x+(176-im2.width)//2,y+24+(176-im2.height)//2),im2)
  d.text((x,y+2),str(s)+'x'+str(s),font=font,fill=(170,170,160))
 meta=p.with_suffix('.png.meta').read_text(encoding='utf-8')
 samples.append(dict(path=str(p.relative_to(ASSETS)),canvas=im.size,alphaBounds=im.getchannel('A').getbbox(),sha256=sha(p),guid=re.search(r'^guid: (\w+)',meta,re.M)[1],spriteMode=re.search(r'^  spriteMode: (\d+)',meta,re.M)[1],pivot=re.search(r'^  spritePivot: (.+)',meta,re.M)[1],filterMode=re.search(r'^    filterMode: (\d+)',meta,re.M)[1]))
board.save(HERE/'DeferredUI-SourceScale.jpg',quality=95)
(HERE/'DeferredUI-SourceEvidence.json').write_text(json.dumps(samples,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(counts=snapshot['counts'],protectedCount=len(protected),protectedChanges=len(snapshot['protectedChanged']),board=str(HERE/'DeferredUI-SourceScale.jpg')),ensure_ascii=False))
