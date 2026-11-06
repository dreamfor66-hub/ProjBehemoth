"""Exact-text migration: preserve unrelated YAML, GUIDs and packed enum lists."""
from pathlib import Path
import re, json, copy, yaml

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'Editor/Verification/Results/HitPipeline'
class Dumper(yaml.SafeDumper): pass
def mapping(dumper, value):
    return dumper.represent_mapping('tag:yaml.org,2002:map', value, flow_style='fileID' in value)
Dumper.add_representer(dict, mapping)
def hit(amount, guard=-1, basis=0):
    return dict(hitId=0, damage=dict(basis=basis, amount=amount, guardAmount=guard), hitFxType=0, hitApplyBuff=[])
def field(name, value, indent=2):
    text=yaml.dump({name:value}, Dumper=Dumper, allow_unicode=True, sort_keys=False, width=110)
    return ''.join(' '*indent+line+'\n' for line in text.splitlines())
def data(text): return yaml.safe_load('\n'.join(text.splitlines()[3:]))['MonoBehaviour']

def main():
    report=[]; writes=[]
    for path in sorted((ROOT/'Data').rglob('*.asset')):
        if not any(part in path.parts for part in ('Items','Characters','Combat')): continue
        text=path.read_text(encoding='utf-8-sig'); original=text
        # Scalar replacement preserves every unrelated serialized character and ref.
        for key,name in [('baseAttackDamage','normalHit'),('baseChargeDamage','chargeHit')]:
            text=re.sub(r'^  '+key+r': ([^\n]+)\n',lambda m:field(name,hit(float(m[1]))),text,flags=re.M)
        if '  shieldDamage:' in text and re.search(r'^  damage:',text,re.M):
            amount=float(re.search(r'^  damage: (.+)$',text,re.M)[1]);guard=float(re.search(r'^  shieldDamage: (.+)$',text,re.M)[1])
            text=re.sub(r'^  damage: [^\n]+\n',field('hit',hit(amount,guard)),text,flags=re.M)
            text=re.sub(r'^  shieldDamage: [^\n]+\n','',text,flags=re.M)
        if re.search(r'^  aimMode: 1$',text,re.M):
            text=re.sub(r'^  indicators:\n.*?(?=^  [A-Za-z_]+:)', '  indicators: []\n',text,flags=re.M|re.S)
        # Embedded effects, including legacy single-effect definitions.
        lines=text.splitlines(keepends=True); edits=[]
        for i,line in enumerate(lines):
            m=re.match(r'^( *)(- )?effectType: (\d+)\s*$',line)
            if not m or int(m[3]) not in (0,1,6,35,38):continue
            indent=len(m[1])+(2 if m[2] else 0);end=i+1
            while end<len(lines):
                candidate=lines[end]
                if candidate.strip() and len(candidate)-len(candidate.lstrip())<indent:break
                end+=1
            block='effectType: '+m[3]+'\n'+''.join(candidate[indent:] for candidate in lines[i+1:end])
            effect=yaml.safe_load(block)
            if effect.get('hit',{}):continue
            dmg=dict(basis=2, amount=effect.get('effectMagnitude',0), variables=effect.get('valueVariables') or [], count=1 if int(m[3])==0 else max(1,effect.get('effectCount',1)),
                maximum=effect.get('maximumMagnitude',0), multiplyByBuffStacks=effect.get('multiplyByBuffStacks',0), scale=effect.get('scale',0), scaleRatio=effect.get('scaleRatio',0), guardAmount=-1)
            if indent==4 and int(m[3])==1 and re.search(r'^  abilities: \[\]$',text,re.M):
                dmg.update(amount=0,scale=1,scaleRatio=effect.get('effectMagnitude',0))
            authored=dict(hitId=0,damage=dmg,hitFxType=0,hitApplyBuff=[])
            updated=lines[i]+field('hit',authored,indent)
            tail=''.join(lines[i+1:end])
            for name,value in [('effectMagnitude','0'),('scale','0'),('scaleRatio','0'),('maximumMagnitude','0'),('multiplyByBuffStacks','0')]:
                tail=re.sub(r'^'+' '*indent+name+r': [^\n]*', ' '*indent+name+': '+value,tail,flags=re.M)
            tail=re.sub(r'^'+' '*indent+r'valueVariables:\n.*?(?=^'+' '*indent+r'[A-Za-z_]+:|\Z)', ' '*indent+'valueVariables: []\n',tail,flags=re.M|re.S)
            # Empty lists already serialize on one line.
            if int(m[3])!=0:tail=re.sub(r'^'+' '*indent+r'effectCount: [^\n]*',' '*indent+'effectCount: 1',tail,flags=re.M)
            edits.append((i,end,updated+tail))
        for start,end,replacement in reversed(edits): lines[start:end]=[replacement]
        text=''.join(lines)
        if text!=original:
            writes.append(dict(path=path.relative_to(ROOT).as_posix(), text=text))
            report.append(dict(path=path.relative_to(ROOT).as_posix(),effectHits=len(edits)))
    (OUT/'Migration.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    (OUT/'PendingMigration.json').write_text(json.dumps(dict(rows=writes),ensure_ascii=False),encoding='utf-8')
    print(f'Migrated {len(report)} assets, {sum(row["effectHits"] for row in report)} embedded effect hits. GUID/meta files untouched.')
if __name__=='__main__':main()
