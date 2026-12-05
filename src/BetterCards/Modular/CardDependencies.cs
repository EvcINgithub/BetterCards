using BetterCards.Core;
namespace BetterCards.Modular;
internal static class CardDependencies
{
    private static readonly Lazy<HashSet<string>> UniqueSpecials=new(()=>RoleCatalog.SpecialActions.Concat(RoleCatalog.HistoryExtraActions)
        .Where(a=>a.Pool is "Event" or "Curse" or "Status").Select(a=>a.Name).Distinct()
        .Select(name=>RoleCatalog.Native(name).Id.ToString())
        .Concat(SpecialDependencies.Sources.Where(p=>p.Value.Contains("怪物")).Select(p=>"CARD."+p.Key))
        .Concat(["CARD.WITHER","CARD.AMNESIA","CARD.ABUNDANCE"]).ToHashSet(StringComparer.Ordinal));

    internal static bool IsUniqueSpecial(string? original)=>original!=null && UniqueSpecials.Value.Contains(original);
    internal static bool CanCopy(ModularCardDefinition card)=>!IsUniqueSpecial(card.Replaces)&&!IsUniqueSpecial(card.SourceCard);
    internal static string CopyReason(ModularCardDefinition card)=>$"「{card.Name}」是受保护的唯一牌，不能复制为独立新牌。跨方案请使用覆盖对应卡牌。";

    internal static CardConfiguration PinSpecials(CardConfiguration config)
    {
        var covered=ModularRuntime.CoveredOriginals(config);
        var required=(config.RequiredSpecialCards??[]).Concat((config.Cards??[]).Select(c=>c?.Replaces).OfType<string>()
            .Where(id=>IsUniqueSpecial(id)&&!covered.Contains(id))).Distinct().Order(StringComparer.Ordinal).ToArray();
        return config with{RequiredSpecialCards=required.Length==0?null:required};
    }

    internal static IEnumerable<string> ValidateUniqueSpecials(CardConfiguration config)
    {
        var present=config.Cards.Select(c=>c.Replaces).OfType<string>().ToHashSet();
        var required=ModularRuntime.CoveredOriginals(config).Where(IsUniqueSpecial).Concat(config.RequiredSpecialCards??[]).Distinct();
        foreach(var id in required){
            if(!IsUniqueSpecial(id)){yield return $"无效的特殊牌保护身份：{id}";continue;}
            if(!present.Contains(id))yield return $"方案缺少受保护的唯一牌：{RoleText.Titles.GetValueOrDefault(id[5..],id)}。请恢复其定义。";
        }
        foreach(var c in config.Cards.Where(c=>IsUniqueSpecial(c.SourceCard)&&c.SourceCard!=c.Replaces))
            yield return $"「{c.Name}」引用了受保护的唯一牌 {c.SourceCard}，不能作为独立副本。";
    }

    internal static string? DeletionReason(CardConfiguration config,ModularCardDefinition card)
    {
        if(IsUniqueSpecial(card.Replaces))return "受保护的唯一牌。可编辑或跨方案覆盖，不能删除或创建独立副本。";
        if(card.Replaces is not {} original||!ModularRuntime.CoveredOriginals(config).Contains(original))return null;
        if (original=="CARD.SADNESS" && config.Cards.Any(c => c.Id!=card.Id && c.Tags.Contains("Sadness"))) return null;
        var id=original.Replace("CARD.","");
        return new[]{"SHIV","SOUL","SOVEREIGN_BLADE","JOY","SADNESS"}.Concat(SpecialDependencies.FixedTargets).Contains(id)
            ? "被"+SpecialDependencies.Sources.GetValueOrDefault(id,"原版药水、遗物或角色机制")+"固定引用。可修改效果或关闭奖励，但不能删除定义。":null;
    }
    private static readonly Dictionary<string,string[]> Required=new(StringComparer.Ordinal){
        ["Legacy099.Begone"]=["MINION_DIVE_BOMB"],["Legacy099.Charge"]=["MINION_STRIKE"],
        ["Legacy099.SoulToDraw"]=["SOUL"],["Legacy099.Seance"]=["SOUL"],
        ["GenerateModularSadness"]=["SADNESS"],["TransformSelfToSadness"]=["SADNESS"],["ApplyEnnui"]=["SADNESS"],
        ["GenerateModularJoy"]=["JOY"],["TransformRandomSadnessToJoy"]=["JOY"],["TransformSadnessToJoyBatch"]=["JOY"],["GenerateJoyForOtherAllies"]=["JOY"],["ApplySelf.LegacyEcstasy"]=["JOY"],
        ["ExhaustShotsCreateTheShot"]=["THE_SHOT"],["TransformHandToTheShot"]=["THE_SHOT"],
        ["Forge"]=["SOVEREIGN_BLADE"],
        ["GenerateShivsInHand"]=["SHIV"],
        ["SoulsPerEnergyX"]=["SOUL"],[SplitCardActions.SoulDraw]=["SOUL"],[SplitCardActions.SoulDiscard]=["SOUL"],[SplitCardActions.SoulHand]=["SOUL"],
        ["Role.Begone.0"]=["MINION_STRIKE"],["Role.Charge.0"]=["MINION_DIVE_BOMB"],["Role.Guards.0"]=["MINION_SACRIFICE"],
        ["RolePower.InfiniteBladesPower"]=["SHIV"],["RolePower.SoulboundPower"]=["SOUL"]
    };
    private static readonly HashSet<string> ShivActions=["BladeDance","BladeOfInk","BladeSymphony","CloakAndDagger","FanOfKnives","HiddenDaggers","LeadingStrike","StormOfSteel","UpMySleeve"];
    private static readonly HashSet<string> SoulActions=["CaptureSpirit","Dirge","GlimpseBeyond","GraveWarden","Reave","Severance"];
    internal static IEnumerable<string> Validate(CardConfiguration config)
    {
        var present=config.Cards.Where(c=>c!=null&&c.Replaces!=null).Select(c=>c.Replaces!).ToHashSet();
        if (config.Cards.Any(c => c.Tags.Contains("Sadness"))) present.Add("CARD.SADNESS");
        var covered=ModularRuntime.CoveredOriginals(config);
        foreach(var card in config.Cards.Where(c=>c?.Effects!=null))foreach(var effect in card.Effects.Where(e=>e!=null)){
            var required=Required.GetValueOrDefault(effect.Template,[]).AsEnumerable();
            var parts=effect.Template.Split('.');
            if(parts.Length==3 && parts[0]=="Role"){
                if(ShivActions.Contains(parts[1]))required=required.Append("SHIV");
                if(SoulActions.Contains(parts[1]))required=required.Append("SOUL");
            }
            foreach(var id in required.Distinct())if(covered.Contains("CARD."+id)&&!present.Contains("CARD."+id))
                yield return $"「{card.Name}」的模块 {effect.Template} 需要 {id}；请恢复该衍生牌，或先移除引用它的模块。";
        }
        // These targets also have native fixed generators outside the editable card modules.
        // Keeping them as non-reward tokens permits deleting any ordinary card without a hidden fallback.
        foreach(var id in new[]{"SHIV","SOUL","SOVEREIGN_BLADE","JOY","SADNESS"}.Concat(SpecialDependencies.FixedTargets))
            if(covered.Contains("CARD."+id)&&!present.Contains("CARD."+id))yield return $"{RoleText.Titles.GetValueOrDefault(id,id)} 仍被{SpecialDependencies.Sources.GetValueOrDefault(id,"原版药水、遗物或角色机制")}固定引用。请保留其定义；可以清空或重做效果、关闭「进入奖励」，不能让外部生成入口引用不存在的牌。";
    }
}
