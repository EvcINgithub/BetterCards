using BetterCards.Core;
namespace BetterCards.Modular;

internal static class ProfileComposition
{
    internal static readonly string[] Sections=["Ironclad","Silent","Regent","Necrobinder","Defect","Fool","Colorless","Event","Curse","Status","Token"];
    internal static readonly string[] Labels=["铁甲战士","静默猎手","储君","亡灵契约师","故障机器人","愚者","无色","公共事件牌","公共诅咒","公共状态牌","其它衍生牌"];
    private static readonly Dictionary<string,string> Families=new(){["SHIV"]="Silent",["SOUL"]="Necrobinder",["SOVEREIGN_BLADE"]="Regent",["MINION_STRIKE"]="Regent",["MINION_DIVE_BOMB"]="Regent",["MINION_SACRIFICE"]="Regent",["JOY"]="Fool",["SADNESS"]="Fool",["THE_SHOT"]="Fool"};
    internal static string Section(ModularCardDefinition card)
    {
        if(Sections.Take(6).Contains(card.RewardPool))return card.RewardPool;
        var original=card.Replaces??card.SourceCard;
        return original!=null&&Families.TryGetValue(original.Replace("CARD.",""),out var role)?role:card.RewardPool;
    }
    // A partial source means native 0.114 rules outside its covered scope. Expand only
    // those uncovered sections; intentionally removed cards in a covered scope stay removed.
    private static CardConfiguration Expand(CardConfiguration config)
    {
        var covered=ModularRuntime.CoveredOriginals(config);
        var cards=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(config)).Cards;
        var defaults=HistoricalProfiles.Read().Single(p=>p.Id=="builtin-history-114").Document.Configuration;
        foreach(var card in defaults.Cards){
            if(config.Scope=="AllCards" && CardDependencies.IsUniqueSpecial(card.Replaces))continue;
            if(card.Replaces!=null&&!covered.Contains(card.Replaces)&&!cards.Any(c=>c.Id==card.Id||c.Replaces==card.Replaces))cards.Add(card);
        }
        return config with{Scope="AllCards",Cards=cards};
    }
    internal static CardConfiguration Compose(CardConfiguration baseline,CardConfiguration source,IReadOnlySet<string> sections)
    {
        if(sections.Count==0||sections.Any(s=>!Sections.Contains(s)))throw new InvalidDataException("请至少选择一个要复制的角色或公共牌池。");
        var target=Expand(baseline);var incoming=Expand(source).Cards.Where(c=>sections.Contains(Section(c))).ToList();
        var incomingOriginals=incoming.Select(c=>c.Replaces).OfType<string>().ToHashSet();
        var remaining=target.Cards.Where(c=>!sections.Contains(Section(c))
            || CardDependencies.IsUniqueSpecial(c.Replaces)&&!incomingOriginals.Contains(c.Replaces!)).ToList();
        foreach(var card in incoming)if(remaining.Any(c=>c.Id==card.Id||(card.Replaces!=null&&c.Replaces==card.Replaces)))
            throw new InvalidDataException("「"+card.Name+"」与保留部分的卡牌身份冲突。请同时选择其所在角色或先调整卡牌归属。");
        var result=target with{RuleVersion=sections.Contains("Fool")?source.RuleVersion:baseline.RuleVersion,Cards=remaining.Concat(incoming).ToList()};
        result=CardDependencies.PinSpecials(result);
        ModularRuntime.ValidateComplete(result);
        return ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(result));
    }
}
