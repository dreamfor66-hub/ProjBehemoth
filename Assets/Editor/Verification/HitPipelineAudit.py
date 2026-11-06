from pathlib import Path
import json, yaml, re
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Editor/Verification/Results/HitPipeline'
ATTACK={0,1,6,35,38}
def load(text):return yaml.safe_load('\n'.join(text.splitlines()[3:]))['MonoBehaviour']
def main():
 baseline=json.loads((OUT/'Baseline.json').read_text(encoding='utf-8'));errors=[];effects=0;characters=0;monsters=0;targets=0
 def compare(old,new,path):
  nonlocal effects
  if isinstance(old,dict) and isinstance(new,dict):
   skip=set()
   if old.get('effectType') in ATTACK:
    effects+=1;hit=new.get('hit') or {};dmg=hit.get('damage') or {}
    if not dmg:errors.append([path,'missing hit'])
    legacy=legacyRoot and path.endswith('/effect') and '/abilities/' not in path and old.get('effectType')==1
    # Legacy single-equipment damage was a normal-weapon ratio.
    amount=0 if legacy else old.get('effectMagnitude',0)
    scale=1 if legacy else old.get('scale',0);ratio=old.get('effectMagnitude',0) if legacy else old.get('scaleRatio',0)
    expected={'basis':2,'amount':amount,'scale':scale,'scaleRatio':ratio,'count':1 if old['effectType']==0 else max(1,old.get('effectCount',1)),
     'maximum':old.get('maximumMagnitude',0),'multiplyByBuffStacks':old.get('multiplyByBuffStacks',0),'variables':old.get('valueVariables') or []}
    for key,value in expected.items():
     if dmg.get(key)!=value:errors.append([path+'/hit/damage/'+key, value,dmg.get(key)])
    skip={'effectMagnitude','scale','scaleRatio','maximumMagnitude','multiplyByBuffStacks','valueVariables'}
    if old['effectType']!=0:skip.add('effectCount')
   for key,value in old.items():
    if key in skip or key in ('m_Name','textKeys','textOwnerGuid'):continue
    if key in ('baseAttackDamage','baseChargeDamage'):
     name='normalHit' if key=='baseAttackDamage' else 'chargeHit'
     if new.get(name,{}).get('damage',{}).get('amount')!=value:errors.append([path+'/'+key,'character damage changed'])
     continue
    if key in ('damage','shieldDamage') and 'shieldDamage' in old and not isinstance(value,dict):
     name='amount' if key=='damage' else 'guardAmount'
     if new.get('hit',{}).get('damage',{}).get(name)!=value:errors.append([path+'/'+key,'monster damage changed'])
     continue
    if key=='indicators' and old.get('aimMode')==1:
     if new.get(key)!=[]:errors.append([path,'actor indicator should be empty'])
     continue
    if key not in new:errors.append([path+'/'+key,'missing field'])
    else:compare(value,new[key],path+'/'+key)
  elif isinstance(old,list) and isinstance(new,list):
   if len(old)!=len(new):errors.append([path,'list length changed',len(old),len(new)])
   else:
    for i,(a,b) in enumerate(zip(old,new)):compare(a,b,path+'/'+str(i))
  elif old!=new:errors.append([path,old,new])
 for path,row in baseline.items():
  p=ROOT/path
  if not p.exists():errors.append([path,'missing asset']);continue
  old=load(row['text']);new=load(p.read_text(encoding='utf-8-sig'))
  legacyRoot=old.get('abilities')==[]
  characters+=int('baseAttackDamage' in old);monsters+=int('shieldDamage' in old);targets+=int(old.get('aimMode')==1)
  compare(old,new,path)
  for key in ('allowedCharacters','excludedCharacters'):
   oldPacked=re.search(r'^  '+key+r': ?(.*)$',row['text'],re.M);newPacked=re.search(r'^  '+key+r': ?(.*)$',p.read_text(encoding='utf-8-sig'),re.M)
   if oldPacked and (not newPacked or oldPacked[1]!=newPacked[1]):errors.append([path,key,'packed enum bytes changed'])
 result={'assets':len(baseline),'effect_packets':effects,'characters':characters,'monster_attacks':monsters,'target_only_spells':targets,'errors':errors,'passed':not errors}
 (OUT/'DataAudit.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False))
if __name__=='__main__':main()
