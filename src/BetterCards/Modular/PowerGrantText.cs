using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using BetterCards.Core;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace BetterCards.Modular;

internal static class PowerGrantText
{
    // These powers are also card vocabulary. Keep their names visible alongside the rule.
    private static readonly HashSet<string> NamedStats =
    [
        "AIM_POWER", "STRETCH_POWER", "VIGOR_POWER", "DEXTERITY_POWER", "DOOM_POWER", "FOCUS_POWER",
        "INTANGIBLE_POWER", "PLATING_POWER", "POISON_POWER", "STRENGTH_POWER", "THORNS_POWER", "VULNERABLE_POWER", "WEAK_POWER"
    ];
    private static readonly Lazy<Dictionary<string,string>> ChinesePowers = new(() =>
    {
        const string path = "res://localization/zhs/powers.json";
        if (!Godot.FileAccess.FileExists(path)) return new();
        return JsonSerializer.Deserialize<Dictionary<string,string>>(Godot.FileAccess.GetFileAsString(path)) ?? new();
    });

    private sealed record Wording(string Title, string Rule, string? GrantRule);
    private static readonly Dictionary<Type,Wording?> ByType = new();

    private static Wording? Read(Type type)
    {
        if (ByType.TryGetValue(type, out var cached)) return cached;
        var id = ModelDb.GetId(type).Entry;
        var strings = ChinesePowers.Value;
        if (!strings.TryGetValue(id + ".title", out var title)) return ByType[type] = null;
        string Plain(string suffix) => Regex.Replace(strings.GetValueOrDefault(id + suffix, ""), @"\[/?(?:blue|gold|red|green|purple|b|i)\]", "");
        var smart = Plain(".smartDescription")
            .Replace("{energyPrefix:energyIcons(1)}", "能量").Replace("{singleStarIcon}", "星能")
            .Replace("{Amount:energyIcons()}", "{Amount}点能量").Replace("{Amount:starIcons()}", "{Amount}点星能");
        // A card grants a new amount. Owner names, combat counters and other live power
        // variables belong to an applied power and must not be read from an unowned preview.
        var rest = smart.Replace("{Amount}", "");
        var grantRule = smart.Contains("{Amount}") && !rest.Contains('{') && !rest.Contains('}') ? smart : null;
        return ByType[type] = new(title, Plain(".description"), grantRule);
    }

    internal static string? Describe(EffectDefinition effect, decimal amount, string displayAmount)
    {
        if (LocManager.Instance == null || !FoolPowerTemplates.PowerTypes.TryGetValue(effect.Template, out var type)
            || type.Assembly != typeof(PowerModel).Assembly || Read(type) is not {} text) return null;
        var id = ModelDb.GetId(type).Entry;
        var subject = effect.Target switch
        {
            EffectTarget.SelectedEnemy => "选定敌人", EffectTarget.AllEnemies => "所有敌人",
            EffectTarget.SelectedAlly => "选定队友", EffectTarget.AllAllies => "所有玩家",
            EffectTarget.RandomEnemy => "随机一名敌人", _ => ""
        };
        var unit = id is "STRENGTH_POWER" or "DEXTERITY_POWER" or "FOCUS_POWER" or "VIGOR_POWER" or "AIM_POWER" or "STRETCH_POWER" ? "点" : "层";
        if (amount < 0)
            return $"{subject}失去{(-amount).ToString(CultureInfo.InvariantCulture)}{unit}{text.Title}。";
        if (text.GrantRule is {} rule)
        {
            var prefix = NamedStats.Contains(id) ? $"{subject}获得{text.Title}：" : subject == "" ? "" : $"使{subject}获得以下效果：";
            return prefix + rule.Replace("{Amount}", displayAmount);
        }
        if (!NamedStats.Contains(id)) return null;
        var explanation = id == "DOOM_POWER" ? "在该生物的回合结束时，若其灾厄不低于生命值，该生物便会死亡。" : text.Rule;
        return $"{subject}获得{displayAmount}{unit}{text.Title}。{explanation}";
    }
}
