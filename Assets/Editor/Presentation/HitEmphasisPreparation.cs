using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

// A one-time introduction of the new presentation fields. After this version is
// saved, reopening/recompiling never replaces designer-authored settings or None.
[InitializeOnLoad]
internal static class HitEmphasisPreparation
{
    internal const int CurrentVersion = 2;
    const string TablePath = "Assets/Data/Combat/Resources/HitFxTable.asset";
    static HitEmphasisPreparation() => EditorApplication.delayCall += Prepare;

    internal static void Prepare()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        { EditorApplication.delayCall += Prepare; return; }
        var table = AssetDatabase.LoadAssetAtPath<HitFxTable>(TablePath);
        if (table == null || table.EmphasisVersion >= CurrentVersion) return;
        if (table.EmphasisVersion < 1)
        {
        foreach (HitFxType type in Enum.GetValues(typeof(HitFxType)))
        {
            var entry = table.entries.FirstOrDefault(value => value != null && value.type == type);
            if (entry == null) { entry = new HitFxEntry { type = type }; table.entries.Add(entry); }
            entry.emphasis = InitialProfile(type);
        }
        foreach (var guid in AssetDatabase.FindAssets("t:MonsterAttackData", new[] { "Assets/Data" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            // Historical art-layout templates still use the pre-HitData contract.
            // Resaving those through today's class would discard legacy tuning.
            if (!File.ReadLines(path).Any(line => line == "  hit:")) continue;
            var attack = AssetDatabase.LoadAssetAtPath<MonsterAttackData>(path);
            if (attack?.hit == null || attack.hit.hitFxType != HitFxType.None) continue;
            attack.hit.hitFxType = attack.type == MonsterAttackType.Charge ? HitFxType.MonsterHeavy : HitFxType.MonsterStrike;
            EditorUtility.SetDirty(attack);
            AssetDatabase.SaveAssetIfDirty(attack);
        }
        }
        // Some live monster references still target older illustration-layout
        // attack assets. Read their authored numbers before Unity's new class
        // can replace absent HitData with constructor defaults.
        foreach (var guid in AssetDatabase.FindAssets("t:MonsterAttackData", new[] { "Assets/Data" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var text = File.ReadAllText(path);
            if (Regex.IsMatch(text, @"^  hit:\r?$", RegexOptions.Multiline)) continue;
            var amount = Regex.Match(text, @"^  damage: ([^\r\n]+)", RegexOptions.Multiline);
            var guard = Regex.Match(text, @"^  shieldDamage: ([^\r\n]+)", RegexOptions.Multiline);
            var type = Regex.Match(text, @"^  type: (\d+)", RegexOptions.Multiline);
            if (!amount.Success || !guard.Success || !type.Success) continue;
            var newline = text.Contains("\r\n") ? "\r\n" : "\n";
            var hit = "  hit:" + newline + "    hitId: 0" + newline + "    damage:" + newline
                + "      basis: 0" + newline + "      amount: " + amount.Groups[1].Value + newline
                + "      guardAmount: " + guard.Groups[1].Value + newline
                + "    hitFxType: " + (type.Groups[1].Value == "1" ? "12" : "11") + newline + "    hitApplyBuff: []" + newline;
            File.WriteAllText(path, text.TrimEnd('\r', '\n') + newline + hit, new System.Text.UTF8Encoding(false));
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        // Version two only selects the new common weapon presets. It does not
        // re-enable a monster attack or overwrite any profile edited after v1.
        foreach (var guid in AssetDatabase.FindAssets("t:PlayerCombatData", new[] { "Assets/Data/Characters" }))
        {
            var player = AssetDatabase.LoadAssetAtPath<PlayerCombatData>(AssetDatabase.GUIDToAssetPath(guid));
            var changed = false;
            if (player.normalHit != null && player.normalHit.hitFxType == HitFxType.None)
            { player.normalHit.hitFxType = HitFxType.Weak; changed = true; }
            if (player.chargeHit != null && player.chargeHit.hitFxType == HitFxType.None)
            { player.chargeHit.hitFxType = HitFxType.Strong; changed = true; }
            if (changed) { EditorUtility.SetDirty(player); AssetDatabase.SaveAssetIfDirty(player); }
        }
        table.EmphasisVersion = CurrentVersion;
        EditorUtility.SetDirty(table);
        AssetDatabase.SaveAssetIfDirty(table);
        if (!table.TryValidate(out var error)) Debug.LogError(error, table);
    }

    static HitEmphasisProfile InitialProfile(HitFxType type)
    {
        var profile = new HitEmphasisProfile();
        switch (type)
        {
            case HitFxType.Strong:
                profile.enabled = true; profile.zoomMultiplier = 1.16f; profile.rollDegrees = -2.2f;
                profile.holdSeconds = .38f; profile.slowScale = .08f; profile.slowSeconds = .42f; break;
            case HitFxType.Heavy:
                profile.enabled = true; profile.zoomMultiplier = 1.22f; profile.rollDegrees = -3;
                profile.holdSeconds = .52f; profile.recoverySeconds = .3f;
                profile.slowScale = .06f; profile.slowSeconds = .56f; break;
            case HitFxType.MonsterStrike:
                profile.enabled = true; profile.zoomMultiplier = 1.12f; profile.rollDegrees = 2;
                profile.holdSeconds = .32f; profile.slowScale = .1f; profile.slowSeconds = .36f; break;
            case HitFxType.MonsterHeavy:
                profile.enabled = true; profile.zoomMultiplier = 1.2f; profile.rollDegrees = 3;
                profile.holdSeconds = .48f; profile.recoverySeconds = .3f;
                profile.slowScale = .06f; profile.slowSeconds = .52f; break;
        }
        return profile;
    }
}
