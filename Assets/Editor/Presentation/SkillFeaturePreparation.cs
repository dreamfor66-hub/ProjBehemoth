using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
internal static class SkillFeaturePreparation
{
    internal const string Folder = "Docs/Production/Skills-2026-11-02/";
    const string Root = "Assets/Data/Items/";
    static double nextAttempt;
    static GameContent cachedContent;
    internal static bool IsPreparing { get; private set; }
    static SkillFeaturePreparation() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (IsPreparing || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.timeSinceStartup < nextAttempt) return;
        var content = cachedContent != null ? cachedContent : cachedContent = AssetDatabase.FindAssets("t:GameContent").Select(guid => AssetDatabase.LoadAssetAtPath<GameContent>(AssetDatabase.GUIDToAssetPath(guid))).FirstOrDefault();
        if (content == null) return;
        if (content.skillRevision >= 6) { EditorApplication.update -= Poll; return; }
        nextAttempt = EditorApplication.timeSinceStartup + 10;
        IsPreparing = true;
        try { if (content.skillRevision == 0) Prepare(content); FinalizePresentation(content); }
        catch (Exception exception) { Directory.CreateDirectory(Folder); File.WriteAllText(Folder + "PreparationError.txt", exception.ToString()); Debug.LogException(exception); }
        finally { IsPreparing = false; }
    }
    static T Create<T>(string path) where T : ScriptableObject
    {
        var data = AssetDatabase.LoadAssetAtPath<T>(path);
        if (data != null) return data;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        AssetDatabase.Refresh();
        data = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(data, path); return data;
    }
    static void Save(UnityEngine.Object data) { EditorUtility.SetDirty(data); AssetDatabase.SaveAssetIfDirty(data); }
    static void Text(LocalizedData data) { BehemothTextEditor.SyncAsset(data); Save(data); }
    static EquipmentAbility Unit(TriggerType trigger, TargetType target, params EquipmentEffect[] effects) => new()
    {
        trigger = new EquipmentTrigger { triggerType = trigger, triggerCount = 1, chancePercent = 100, triggerAttackTypeFilter = TriggerAttackTypeFilter.All, triggerAttackWayFilter = TriggerAttackWayFilter.All },
        target = target, effects = effects.ToList()
    };
    static SpellData Skill(GameContent content, string name, float ratio, int hits, float mp, float cooldown, Sprite icon, params CharacterKind[] characters)
    {
        var skill = Create<SpellData>(Root + "Skills/Data_Skill_" + name + ".asset");
        skill.id = "Skill_" + name; skill.displayName = name; skill.icon = icon;
        skill.hits = new() { new HitData { hitId = 0, damage = new HitDamage { basis = DamageBasis.Weapon, amount = ratio } } };
        skill.indicators = Enumerable.Range(0, hits).Select(_ => new IndicatorData { type = IndicatorType.Line, startPos = Vector2.down * 1200, endPos = Vector2.up * 1200, radius = 24, hitId = 0 }).ToList();
        skill.hitInterval = .12f;
        skill.mpCost = mp; skill.cooldownSeconds = cooldown;
        skill.allowedCharacters = characters.ToList();
        skill.description = hits == 1 ? $"그은 경로의 모든 적에게 무기 피해 {ratio * 100:0}%를 줍니다." : $"그은 경로의 모든 적을 {hits}회 벱니다. 1회당 무기 피해 {ratio * 100:0}%, 총 {ratio * hits * 100:0}%.";
        if (!content.spells.Contains(skill)) content.spells.Add(skill);
        Text(skill); return skill;
    }
    static PerkData Perk(GameContent content, string name, string description, ModifierKind? kind, float value, Sprite icon, int cap = 5)
    {
        var perk = Create<PerkData>(Root + "Perks/Data_Perk_워리어_" + name + ".asset");
        perk.id = "WarriorSkill_" + name; perk.displayName = name; perk.description = description; perk.icon = icon;
        perk.scope = RelicScope.Exclusive; perk.exclusiveCharacter = CharacterKind.Warrior; perk.maxStacks = cap;
        perk.excludedCharacters.Clear();
        perk.shopPrice = 35; perk.soldByMerchant = true; perk.modifiers.Clear();
        if (kind.HasValue) perk.modifiers.Add(new StatModifier { kind = kind.Value, value = value });
        if (!content.perks.Contains(perk)) content.perks.Add(perk);
        Text(perk); return perk;
    }
    static void Ability(PerkData perk, params EquipmentAbility[] units)
    {
        var source = Create<EquipmentData>(Root + "PerkAbilities/Data_PerkAbility_워리어_" + perk.displayName + ".asset");
        source.id = perk.id + "_Ability"; source.displayName = perk.displayName; source.description = perk.description;
        source.scope = RelicScope.Exclusive; source.exclusiveCharacter = CharacterKind.Warrior; source.icon = perk.icon; source.abilities = units.ToList();
        perk.abilitySource = source; Text(source); Save(perk);
    }
    static void Prepare(GameContent content)
    {
        Directory.CreateDirectory(Folder);
        foreach (var perk in content.perks.Where(perk => perk != null))
        {
            if (!perk.excludedCharacters.Contains(CharacterKind.Warrior)) perk.excludedCharacters.Add(CharacterKind.Warrior);
            Save(perk);
        }
        Sprite Icon(string id) => content.perks.FirstOrDefault(perk => perk != null && perk.id == id)?.icon ?? content.perks.FirstOrDefault(perk => perk != null && perk.icon != null)?.icon;
        var blade = Icon("SharpWeapon");
        var heavy = Icon("HeavyWeapon");
        foreach (var spell in content.spells.Where(spell => spell != null))
        {
            Save(spell);
        }
        var slash = Skill(content, "열참", 2, 1, 8, 6, blade, CharacterKind.Warrior, CharacterKind.Rogue, CharacterKind.Samurai);
        var flurry = Skill(content, "연속베기", .5f, 5, 12, 10, heavy, CharacterKind.Warrior, CharacterKind.Rogue, CharacterKind.Samurai);
        var cleave = Skill(content, "내려찍기", 2.4f, 1, 10, 8, heavy, CharacterKind.Barbarian);
        var fists = Skill(content, "연환타", .45f, 5, 10, 8, heavy, CharacterKind.Monk);
        foreach (var character in content.characters)
        {
            character.startingSpells = character.character switch
            {
                CharacterKind.Warrior => new() { slash }, CharacterKind.Rogue => new() { flurry },
                CharacterKind.Samurai => new() { slash }, CharacterKind.Barbarian => new() { cleave },
                CharacterKind.Monk => new() { fists },
                _ => content.spells.Where(spell => spell != null && !spell.HasWeaponDamage && !spell.IsActorTargeted).Take(3).ToList()
            };
            character.mpRegen = character.character switch { CharacterKind.Wizard => .8f, CharacterKind.Rogue or CharacterKind.Monk => .6f, CharacterKind.Samurai or CharacterKind.Barbarian => .4f, _ => .5f };
            Save(character);
        }
        Perk(content, "무기 숙련", "무기 공격 피해가 8% 증가합니다.", ModifierKind.WeaponDamage, .08f, blade);
        Perk(content, "빠른 검", "공격 속도가 8% 증가합니다.", ModifierKind.AttackSpeed, .08f, blade);
        Perk(content, "집중된 준비", "차지 속도가 10% 증가합니다.", ModifierKind.ChargeSpeed, .1f, heavy);
        Perk(content, "예리한 눈", "치명타 확률이 4%p 증가합니다.", ModifierKind.CriticalChance, .04f, blade);
        var fire = Perk(content, "불꽃 검격", "공격 적중 시 화염 추가 피해 2를 줍니다. 스킬의 각 타격에도 적용됩니다.", null, 0, Icon("FireMastery"));
        Ability(fire, Unit(TriggerType.OnHit, TargetType.Enemy, new EquipmentEffect { effectType = EffectType.ElementDamage, effectMagnitude = 2, effectCount = 1, element = SpellElement.Fire }));
        Perk(content, "화염 숙련", "화염 피해가 15% 증가합니다.", ModifierKind.FireDamage, .15f, Icon("FireMastery"));
        Perk(content, "깊은 치명상", "치명타 피해 배율이 20%p 증가합니다.", ModifierKind.CriticalDamageMultiplier, .2f, blade);
        var scar = Create<BuffData>("Assets/Data/Combat/Buffs/Data_Buff_흉터.asset");
        scar.displayName = "흉터"; scar.description = "차지 적중 시 폭발하는 상처입니다. 최대 8중첩.";
        scar.harmful = true; scar.showInHud = true; scar.ReleaseData = new BuffReleaseData { Type = BuffReleaseType.Stage, Count = 1 };
        scar.DuplicationData = new BuffDuplicationData { Type = BuffDuplicationType.StackCount, MaxStackCount = 8 }; Text(scar);
        var wounds = Perk(content, "흉터 폭발", "일반공격 적중 시 흉터 1중첩을 남깁니다(최대 8). 차지 적중 시 모두 소모하여 중첩당 무기 피해 25%를 추가합니다.", null, 0, blade, 1);
        var mark = Unit(TriggerType.OnHit, TargetType.Enemy, new EquipmentEffect { effectType = EffectType.AddBuff, buff = scar, effectMagnitude = 1, effectCount = 1 });
        var markTrigger = mark.trigger; markTrigger.triggerAttackTypeFilter = TriggerAttackTypeFilter.NormalAttack; mark.trigger = markTrigger;
        var detonate = Unit(TriggerType.OnHit, TargetType.Enemy, new EquipmentEffect { effectType = EffectType.DetonateBuff, buff = scar, scale = EffectScale.NormalWeapon, scaleRatio = .25f, effectCount = 1 });
        var detonateTrigger = detonate.trigger; detonateTrigger.triggerAttackTypeFilter = TriggerAttackTypeFilter.ChargeAttack; detonate.trigger = detonateTrigger;
        Ability(wounds, mark, detonate);
        Perk(content, "마력 회복", "MP 회복이 초당 0.2 증가합니다.", ModifierKind.MpRegen, .2f, Icon("ManaCycle"));
        Perk(content, "빠른 재사용", "스킬 쿨타임이 6% 감소합니다.", ModifierKind.SkillCooldownReduction, .06f, Icon("ManaCycle"));
        Perk(content, "견고한 방패", "최대 쉴드가 12 증가합니다.", ModifierKind.ShieldMax, 12, heavy);
        var recovery = Perk(content, "방패 회복", "일반 쉴드 회복과 붕괴 중 쉴드 회복이 각각 초당 2 증가합니다.", ModifierKind.NormalShieldRegen, 2, heavy);
        recovery.modifiers.Add(new StatModifier { kind = ModifierKind.BrokenShieldRegen, value = 2 }); Save(recovery);
        Perk(content, "방어 효율", "가드 시 소모하는 쉴드량이 6% 감소합니다.", ModifierKind.GuardEfficiency, .06f, heavy);
        var shield = Perk(content, "방패의 검격", "일반공격과 차지 피해에 현재 쉴드량의 3%를 추가합니다.", null, 0, heavy);
        Ability(shield, Unit(TriggerType.Passive, TargetType.OwnerStat, new EquipmentEffect { effectType = EffectType.RuleModifier, rule = AbilityRule.FlatWeaponDamage, scale = EffectScale.GuardCurrent, scaleRatio = .03f, effectCount = 1 }));
        var slots = Create<EquipmentData>(Root + "Relics/Data_Relic_기술의_두루마리.asset");
        slots.id = "AdditionalSkillSlot"; slots.displayName = "기술의 두루마리"; slots.description = "스킬 장착 슬롯이 1개 증가합니다."; slots.icon = blade;
        slots.scope = RelicScope.Shared; slots.price = 65;
        slots.abilities = new() { Unit(TriggerType.Passive, TargetType.OwnerStat, new EquipmentEffect { effectType = EffectType.StatIncrease, effectStatType = ModifierKind.SkillSlots, effectMagnitude = 1, effectCount = 1 }) };
        Text(slots); if (!content.equipment.Contains(slots)) content.equipment.Add(slots);
        var settings = AssetDatabase.FindAssets("t:RunBalanceSettings").Select(guid => AssetDatabase.LoadAssetAtPath<RunBalanceSettings>(AssetDatabase.GUIDToAssetPath(guid))).First();
        settings.experienceRequirements = new() { 30, 42, 54, 66, 78, 90, 95, 105, 115, 125, 135, 145, 160, 175, 190, 205, 220, 235 };
        settings.combatPerkDropChance = .28125f; settings.combatRelicDropChance = .075f; Save(settings);
        PrepareGrowth(settings);
        PrepareText(content);
        foreach (var controller in UnityEngine.Object.FindObjectsByType<RunController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var serialized = new SerializedObject(controller);
            Append(serialized.FindProperty("perks"), content.perks);
            Append(serialized.FindProperty("equipment"), content.equipment);
            serialized.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(controller);
        }
        foreach (var guide in UnityEngine.Object.FindObjectsByType<SpellAimGuide>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { guide.enabled = true; EditorUtility.SetDirty(guide); }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path == "Assets/Scenes/MainGameScene.unity") EditorSceneManager.SaveScene(scene);
        content.skillRevision = 1; Save(content);
        BehemothTextEditor.ExportDefault();
        File.WriteAllText(Folder + "Installed.txt", "Skill revision 1. Saved assets and existing scene updated. Runtime checks pending.\n");
    }
    static void Append<T>(SerializedProperty list, IEnumerable<T> items) where T : UnityEngine.Object
    {
        var known = Enumerable.Range(0, list.arraySize).Select(index => list.GetArrayElementAtIndex(index).objectReferenceValue).ToHashSet();
        foreach (var item in items.Where(item => item != null && !known.Contains(item))) { var index = list.arraySize++; list.GetArrayElementAtIndex(index).objectReferenceValue = item; }
    }
    static GrowthOpportunity Count(string source, float opportunities, float rate, string assumption) => new() { source = source, opportunities = opportunities, acquisitionRate = rate, unitsPerAcquisition = 1, assumption = assumption };
    static void PrepareGrowth(RunBalanceSettings settings)
    {
        foreach (var guid in AssetDatabase.FindAssets("t:ActGrowthBudget"))
        {
            var budget = AssetDatabase.LoadAssetAtPath<ActGrowthBudget>(AssetDatabase.GUIDToAssetPath(guid));
            budget.acquisitionSettings = settings;
            budget.perkAcquisitions = new()
            {
                Count("레벨업", 6, 1, "누적 XP 기준 360/1080/2265에서 누적 6/12/18회. 실제 전투·탐색 경로에 따라 달라짐."),
                new GrowthOpportunity { source = "여신상 기도", acquisitionSource = GrowthAcquisitionSource.GoddessPerk, assumption = "방문·기도 1회 가정. 실제 획득 수는 연결된 보상 설정에서 계산." },
                Count("NPC·이벤트 성장 선택", 1, .5f, "기존 이벤트 성장 선택 0.5회. 등장·조건·선택 수락률은 미실측 가정."),
                new GrowthOpportunity { source = "일반 전투 루팅", acquisitionSource = GrowthAcquisitionSource.CombatPerkLoot, assumption = "일반 전투 기회 수 × 연결된 보상 설정의 드롭률. 엘리트·보스·이벤트 전투 제외. 미획득 보정 없음." },
                Count("상인 퍽 구매", 1, .25f, "가격5배 반영: 퍽175G. 방문1회 중25%가 구매한다는 미실측 가정. 회복·유물과 예산 경쟁.")
            };
            budget.relicAcquisitions = new()
            {
                Count("유물 상자", 1, 1, "보장 경로가 아닌 방문 가정. 시작 유물 제외."),
                Count("NPC·이벤트 유물", 1, .25f, "기존 선택지에서 조건과 대가를 수락한 기대값. 미실측."),
                new GrowthOpportunity { source = "일반 전투 루팅", acquisitionSource = GrowthAcquisitionSource.CombatRelicLoot, assumption = "일반 전투 기회 수 × 연결된 보상 설정의 유물 드롭률. 퍽 루팅과 독립." },
                Count("상인 유물 구매", 1, .15f, "가격5배 반영: 방문1회 중15%가 유물1개를 구매한다는 미실측 가정. 첫 상점 구매 보장 없음.")
            };
            var xp = Mathf.FloorToInt(budget.expectedExperience); var levels = 0;
            while (xp >= settings.RequirementForLevel(levels + 1)) { xp -= settings.RequirementForLevel(levels + 1); levels++; }
            budget.cumulativeLevelUpPerks = levels;
            budget.designIntent = "스킬 전환 초안: 막당 보스 전 퍽 10회·유물 2개 기대. 시작 유물 제외, 1막 보스 보상 유물 +1. 획득 수와 전투 가치(U)는 별개이며 이전 U 평가·기준 빌드는 재검증 대기. B2/B3 적 수치 변경 없음.";
            foreach (var value in budget.valuations) value.needsDesignerReview = true;
            Save(budget);
        }
    }
    static void PrepareText(GameContent content)
    {
        var table = BehemothTextEditor.Table;
        var fire = content.perks.FirstOrDefault(perk => perk != null && perk.id == "WarriorSkill_불꽃 검격");
        if (fire != null) { fire.description = "공격 적중 시 화염 추가 피해 2를 줍니다. 스킬의 각 타격에도 적용됩니다."; Text(fire); fire.abilitySource.description = fire.description; Text(fire.abilitySource); }
        var texts = new Dictionary<string, string>
        {
            ["ui.skill.cooldown"] = "{0:0.0}초", ["ui.skill.ready"] = "준비", ["ui.skill.empty"] = "빈 슬롯",
            ["ui.skill.empty.slot"] = "슬롯 {0}\n비어 있음", ["ui.skill.slot"] = "슬롯 {0}",
            ["ui.skill.hud.selected"] = "▶ {0}\nMP {1:0} · {2}", ["ui.skill.hud.other"] = "{0}\nMP {1:0} · {2}",
            ["ui.skill.details"] = "{0}\nMP {1:0} · 쿨타임 {2:0.0}초\n즉발 · 우클릭을 누른 채 긋기\n\n{3}",
            ["ui.skill.learn.title"] = "스킬 습득", ["ui.skill.learn.full"] = "장착 슬롯이 가득 찼습니다. {0}을 장착하려면 현재 선택된 {1}과 교체하세요. 보관한 스킬은 전투 밖에서 다시 장착할 수 있습니다.",
            ["ui.spellbook.title"] = "스킬", ["ui.spellbook.description"] = "슬롯을 선택하고 보유 스킬을 장착하세요. 전투 중에는 휠로 선택하고 우클릭을 누른 채 그으면 발동합니다.",
            ["ui.spellbook.alternatives"] = "보유 스킬",
            ["ui.skill.metrics"] = "MP {0:0} · 쿨타임 {1:0.0}초\n우클릭을 누른 채 긋기 · 즉발",
            ["ui.skill.loadout.hint"] = "슬롯 선택 → 스킬 선택 → [장착]\n\n전투 중 선택: 마우스 휠",
            ["ui.spellbook.empty"] = "빈 스킬 슬롯", ["ui.spellbook.empty.body"] = "보유 스킬을 선택해 이 슬롯에 장착하세요.",
            ["ui.spellbook.prepare"] = "장착", ["ui.spellbook.prepared"] = "장착 중",
            ["ui.spell.learn.prepare"] = " 장착", ["ui.spell.learn.store"] = "새 스킬을 보관하고 현재 장착을 유지합니다.",
            ["ui.spell.learn.decline"] = "습득하지 않기",
            ["ui.tutorial.combat.magic"] = "스킬: 휠로 선택 → 우클릭을 누른 채 평타처럼 긋기. 경로에 닿은 모든 적에게 적용됩니다. MP와 스킬별 쿨타임을 사용하며 영창은 없습니다.",
            ["ui.run.start.magic"] = "스킬은 휠로 선택합니다. 우클릭을 누른 채 평타처럼 그으면 즉시 발동합니다. MP와 쿨타임을 확인하세요.",
            ["ui.growth.loot.title"] = "전리품", ["ui.growth.loot.relic"] = "유물 획득: {0}"
        };
        foreach (var entry in texts) table.Set(entry.Key, entry.Value, "Skills-2026-11-02");
        foreach (var entry in table.entries.Where(entry => entry.key.StartsWith("ui.spellbook") || entry.key.StartsWith("ui.mana") || entry.key.StartsWith("ui.event.learnedspell"))) entry.kr = entry.kr.Replace("주문", "스킬");
        table.Invalidate(); Save(table);
    }
    static void FinalizePresentation(GameContent content)
    {
        foreach (var guid in AssetDatabase.FindAssets("t:EquipmentData", new[] { "Assets/Data/Items" }))
        {
            var data = AssetDatabase.LoadAssetAtPath<EquipmentData>(AssetDatabase.GUIDToAssetPath(guid));
            var changed = false;
            foreach (var ability in data.abilities)
                for (var index = 0; index < ability.effects.Count; index++)
                {
                    var effect = ability.effects[index];
                    if (!string.IsNullOrEmpty(data.id) && data.id.StartsWith("WarriorSkill_") && effect.scale != EffectScale.Flat && effect.scaleRatio != 0)
                    {
                        effect.valueVariables = new() { new EffectValueVariable { type = effect.scale, multiplier = effect.scaleRatio } };
                        effect.scale = EffectScale.Flat; effect.scaleRatio = 0; ability.effects[index] = effect; changed = true;
                    }
                    if (effect.effectType == EffectType.RuleModifier && effect.rule == AbilityRule.CastTimeReduction)
                    { effect.rule = AbilityRule.SpellCooldownReduction; ability.effects[index] = effect; changed = true; }
                }
            if (!changed) continue;
            data.description = data.description.Replace("주문 캐스팅 시간", "스킬 쿨타임").Replace("주문 시전 시간", "스킬 쿨타임");
            Text(data);
            foreach (var perk in content.perks.Where(perk => perk != null && perk.abilitySource == data)) { perk.description = data.description; Text(perk); }
        }
        PrepareText(content);
        var table = BehemothTextEditor.Table;
        foreach (var entry in table.entries.Where(entry => entry.key.StartsWith("ui.")))
            entry.kr = entry.kr.Replace("Shift / 우클릭 홀드 후 긋기: 주문", "휠: 스킬 선택 · 우클릭을 누른 채 긋기: 스킬").Replace("주문서", "스킬").Replace("주문", "스킬");
        table.Invalidate(); Save(table);
        foreach (var expansion in UnityEngine.Object.FindObjectsByType<RunExpansionView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            for (var index = 0; index < expansion.spellButtons.Length; index++)
            {
                var button = expansion.spellButtons[index]; button.name = "Skill_" + (index + 1);
                var rect = (RectTransform)button.transform; rect.anchorMin = rect.anchorMax = new Vector2(.5f, 0);
                rect.anchoredPosition = new Vector2((index - 1) * 180, 112); rect.sizeDelta = new Vector2(164, 88);
                expansion.spellLabels[index].text = GameText.Format("ui.skill.empty.slot", index + 1);
                button.gameObject.SetActive(index < 3); EditorUtility.SetDirty(button); EditorUtility.SetDirty(rect);
            }
            EditorUtility.SetDirty(expansion);
        }
        foreach (var binding in UnityEngine.Object.FindObjectsByType<GameTextBinding>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { binding.Refresh(); EditorUtility.SetDirty(binding.GetComponent<TMPro.TextMeshProUGUI>()); }
        foreach (var book in UnityEngine.Object.FindObjectsByType<SpellbookView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            book.ConfigureLayout(3); EditorUtility.SetDirty(book);
            foreach (var rect in book.GetComponentsInChildren<RectTransform>(true)) EditorUtility.SetDirty(rect);
            foreach (var label in book.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true)) EditorUtility.SetDirty(label);
        }
        BehemothTextEditor.ExportDefault();
        var settings = AssetDatabase.FindAssets("t:RunBalanceSettings").Select(guid => AssetDatabase.LoadAssetAtPath<RunBalanceSettings>(AssetDatabase.GUIDToAssetPath(guid))).First();
        Save(settings); PrepareGrowth(settings);
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (scene.path == "Assets/Scenes/MainGameScene.unity") EditorSceneManager.SaveScene(scene);
        content.skillRevision = 6; Save(content);
    }
}
