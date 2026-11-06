#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using DungeonSlash;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public sealed class SkillFeatureLiveProbe : MonoBehaviour
{
    const string Folder = "Docs/Production/Skills-2026-11-02/";
    CombatController combat;
    CombatInputController input;
    CombatSceneView scene;
    RunController run;
    RunExpansionView expansion;
    PlayerCombatData previous;
    bool background;
    int failures;
    void Awake() { previous = RunSession.SelectedCharacter; background = Application.runInBackground; Application.runInBackground = true; }
    void OnDestroy() { RunSession.SelectedCharacter = previous; Application.runInBackground = background; if (input != null) input.GuardModifierForVerification = null; }
    void Check(bool passed, string label)
    {
        File.AppendAllText(Folder + "Runtime.txt", (passed ? "PASS " : "FAIL ") + label + "\n");
        if (!passed) failures++;
    }
    void Contact(string method, params object[] values) => typeof(CombatInputController).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(input, values);
    Vector2 ScreenAt(Vector2 logical) => RectTransformUtility.WorldToScreenPoint(scene.UiCamera, scene.LogicalArea.TransformPoint(logical));
    public void Run() => StartCoroutine(SafeMatrix());
    IEnumerator SafeMatrix()
    {
        var matrix = Matrix();
        while (true)
        {
            object yielded;
            try { if (!matrix.MoveNext()) yield break; yielded = matrix.Current; }
            catch (Exception exception)
            {
                Directory.CreateDirectory(Folder); File.AppendAllText(Folder + "Runtime.txt", "EXCEPTION " + exception + "\n");
                UnityEditor.EditorApplication.delayCall += () => UnityEditor.EditorApplication.isPlaying = false; yield break;
            }
            yield return yielded;
        }
    }
    IEnumerator Capture(string name)
    {
        yield return new WaitForEndOfFrame();
        var texture = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Folder + name + ".png", texture.EncodeToPNG()); Destroy(texture);
    }
    IEnumerator Stroke(int contactId, Vector2 start, Vector2 end, bool release = true)
    {
        Contact("Begin", contactId, ScreenAt(start)); yield return null;
        Contact("Move", contactId, ScreenAt(Vector2.Lerp(start, end, .3f))); yield return null;
        Contact("Move", contactId, ScreenAt(Vector2.Lerp(start, end, .6f))); yield return null;
        Contact("Move", contactId, ScreenAt(end));
        if (release) Contact("End", contactId, ScreenAt(end), false);
        yield return null;
    }
    IEnumerator Matrix()
    {
        Directory.CreateDirectory(Folder); File.WriteAllText(Folder + "Runtime.txt", "Existing Unity Editor. Scoped production pointer Begin/Move/End + live combat. Practice monsters cloned. No DPS/balance suite.\n");
        yield return null; yield return null;
        var practice = new GameObject("Skill practice setup").AddComponent<OctoberReviewLiveProbe>(); practice.Setup(CharacterKind.Warrior, false);
        combat = Object.FindFirstObjectByType<CombatController>(); input = Object.FindFirstObjectByType<CombatInputController>();
        scene = Object.FindFirstObjectByType<CombatSceneView>(); run = Object.FindFirstObjectByType<RunController>(); expansion = Object.FindFirstObjectByType<RunExpansionView>();
        input.GuardModifierForVerification = false;
        foreach (var flow in Object.FindObjectsByType<GameFlowController>(FindObjectsSortMode.None)) flow.enabled = false;
        var source = combat.Enemies[0].Data;
        var encounter = ScriptableObject.CreateInstance<EncounterData>(); encounter.displayName = "스킬 입력 검증";
        encounter.members.Add(new EncounterMember { monster = source, offset = new Vector2(-260, 0) });
        encounter.members.Add(new EncounterMember { monster = source, offset = new Vector2(260, 0) });
        combat.ResetEncounter(); combat.PrepareFixedEncounter(run.State, encounter, 1); combat.BeginPreparedCombat(); expansion.HideModal();
        yield return null; yield return null;
        Check(run.State.SkillSlotCapacity == 3 && run.State.Spellbook.Count == 1 && run.State.SelectedSkill.displayName == "열참", "Warrior starts with only 열참 and three slots");
        Check(run.State.Spellbook.All(skill => skill.Cooldown == 0), "skills ready at combat start");
        Check(run.AvailablePerks.Count(perk => PerkSystem.IsAvailable(perk, run.State)) == 14, "Warrior reward pool contains exactly fourteen requested perks");
        var active = (IList)typeof(CombatController).GetField("activeMonsters", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(combat);
        var positionProperty = active[0].GetType().GetProperty("Position");
        var first = (Vector2)positionProperty.GetValue(active[0]); var second = (Vector2)positionProperty.GetValue(active[1]);
        var start = first + Vector2.left * 260; var end = second + Vector2.right * 260;
        File.AppendAllText(Folder + "Runtime.txt", $"GEOMETRY first={first} second={second} start={start} end={end}\n");
        var hp = combat.Enemies.Select(enemy => enemy.CurrentHp).ToArray();
        yield return Stroke(-2, start, end);
        Check(combat.Enemies.Select((enemy, index) => enemy.CurrentHp < hp[index]).All(value => value), "right stroke hits every crossed enemy even though endpoint is beyond both");
        Check(run.State.SpellCasts == 1 && run.State.RuntimeFor(run.State.SelectedSkill).Cooldown > 0, "quick stroke triggers without casting hold, exactly once");
        Check(Mathf.Abs(combat.Player.CurrentMp - 22) < .25f, "one stroke spends MP once");
        var beforeMp = combat.Player.CurrentMp;
        Check(!combat.TryUseSkill(run.State.SelectedSkill, new AttackSegment(start, end, combat.Player.SegmentWidth)) && Mathf.Approximately(beforeMp, combat.Player.CurrentMp), "cooldown rejection preserves MP");
        yield return Capture("SkillHUD");
        run.State.LearnSpell(combat.Content.spells.First(skill => skill.HasWeaponDamage && skill.indicators.Count == 5 && skill.CanUse(CharacterKind.Warrior)), true);
        run.State.CycleSkill(1); var flurry = run.State.SelectedSkill;
        Check(flurry.displayName == "연속베기", "wheel selection cycles equipped skills");
        combat.Player.StartAttackCooldown(); hp = combat.Enemies.Select(enemy => enemy.CurrentHp).ToArray();
        yield return Stroke(-2, end, start);
        yield return new WaitForSeconds(.7f);
        var expected = combat.Player.NormalAttackDamage * flurry.hits[0].damage.amount * flurry.indicators.Count;
        Check(combat.Enemies.Select((enemy, index) => Mathf.Abs(hp[index] - enemy.CurrentHp - expected) < .1f).All(value => value), "five authored hits apply to both crossed enemies during weapon recovery");
        Check(Mathf.Abs(combat.Player.CurrentMp - 10) < 1, "five-hit skill charges one MP payment");
        Check(run.State.RuntimeFor(run.State.SkillAt(0)).Cooldown > 0 && run.State.RuntimeFor(flurry).Cooldown > 0, "switching skills retains both independent cooldowns");
        Check(input.CastingSeconds == 0 && !input.SpellAim.HasValue, "no casting bar or endpoint spell guide");
        combat.Player.RefillMp(); run.State.RuntimeFor(flurry).ResetCooldown(); beforeMp = combat.Player.CurrentMp;
        Contact("Begin", -2, ScreenAt(start));
        yield return new WaitForSeconds(.8f);
        Check(Mathf.Approximately(beforeMp, combat.Player.CurrentMp) && input.ChargeProgress == 0, "holding right button neither spends MP nor charges");
        Contact("End", -2, ScreenAt(start), true);
        Check(Mathf.Approximately(beforeMp, combat.Player.CurrentMp), "canceled skill spends no MP");
        combat.Player.TrySpendMp(combat.Player.CurrentMp); beforeMp = combat.Player.CurrentMp;
        Check(!combat.TryUseSkill(flurry, new AttackSegment(start, end, combat.Player.SegmentWidth)) && Mathf.Approximately(beforeMp, combat.Player.CurrentMp), "insufficient MP rejects without cooldown consumption");
        combat.Player.RefillMp(); run.State.RuntimeFor(flurry).ResetCooldown();
        hp = combat.Enemies.Select(enemy => enemy.CurrentHp).ToArray();
        yield return Stroke(-2, start + Vector2.up * 330, end + Vector2.up * 330);
        Check(combat.Enemies.Select((enemy, index) => Mathf.Approximately(enemy.CurrentHp, hp[index])).All(value => value), "off-path stroke does not automatically target enemies");
        combat.Player.ResetAttackCooldown(); hp = combat.Enemies.Select(enemy => enemy.CurrentHp).ToArray();
        yield return Stroke(1001, start, end);
        Check(combat.Enemies.Select((enemy, index) => enemy.CurrentHp < hp[index]).All(value => value), "left normal attack still traverses both enemies");
        combat.Player.ResetAttackCooldown();
        Contact("Begin",1002,ScreenAt(start));
        var held=0f;
        while(held<combat.Player.CurrentChargeDuration+.06f) { Contact("Move",1002,ScreenAt(start));held+=Time.deltaTime;yield return null; }
        Contact("Move",1002,ScreenAt(end));Contact("End",1002,ScreenAt(end),false);
        var prepared=(CharacterAttack)typeof(CombatController).GetField("currentAttack",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(combat);
        Check(prepared.Charged,"left held swipe retains authored charge attack");
        var cleanse=combat.Content.spells.FirstOrDefault(skill=>skill.IsActorTargeted&&skill.hits.SelectMany(hit=>hit.hitApplyBuff).Any(buff=>buff.Units.Any(unit=>unit.effects.Any(effect=>effect.effectType==EffectType.Cleanse))));
        if(cleanse!=null)
        {
            run.State.RememberSpell(cleanse);run.State.EquipKnownSkill(1,cleanse);run.State.SelectSkill(1);
            run.State.RuntimeFor(cleanse).ResetCooldown();combat.Player.RefillMp();run.State.ApplyPoison(6,.15f);
            var casts=run.State.SpellCasts;
            yield return Stroke(-2,start+Vector2.up*330,end+Vector2.up*330);
            Check(run.State.SpellCasts==casts+1&&run.State.PoisonStacks==0,"self-target cleanse uses ordinary swipe without requiring an enemy or endpoint target");
            run.State.EquipKnownSkill(1,flurry);
        }
        Contact("Begin", 2001, ScreenAt(start)); Contact("Begin", 2002, ScreenAt(end)); yield return null;
        Contact("End", 2001, ScreenAt(start), true);
        var contacts = (IDictionary)typeof(CombatInputController).GetField("contacts", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(input);
        Check(contacts.Contains(2002), "lifting one sustained contact preserves the other");
        for (var cycle = 0; cycle < 3; cycle++)
        {
            Contact("Begin", 2001, ScreenAt(start)); yield return null;
            Contact("End", 2001, ScreenAt(start), true);
            Check(contacts.Contains(2002), "overlap lift/repress cycle " + (cycle + 1) + " preserves held contact");
        }
        Contact("End", 2002, ScreenAt(end), true);
        var relic = combat.Content.equipment.First(item => item.id == "AdditionalSkillSlot");
        Check(run.State.TryEquip(relic) && run.State.SkillSlotCapacity == 4, "slot relic adds one equipment slot");
        var additional = combat.Content.spells.Where(skill => !skill.HasWeaponDamage && !skill.IsActorTargeted && skill.CanUse(CharacterKind.Warrior) && run.State.RuntimeFor(skill) == null).Take(3).ToArray();
        Check(run.State.LearnSpell(additional[0]) && run.State.LearnSpell(additional[1]) && !run.State.HasEmptySkillSlot, "new skills fill any free slot regardless of old direction");
        Check(!run.State.LearnSpell(additional[2]) && run.State.RememberSpell(additional[2]), "full slots retain a separately learned skill in storage");
        combat.InputPaused = true;
        expansion.ShowSpellbook();
        if (expansion.spellbookView != null) expansion.spellbookView.Open(run.State);
        Check(expansion.spellbookView.slots.Count(slot => slot.gameObject.activeSelf) == 4, "skill management displays expanded slots");
        var book = expansion.spellbookView;
        book.SelectSkillSlot(1); book.Preview(additional[2]); book.equip.onClick.Invoke();
        Check(run.State.SkillAt(1) == additional[2] && run.State.RuntimeFor(flurry) != null, "management button replaces chosen slot and preserves previous skill in storage");
        run.State.EquipKnownSkill(1, flurry); book.SelectSkillSlot(1);
        Canvas.ForceUpdateCanvases();
        foreach (var label in book.slotLabels) label.ForceMeshUpdate();
        book.description.ForceMeshUpdate(); book.preparedName.ForceMeshUpdate();
        Check(book.slotLabels.Where(label => label.gameObject.activeInHierarchy).All(label => !label.isTextOverflowing) && !book.description.isTextOverflowing && !book.preparedName.isTextOverflowing, "skill management slot labels, description and instructions fit their boxes");
        yield return Capture("SkillManagement"); expansion.HideModal(); combat.InputPaused = false;
        VerifyPerks(start, end);
        VerifyStatPerks();
        VerifyGrowth();
        File.AppendAllText(Folder + "Runtime.txt", "COMPLETE failures=" + failures + "\n");
        yield return Capture("VerifiedCombat");
        UnityEditor.EditorApplication.delayCall += () => UnityEditor.EditorApplication.isPlaying = false;
    }
    void VerifyPerks(Vector2 start, Vector2 end)
    {
        var perks = run.AvailablePerks.Where(perk => PerkSystem.IsAvailable(perk, run.State)).ToArray();
        var guard = perks.First(perk => perk.modifiers.Any(modifier => modifier.kind == ModifierKind.GuardEfficiency));
        run.Perks.Apply(run.State, guard, false); input.GuardModifierForVerification = true;
        combat.SetManualGuard(true); var before = combat.Player.ShieldCurrent;
        new DamageResolver().ApplyToPlayer(combat.Player, new DamageRequest(DamageType.MonsterAttack, 10, 10, true, combat.Enemies[0]));
        Check(Mathf.Abs(before - combat.Player.ShieldCurrent - 9.4f) < .01f, "guard efficiency reduces shield cost from ten to 9.4");
        input.GuardModifierForVerification = false; combat.SetManualGuard(false);
        var scars = perks.First(perk => perk.abilitySource != null && perk.abilitySource.abilities.Any(ability => ability.effects.Any(effect => effect.effectType == EffectType.DetonateBuff)));
        run.Perks.Apply(run.State, scars, false);
        combat.Player.ResetAttackCooldown(); combat.ExecuteAttack(new AttackSegment(start, end, combat.Player.SegmentWidth), false);
        var buff = scars.abilitySource.abilities.SelectMany(ability => ability.effects).First(effect => effect.effectType == EffectType.DetonateBuff).buff;
        foreach (var enemy in combat.Enemies) enemy.Buffs.UpdateState(0);
        Check(combat.Enemies.All(enemy => enemy.Buffs.Has(buff)), "normal hit leaves independently inspectable scar on both enemies");
        combat.Player.ResetAttackCooldown(); combat.ExecuteAttack(new AttackSegment(start, end, combat.Player.SegmentWidth), true);
        foreach (var enemy in combat.Enemies) enemy.Buffs.UpdateState(0);
        Check(combat.Enemies.All(enemy => !enemy.Buffs.Has(buff)), "charge consumes each crossed enemy's scar");
    }
    void VerifyGrowth()
    {
        foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:ActGrowthBudget"))
        {
            var budget = UnityEditor.AssetDatabase.LoadAssetAtPath<ActGrowthBudget>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
            Check(Mathf.Approximately(budget.ExpectedPerkCount, 10) && Mathf.Approximately(budget.ExpectedRelicCount, 2), "act " + budget.act + " acquisition expectations are ten perks and two relics");
        }
        var warrior = run.State.Player.Data;
        foreach (var character in combat.Content.characters)
        {
            Check(character.startingSpells.Count > 0 && character.startingSpells.All(skill => skill.CanUse(character.character)), character.character + " starts with usable authored skills");
        }
        var slash = combat.Content.spells.First(skill => skill.displayName == "열참");
        Check(!slash.CanUse(CharacterKind.Wizard) && !slash.CanUse(CharacterKind.Barbarian) && slash.CanUse(CharacterKind.Rogue) && slash.CanUse(CharacterKind.Samurai), "blade skills enforce three allowed characters");
        var firstLoot = run.ClaimCombatLoot(999); var duplicate = run.ClaimCombatLoot(999);
        Check(!duplicate.Perk && !duplicate.Relic, "combat loot cannot be claimed twice");
    }
    void VerifyStatPerks()
    {
        var settings = UnityEditor.AssetDatabase.LoadAssetAtPath<RunBalanceSettings>(UnityEditor.AssetDatabase.GUIDToAssetPath(UnityEditor.AssetDatabase.FindAssets("t:RunBalanceSettings").First()));
        var perks = run.AvailablePerks.Where(perk => PerkSystem.IsAvailable(perk, run.State)).ToArray();
        foreach (var perk in perks.Where(perk => perk.modifiers.Count > 0))
        {
            var state = new RunState(run.State.Player.Data, settings);
            var player = state.Player;
            float Read(ModifierKind kind) => kind == ModifierKind.ShieldMax ? player.ShieldMax : player.BuffStat(kind);
            var before = perk.modifiers.Select(modifier => Read(modifier.kind)).ToArray();
            run.Perks.Apply(state, perk, false);
            if (perk.modifiers.All(modifier => modifier.kind is not ModifierKind.NormalShieldRegen and not ModifierKind.BrokenShieldRegen))
                Check(perk.modifiers.Select((modifier, index) => Mathf.Abs(Read(modifier.kind) - before[index] - modifier.value) < .0001f).All(value => value), "authored stat perk applies: " + perk.displayName);
            else
            {
                player.TrySetGuard(true);
                new DamageResolver().ApplyToPlayer(player, new DamageRequest(DamageType.MonsterAttack, 1, 10, true));
                player.TrySetGuard(false); var shield = player.ShieldCurrent;
                player.Tick(1);
                Check(player.ShieldCurrent >= Mathf.Min(player.ShieldMax, shield + 2), "authored shield recovery perk restores at least two shield per second");
            }
        }
        var fire = perks.First(perk => perk.abilitySource != null && perk.abilitySource.abilities.Any(ability => ability.effects.Any(effect => effect.effectType == EffectType.ElementDamage)));
        run.Perks.Apply(run.State, fire, false);
        var flurry = run.State.Spellbook.First(skill => skill.Data.displayName == "연속베기");
        flurry.ResetCooldown(); combat.Player.RefillMp();
        var beforeHp = combat.Enemies[0].CurrentHp;
        var active = (IList)typeof(CombatController).GetField("activeMonsters", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(combat);
        var position = (Vector2)active[0].GetType().GetProperty("Position").GetValue(active[0]);
        combat.TryUseSkill(flurry.Data, new AttackSegment(position + Vector2.left * 200, position + Vector2.right * 200, combat.Player.SegmentWidth));
        Check(beforeHp - combat.Enemies[0].CurrentHp >= combat.Player.NormalAttackDamage * .5f + 2 - .01f, "skill impact triggers authored on-hit fire damage");
    }
}
#endif
