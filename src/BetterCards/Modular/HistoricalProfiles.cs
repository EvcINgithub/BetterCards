using BetterCards.Core;
namespace BetterCards.Modular;
internal static class HistoricalProfiles
{
    internal static IEnumerable<(string Id,ConfigurationProfileDocument Document)> Read(bool splitActions = true)
    {
        var assembly=typeof(HistoricalProfiles).Assembly;
        foreach(var resource in assembly.GetManifestResourceNames().Where(n=>n.StartsWith("BetterCards.ProfilesHistory.V",StringComparison.Ordinal)).OrderBy(n=>n,StringComparer.Ordinal)){
            using var stream=assembly.GetManifestResourceStream(resource)!;using var reader=new StreamReader(stream);
            var version=resource.Split('.')[2][1..];
            var document = ConfigurationJson.Read<ConfigurationProfileDocument>(reader.ReadToEnd());
            if(splitActions)document=document with {Configuration=SplitCardActions.ForDefaults(document.Configuration)};
            yield return ("builtin-history-"+version,document);
            if(version=="114"){
                yield return ("builtin-history-115",document with {
                    Name="0.115 全卡方案", Description="游戏 0.115.0 的卡牌规则。",
                    Configuration=Version115.Apply(document.Configuration)
                });
            }
        }
    }
    internal static void Install(ConfigurationProfiles profiles)
    {
        var existing=profiles.Read().Profiles.ToDictionary(p=>p.Id);
        profiles.EnsureBuiltIns(Read().Select(p=>{
            // Never rewrite a saved configuration or invalidate its existing runs.
            var revision=existing.TryGetValue(p.Id,out var old) &&
                ConfigurationJson.Write(old.Configuration)!=ConfigurationJson.Write(p.Document.Configuration);
            return new ConfigurationProfile(revision?p.Id+"-fightme-fix":p.Id,
                p.Document.Name+(revision?"（修正版）":""),p.Document.Configuration)
            {Description=p.Document.Description};
        }));
    }
}
internal static class HistoricalExtras
{
    private static readonly Lazy<ModularCardDefinition[]> Defaults=new(()=>new[]{Abundance,TheBall,Wither}.Concat(RoleCatalog.HistoryExtraActions.Select(a=>a.Name).Distinct().Select(RoleCatalog.Card)).ToArray());
    internal static IEnumerable<ModularCardDefinition> Definitions=>Defaults.Value;
    internal static ModularCardDefinition TheBall=>new(){Id="CARD.BETTER_CARDS_HISTORY_THE_BALL",Replaces="CARD.THE_BALL",Name="球",CardType="Attack",Rarity="Uncommon",VisualPool="Colorless",RewardPool="Colorless",Cost=new(1),Effects=[new(){InstanceId="effect1",Template="History108.TheBall",Target=EffectTarget.SelectedEnemy,Numbers=new(){["amount"]=new(10),["increase"]=new(10,5)}}]};
    internal static ModularCardDefinition Wither=>new(){Id="CARD.BETTER_CARDS_HISTORY_WITHER",Replaces="CARD.WITHER",Name="枯萎",CardType="Status",Rarity="Status",VisualPool="Status",RewardPool="Status",Cost=new(0),MaximumUpgradeLevel=0,Keywords=["Unplayable"],Effects=[new(){InstanceId="effect1",Template="History105.Wither",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(3),["increase"]=new(3)}}]};
    internal static ModularCardDefinition Abundance=>new(){Id="CARD.BETTER_CARDS_HISTORY_ABUNDANCE",Replaces="CARD.ABUNDANCE",Name="丰裕",CardType="Skill",Rarity="Ancient",VisualPool="Event",RewardPool="Event",Cost=new(1,-1),Keywords=["Exhaust"],Effects=[new(){InstanceId="effect1",Template="History109.ChoosePower",Target=EffectTarget.Self,Numbers=new(){["count"]=new(3),["upgradeMode"]=new(1)}}]};
}
public sealed class BetterCardsHistory_Abundance():FoolPrototypeCard(HistoricalExtras.Abundance)
{public override bool CanBeGeneratedInCombat=>false;}
public sealed class BetterCardsHistory_TheBall():FoolPrototypeCard(HistoricalExtras.TheBall)
{public override MegaCrit.Sts2.Core.Entities.Cards.CardMultiplayerConstraint MultiplayerConstraint=>MegaCrit.Sts2.Core.Entities.Cards.CardMultiplayerConstraint.MultiplayerOnly;}
public sealed class BetterCardsHistory_Wither():FoolPrototypeCard(HistoricalExtras.Wither);
