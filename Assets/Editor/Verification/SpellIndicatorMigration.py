"""One-time local migration. Skips assets already authored with indicators.
Keeps Unity GUIDs and writes a before/after audit; no runtime name branches.
"""
import copy
import json
import math
from pathlib import Path
import re
import uuid
import yaml
import sys

ROOT = Path(__file__).resolve().parents[2]
REPORT = ROOT / 'Editor/Verification/Results/SpellIndicators'
HEADER = '%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!114 &11400000\n'
PENDING = {}
PATCH_MODE = '--patch' in sys.argv

class UnityDumper(yaml.SafeDumper):
    pass

def mapping(dumper, data):
    flow = 'fileID' in data or set(data) in ({'x', 'y'}, {'r', 'g', 'b', 'a'})
    return dumper.represent_mapping('tag:yaml.org,2002:map', data, flow_style=flow)

UnityDumper.add_representer(dict, mapping)

def load(path):
    content = PENDING.get(str(path)) or path.read_text(encoding='utf-8-sig')
    content = re.sub(r'^(  allowedCharacters:) (\w+)$', r'\1 "\2"', content, flags=re.M)
    return yaml.safe_load('\n'.join(content.splitlines()[3:]))['MonoBehaviour']

def save(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    content = HEADER + yaml.dump({'MonoBehaviour': data}, Dumper=UnityDumper, allow_unicode=True, sort_keys=False, width=110)
    if PATCH_MODE:
        PENDING[str(path)] = content
    else:
        path.write_text(content, encoding='utf-8')

def guid(path, script=False):
    meta = path.with_suffix(path.suffix + '.meta')
    if meta.exists():
        return re.search(r'^guid: (\w+)', meta.read_text(), re.M)[1]
    value = uuid.uuid4().hex
    meta.parent.mkdir(parents=True, exist_ok=True)
    meta.write_text(f'fileFormatVersion: 2\nguid: {value}\n', encoding='utf-8')
    return value

def ref(path):
    return {'fileID': 11400000, 'guid': guid(path), 'type': 2}

def unit(trigger, effects, target=0):
    return {'mergeConditionTrigger': 0, 'conditions': [], 'trigger': {'triggerType': trigger, 'triggerCount': 1, 'chancePercent': 100, 'triggerAttackTypeFilter': 7, 'triggerAttackWayFilter': 7}, 'target': target, 'effects': effects}

def new_asset(name, script):
    return {'m_ObjectHideFlags': 0, 'm_CorrespondingSourceObject': {'fileID': 0}, 'm_PrefabInstance': {'fileID': 0}, 'm_PrefabAsset': {'fileID': 0}, 'm_GameObject': {'fileID': 0}, 'm_Enabled': 1, 'm_EditorHideFlags': 0, 'm_Script': {'fileID': 11500000, 'guid': guid(ROOT / script, True), 'type': 3}, 'm_Name': name, 'm_EditorClassIdentifier': ''}

def main():
    REPORT.mkdir(parents=True, exist_ok=True)
    slow_path = ROOT / 'Data/Combat/Buffs/Data_Buff_둔화.asset'
    slow = load(slow_path)
    if not slow['Units']:
        slow['Units'] = [unit(7, [{'effectType': 11, 'effectMagnitude': -.35, 'effectCount': 1, 'rule': 39}])]
        save(slow_path, slow)
    slow_refs = {}
    def slow_ref(seconds):
        if seconds not in slow_refs:
            path = ROOT / f'Data/Combat/Buffs/OnHit/Data_Buff_둔화_{seconds:g}초.asset'
            if not path.exists():
                data = copy.deepcopy(slow)
                data.update(m_Name=path.stem, displayName=f'둔화 {seconds:g}초', textKeys=[], textOwnerGuid=guid(path), description=f'행동 속도가 35% 감소합니다. {seconds:g}초 지속.')
                data['ReleaseData']['Time'] = seconds
                save(path, data)
            slow_refs[seconds] = ref(path)
        return slow_refs[seconds]

    cleanse_path = ROOT / 'Data/Combat/Buffs/OnHit/Data_Buff_정화.asset'
    if not cleanse_path.exists():
        data = new_asset(cleanse_path.stem, 'Scripts/Data/BuffData.cs')
        data.update(displayName='정화', description='적용받은 대상의 해로운 버프를 제거합니다.', textKeys=[], textOwnerGuid=guid(cleanse_path), Tags=[], Units=[unit(19, [{'effectType': 36, 'effectCount': 1}])], ReleaseData={'Type': 1, 'Count': 1}, DuplicationData={'Type': 2, 'MaxStackCount': 1}, showInHud=0, harmful=0, presentationColor={'r': .65, 'g': .9, 'b': .8, 'a': 1}, attackPattern=[])
        save(cleanse_path, data)

    fx_path = ROOT / 'Data/Combat/Resources/HitFxTable.asset'
    if not fx_path.exists():
        data = new_asset('HitFxTable', 'Scripts/Data/HitFxTable.cs')
        data['entries'] = [dict(type=t, impactShake=shake, impactDuration=duration, flash=flash, heavySlash=heavy, slashWidthMultiplier=width)
                           for t, shake, duration, flash, heavy, width in [(0, 0, 0, 0, 0, 1), (1, 0, .18, 0, 0, 1), (2, 7, .18, .04, 1, 1.5), (3, 14, .2, .09, 1, 2.4)]]
        save(fx_path, data)
        guid(fx_path)

    migrated = []
    for folder in ('Data/Items/Spells', 'Data/Items/Skills'):
        for path in sorted((ROOT / folder).glob('*.asset')):
            old = load(path)
            if 'indicators' in old:
                continue
            count = old['pulses'] if old['shape'] == 5 else max(1, math.ceil(old['duration'] / max(.05, old['pulseInterval']))) if old['shape'] == 4 else old['hitCount']
            interval = old['pulseInterval'] if old['shape'] in (4, 5) else old['hitInterval']
            circle = old['aimShape'] == 1
            half = 1200 if old['spanArena'] else old['attackLength'] / 2
            angle = math.radians(old['fixedAngle'])
            delta = {'x': round(math.cos(angle) * half, 5), 'y': round(math.sin(angle) * half, 5)}
            area = {'type': 0 if circle else 1, 'startPos': {k: -v for k, v in delta.items()}, 'endPos': delta,
                    'radius': old['radius'] if circle else old['radius'] * 2 if old['aimShape'] == 2 else old['width'], 'offset': {'x': 0, 'y': 0}, 'hitId': 0}
            buffs = []
            for ability in old['abilities']:
                assert not ability['conditions'], (path, 'conditional legacy ability requires explicit migration')
                for effect in ability['effects']:
                    if effect['effectType'] == 18:
                        assert effect['effectMagnitude'] == 1, (path, 'non-default stack amount')
                        buffs.append(effect['buff'])
                    elif effect['effectType'] == 36:
                        buffs.append(ref(cleanse_path))
                    else:
                        raise ValueError((path, effect['effectType']))
            if old['slowSeconds'] > 0:
                buffs.append(slow_ref(old['slowSeconds']))
            keys = list(old)
            data = {k: old[k] for k in keys[:keys.index('mpCost')]}
            for k in ('mpCost', 'cooldownSeconds', 'tier', 'element', 'allowedCharacters', 'aimMode', 'allegiance', 'actorTargets'):
                data[k] = old[k]
            data.update(hitInterval=interval, indicators=[copy.deepcopy(area) for _ in range(max(1, count))],
                        hits=[{'hitId': 0, 'damage': {'basis': 1 if old['weaponDamage'] else 0, 'amount': old['weaponMultiplier'] if old['weaponDamage'] else old['damage'] if old['shape'] != 3 else 0},
                               'hitFxType': 3 if old['impactShake'] > 0 else 0 if old['aimMode'] == 1 else 1, 'hitApplyBuff': buffs}])
            if old['shape'] == 2:
                data['description'] = f"지정한 원형 범위에 번개를 방출해 번개 피해 {old['damage']:g}를 줍니다."
            save(path, data)
            migrated.append({'path': path.relative_to(ROOT).as_posix(), 'guid': guid(path), 'count': count, 'interval': interval, 'chain_removed': old['shape'] == 2, 'slow_buff_seconds': old['slowSeconds'], 'damage': data['hits'][0]['damage']})

    # An unpooled example: five different local paths, no production tuning change.
    example_path = ROOT / 'Data/Examples/Spells/Data_Spell_난무_5개_경로_예제.asset'
    if not example_path.exists():
        source = load(ROOT / 'Data/Items/Skills/Data_Spell_연속베기.asset')
        example = copy.deepcopy(source)
        example.update(m_Name=example_path.stem, id='Example_FivePaths', displayName='난무 · 5개 경로 예제', description='표시된 다섯 경로를 목록 순서대로 한 번씩 공격합니다. 각 경로는 무기 피해 50%를 줍니다.', textKeys=[], textOwnerGuid=guid(example_path))
        paths = [((-280, 180), (280, -120)), ((-280, -120), (280, 180)), ((-310, 30), (310, 30)), ((0, -220), (0, 250)), ((-260, 250), (260, -190))]
        example['indicators'] = [{'type': 1, 'startPos': dict(zip(('x','y'), a)), 'endPos': dict(zip(('x','y'), b)), 'radius': 24, 'offset': {'x': 0, 'y': 0}, 'hitId': 10} for a,b in paths]
        example['hits'][0]['hitId'] = 10
        save(example_path, example)
    # Remove the now-unused chain-count modifier and its claim, retaining the relic's learning effect.
    for path in (ROOT / 'Data/Items').rglob('*.asset'):
        if 'Relic' not in path.name:
            continue
        data = load(path)
        changed = False
        for ability in data.get('abilities', []):
            before = len(ability['effects'])
            ability['effects'] = [effect for effect in ability['effects'] if not (effect['effectType'] == 11 and effect['rule'] == 27)]
            changed |= before != len(ability['effects'])
        if changed:
            data['abilities'] = [ability for ability in data['abilities'] if ability['effects']]
            data['description'] = data['description'].replace(' 연쇄 대상 수 +2.', '')
            save(path, data)
    (REPORT / 'Migration.json').write_text(json.dumps({'migrated': migrated, 'example': example_path.relative_to(ROOT).as_posix(), 'hitFxTable': fx_path.relative_to(ROOT).as_posix()}, ensure_ascii=False, indent=2), encoding='utf-8')
    if PATCH_MODE:
        (REPORT / 'PendingWrites.json').write_text(json.dumps(PENDING, ensure_ascii=False), encoding='utf-8')
    print(f'Migrated {len(migrated)} skills; shared FX table, buff variants and five-path example saved.')

if __name__ == '__main__':
    main()
