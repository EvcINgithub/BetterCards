using BetterCards.Core;
namespace BetterCards.Modular;
internal static class BundledProfileCatalog
{
    internal static ConfigurationProfile[] Current(bool splitActions = true)=>BuiltIn099Profiles.Read(splitActions).Where(p=>p.Id=="builtin-all-complete-0099")
        .Concat(HistoricalProfiles.Read(splitActions)).Select(p=>{
            var version=p.Id=="builtin-all-complete-0099"?"0.99":"0."+p.Id.Split('-')[^1];
            return new ConfigurationProfile(p.Id,version+" 全卡方案",p.Document.Configuration){Description=
                $"卡牌采用 {version} 规则；愚者采用 {(version is "0.113" or "0.115"?version:"0.114")}。全部解锁，可自由编辑。怪物与事件沿用游戏 0.115。"};
        }).ToArray();
    internal static void Install(ConfigurationProfiles profiles)
    {
        var desired=Current();
        FoolOfficialText.Initialize(desired.Single(p=>p.Id=="builtin-history-115").Configuration);
        var legacy=BuiltIn099Profiles.Read(false).Concat(HistoricalProfiles.Read(false)).ToDictionary(p=>p.Id,p=>new List<CardConfiguration>{p.Document.Configuration});
        foreach(var (id,versions) in legacy){
            versions.AddRange(PreviousSplits(versions[0]));
            // Retired role-only presets may already use the current split actions.
            if(!id.StartsWith("builtin-history-"))
                versions.Add(SplitCardActions.ForDefaults(versions[0]));
        }
        foreach(var p in HistoricalProfiles.Read(false)){
            legacy[p.Id+"-fightme-fix"]=[..legacy[p.Id],desired.Single(d=>d.Id==p.Id).Configuration];
            var old=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(p.Document.Configuration));
            var effect=old.Cards.FirstOrDefault(c=>c.Replaces=="CARD.FIGHT_ME")?.Effects.FirstOrDefault(e=>e.Template=="RolePower.StrengthPower"&&e.Target==EffectTarget.SelectedEnemy);
            if(effect!=null){effect.Numbers["amount"]=new(3,1);legacy[p.Id].Add(old);}
        }
        legacy["default"]=[ModularRuntime.DefaultsFor("0.113")];
        legacy["builtin-fool-0113"]=[ModularRuntime.DefaultsFor("0.113")];
        legacy["builtin-fool-0114"]=[ModularRuntime.Defaults,desired.Single(p=>p.Id=="builtin-history-114").Configuration];
        legacy["builtin-all-0114"]=[ModularRuntime.AllDefaults];
        profiles.ReconcileCatalog(desired,legacy);
    }
    internal static IEnumerable<CardConfiguration> PreviousSplits(CardConfiguration original)
    {
        var v19=original with { Cards=original.Cards.Select(SplitCardActions.For01619).ToList() };
        yield return v19;
        yield return v19 with { Cards=v19.Cards.Select(c=>IndependentCardActions.ForDefaults(c,use01620Templates:true)).ToList() };
        var v21=v19 with { Cards=v19.Cards.Select(c=>IndependentCardActions.ForDefaults(c)).ToList() };
        yield return v21;
        yield return v21 with { Cards=v21.Cards.Select(c=>CardActionReview.ForDefaults(c,use01622Reboot:true)).ToList() };
    }
}
