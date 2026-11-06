"""Freeze current P1 sources/protected data and author color-only generation requests."""
from pathlib import Path
import json,hashlib,shutil,re
from PIL import Image
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[3];ASSETS=ROOT/'Assets'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
rows=read(HERE.parent/'MonsterAudit/FirstColorCandidates.json')
inv={r['monster']:r for r in read(ROOT/'Docs/Production/ExistingArtMood-2026-11-01/Monsters/Inventory.json')}
order=['해 우상','종토끼','뱀 수문장','왕관 거신','재 가고일','경종 사냥개','쌍두 문지기','철갑 사마귀','폭풍 해파리','거울나방','미궁 스핑크스','겨울의 일각수','일식의 키메라','철니 미믹']
materials={
'해 우상':'Original gold metal remains identifiable muted gold/bronze, but its broad unlit faces are much lower, desaturated brown-gold/charcoal reflections with only a few small matte gold highlights. Existing cream cloth has medium pale-gray shadow planes, not glowing white. No metal redesign.',
'종토끼':'White fur stays white fur: medium pale-gray/neutral shadow planes occupy more of its existing broad fur planes, and only small existing upper lit planes remain ivory-white. Reduce the broad cream glare of the face/body/limbs without changing a single tuft. Original gold bell becomes lower-value muted matte gold. Keep exact eye color, pupil, mouth and facial expression unchanged.',
'뱀 수문장':'Pale olive/cream snake skin stays pale skin but its broad unlit planes become subdued gray-olive, with limited medium cream upper planes. Gold jewelry becomes muted matte lower-value gold with few highlights. Preserve every stripe and coil.',
'왕관 거신':'Existing pale green-gray metal armor stays green-gray metal, but lower its large unlit plates to medium-dark neutral green-gray/charcoal, with restrained upper planes. Gold helmet/emblem remain muted matte gold, not flat yellow. Keep every plate shape unchanged.',
'재 가고일':'Original olive-gray stone remains stone: lower its broad unlit chest/arms/legs/face planes to dark low-saturation gray with limited medium-gray upper planes. No extra cracks or stone facets. Existing wing membrane remains darker.',
'경종 사냥개':'Original pale gray-green fur becomes quieter lower-value gray-green on its existing large shadow planes. Preserve a few subdued medium-gray upper planes, and existing eye/bell focal contrast without enlarging any black eye shapes. Gold bell lower and matte.',
'쌍두 문지기':'Original olive skin stays olive skin; substantially lower the broad unlit chest/belly/arm/leg planes to subdued dark gray-olive while keeping some medium gray-olive planes readable. No black tattoos, dirt, stone texture, new anatomy lines or facial changes. Existing brown leather and stone weapon stay subdued.',
'철갑 사마귀':'Original olive chitin becomes lower-value subdued gray-olive on its broad unlit planes. Ivory blade material remains bone-ivory but its shadow faces become pale medium gray, with small limited ivory highlights rather than uniformly bright whole blades. No change to blade curve or limb geometry.',
'폭풍 해파리':'Existing blue-gray hat and cyan-blue tentacles retain their blue identity but broad unlit planes become dark desaturated blue-gray. Keep only the existing small eye/lightning light accents bright. No new glow or extra light marks.',
'거울나방':'Existing cream fur and cream wing motifs stay cream but existing shadow planes become subdued pale gray, leaving fewer small upper ivory areas. Navy wing remains low-value muted navy. Preserve exact motif shapes, tuft count and face.',
'미궁 스핑크스':'Original cream mane/paws/chest remain pale material but lower their existing unlit planes to subdued pale-gray/stone-gray. Body/wing planes remain dark subdued gray; original gold neck ornament becomes muted matte gold. Preserve exact lion face, wing/feather/mane contours and species proportions.',
'겨울의 일각수':'Original pale lilac skin, blue mane and white bandages keep their identities. Lower broad unlit skin/bandage planes to subdued gray-lilac and pale gray, leaving limited existing upper ivory planes, not uniformly glaring cream-white. No new folds, bandage edges or mane strands.',
'일식의 키메라':'Original yellow mane stays muted dark ochre on existing unlit planes, with limited muted yellow upper planes. Red horns stay low-saturation dark red; olive skin becomes lower subdued gray-olive. Preserve the three materials without colorful broad glare. No change to facial expression.',
'철니 미믹':'Original gold straps/eye trim remain gold but much lower muted matte bronze-gold on broad planes with very few highlights. Original brown timber stays dark brown. Original pink-maroon tongue becomes subdued lower-value maroon with its existing planes; no glossy candy reflection. Do not redesign straps/lock/eye/teeth/limbs or change their geometry.'}
def backup(p):
 out=HERE/'Before'/p.relative_to(ROOT);out.parent.mkdir(parents=True,exist_ok=True)
 if not out.exists():shutil.copy2(p,out)
 return out
jobs=[];sources=[];protected={}
for monster in order:
 for r in [x for x in rows if x['monster']==monster]:
  p=ROOT/r['target'];assert sha(p)==r['currentSha256'],'Audit source changed: '+str(p)
  old=backup(p);im=Image.open(old).convert('RGBA');alpha=im.getchannel('A');transparent=alpha.getextrema()[0]<255
  actor=inv[monster];linked=[role for role,link in actor['roles'].items() if 'Assets/'+link['png']==r['target']]
  # Some native role slots intentionally alias the same PNG. Never invent/close eyes based on a role name.
  state=p.stem.rsplit('_',1)[-1]
  key=monster.replace(' ','')+'-'+state
  act=3 if '_B3_' in actor['data'] or monster=='왕관 거신' else 2 if '_B2_' in actor['data'] else 1
  bg=ASSETS/('Art/World/Angular/Restoration01/B1-Walls.png' if act==1 else f'Art/World/Angular/Backdrops/B{act}-Walls.png')
  runtime=HERE.parent/f'Runtime/Backgrounds/Screens/Final-Applied-B{act}-Base-Player-Doors.jpg'
  portrait='Portrait' in p.stem
  prompt='Use case: lighting-weather / COLOR AND BROAD VALUE RETOUCH ONLY. Edit image1 itself, the current ORIGINAL production painting. Image2 is the actually installed same-act background; image3 is its ACTUAL Unity GameView with the player; image4/5 are the user supplied Darkest Dungeon screenshots for palette/exposure relationships ONLY. Do NOT borrow their detail/linework/design.\n'
  prompt+='The user rejected prior repaints that added little ink marks, jagged protrusions, grime, or a new design. Do not make a new monster. Keep image1 exact identity, face/expression/eyes/pupils/mouth, anatomy, head/body proportions, every limb/wing/horn/tail/weapon/grip, original pose/foreshortening, existing smooth broad plane boundaries, sparse ink contours, camera, crop and empty margins. No repainting a different pose; no opening/closing eyes or mouth. No added/replaced silhouette points, fur tufts, feathers, scales, cracks, stains, grain, scratches, hatching, facets, folds, ink fragments or decoration. Do not thicken outlines or add new shadow-line shapes.\n'
  prompt+='Change ONLY the color/value of ALREADY EXISTING large painted planes. Against the newly darker room, the entire broad creature must no longer read as a bright separately lit casual sprite. Lower broad unlit material midtones while preserving species color identity and a small number of readable highlights/focal luminous accents. The light comes from the existing environment, with restrained local warm/cool reflection, not a new spotlight/glow/colored wash. Do not cover it with black fog or lose its silhouette. '+materials[monster]+'\n'
  prompt+=('Image1 is an INTENTIONAL TIGHT PORTRAIT CROP: keep exactly the cropped subject/canvas, do NOT invent a full body, extra background, border, glow or UI. ' if portrait else 'One independent existing combat pose, exactly the same full original frame and subject placement. No environment/ground ellipse/shadow blob, text, UI, frame, border or new effects. ')
  prompt+=('Preserve actual transparent background/alpha silhouette. ' if transparent else 'Preserve original opaque portrait crop, do not add empty borders or background content. ')+f'Original canvas {im.width}x{im.height}; keep exact framing and drawing. A quiet color/value correction of the SAME image, not a fresh illustration.'
  refs=[str(old).replace('\\','/'),str(bg).replace('\\','/'),str(runtime).replace('\\','/'),str(ASSETS/'Art/References/DarkestDungeonVisual/Images/01-DarkDungeonCombat.jpg').replace('\\','/'),str(ASSETS/'Art/References/DarkestDungeonVisual/Images/03-ColdRuinsCombat.png').replace('\\','/')]
  jobs.append(dict(key=key,monster=monster,state=state,linkedRoles=linked,target=r['target'],act=act,prompt=prompt,referenced_image_paths=refs,transparent_background=transparent,portrait=portrait))
  rgba=hashlib.sha256(im.tobytes()).hexdigest();sources.append(dict(key=key,monster=monster,target=r['target'],linkedRoles=linked,sourceOriginal=str(old),beforeSha256=sha(old),originalRGBA=rgba,canvas=im.size,alphaRange=alpha.getextrema()))
  protect={p.with_suffix('.png.meta'),p.with_suffix('.asset'),p.with_suffix('.asset.meta'),ASSETS/actor['data'],ASSETS/actor['animation']}
  protect.update([q.with_suffix(q.suffix+'.meta') for q in list(protect) if q.suffix=='.asset'])
  for q in protect:
   if q.exists():backup(q);protected[str(q.relative_to(ROOT)).replace('\\','/')]=sha(q)
(HERE/'Jobs.json').write_text(json.dumps(jobs,ensure_ascii=False,indent=2),encoding='utf-8')
(HERE/'BeforeManifest.json').write_text(json.dumps(sources,ensure_ascii=False,indent=2),encoding='utf-8')
(HERE/'ProtectedHashes.json').write_text(json.dumps(protected,ensure_ascii=False,indent=2),encoding='utf-8')
assert len(jobs)==75 and len(set(r['key'] for r in jobs))==75
print('P1 scope',len(jobs),'independent PNG',len(order),'species; protected',len(protected))
