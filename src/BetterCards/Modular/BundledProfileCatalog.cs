using BetterCards.Core;
namespace BetterCards.Modular;
internal static class BundledProfileCatalog
{
    internal static ConfigurationProfile[] Current()=>BuiltIn099Profiles.Read().Where(p=>p.Id=="builtin-all-complete-0099")
        .Concat(HistoricalProfiles.Read()).Select(p=>{
            var version=p.Id=="builtin-all-complete-0099"?"0.99":"0."+p.Id.Split('-')[^1];
            return new ConfigurationProfile(p.Id,version+" 全卡方案",p.Document.Configuration){Description=
                $"卡牌采用 {version} 规则；愚者采用 {(version=="0.113"?"0.113":"0.114")}。全部解锁，可自由编辑。怪物与事件沿用游戏 0.114。"};
        }).ToArray();
    internal static void Install(ConfigurationProfiles profiles)
    {
        var desired=Current();
        var legacy=BuiltIn099Profiles.Read().Concat(HistoricalProfiles.Read()).ToDictionary(p=>p.Id,p=>new List<CardConfiguration>{p.Document.Configuration});
        foreach(var p in HistoricalProfiles.Read()){
            legacy[p.Id+"-fightme-fix"]=[p.Document.Configuration];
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
}
