using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Players;

namespace BetterCards.Modular;

// Runtime-only identities: never part of the editable profile, reward pools or its fingerprint.
// Register the same finite set on every peer, including before deserializing acquired fillers.
internal static class PoolCompatibility
{
    internal const string Prefix=CustomCards.Prefix+"SYSTEM_FILLER_";
    internal static readonly string[] Pools=["Ironclad","Silent","Regent","Necrobinder","Defect","Fool","Colorless"];
    private static readonly Dictionary<string,string> PoolNames=new(){["Ironclad"]="铁甲战士",["Silent"]="猎人",["Regent"]="储君",["Necrobinder"]="亡灵契约师",["Defect"]="故障机器人",["Fool"]="愚者",["Colorless"]="无色"};
    internal static readonly CardRarity[] Rarities=[CardRarity.Common,CardRarity.Uncommon,CardRarity.Rare];
    private static readonly CardType[] Types=[CardType.Attack,CardType.Skill,CardType.Power];
    internal static bool IsFiller(CardModel card)=>card.Id.ToString().StartsWith(Prefix,StringComparison.Ordinal);
    internal static readonly ModularCardDefinition[] Definitions=Build().ToArray();
    private static IEnumerable<ModularCardDefinition> Build()
    {
        foreach(var pool in Pools)foreach(var rarity in Rarities)foreach(var type in Types)for(int i=0;i<10;i++)
            yield return new(){Id=$"{Prefix}{pool.ToUpperInvariant()}_{type.ToString().ToUpperInvariant()}_{rarity.ToString().ToUpperInvariant()}_{i}",
                Name="牌池不足占位·"+TypeName(type),CardType=type.ToString(),Rarity=rarity.ToString(),VisualPool=pool,RewardPool=pool,
                Cost=new(0),MaximumUpgradeLevel=0,RewardEligible=false,StartingCopies=0,Keywords=["Exhaust","Ethereal"],
                Effects=[new(){InstanceId="draw",Template="Draw",Target=EffectTarget.Self,Numbers=new(){["count"]=new(1)}}]};
    }
    private static string TypeName(CardType type)=>type switch{CardType.Attack=>"攻击",CardType.Skill=>"技能",_=>"能力"};
    internal static IEnumerable<CardModel> Fillers(string pool,IEnumerable<CardModel> blacklist,Func<CardModel,bool> matches)
    {
        var excluded=blacklist.Select(c=>c.Id).ToHashSet();
        return Definitions.Where(d=>d.RewardPool==pool).Select(d=>ModelDb.GetById<CardModel>(ModelId.Deserialize(d.Id)))
            .Where(c=>!excluded.Contains(c.Id)&&matches(c));
    }
    internal static string PoolName(CardPoolModel pool)=>pool.GetType().Name.Replace("CardPool","");
    internal static bool RewardRarity(CardModel card)=>Rarities.Contains(card.Rarity);

    // Advisory only: small/custom rosters remain legal. Actual entry points recheck after
    // multiplayer restrictions, relic hooks and already-selected cards have been applied.
    internal static string Report(CardConfiguration config)
    {
        var covered=ModularRuntime.CoveredOriginals(config);var mapped=config.Cards.Where(c=>c.Replaces!=null).Select(c=>c.Replaces!).ToHashSet();
        var missing=new List<string>();
        foreach(var pool in Pools){
            var native=((IEnumerable<CardModel>)AccessTools.Method(ModularRuntime.Pool(pool).GetType(),"GenerateAllCards").Invoke(ModularRuntime.Pool(pool),null)!)
                .Where(c=>!covered.Contains(c.Id.ToString())&&!mapped.Contains(c.Id.ToString()))
                .Select(c=>(c.Type,c.Rarity,c.MultiplayerConstraint));
            var modular=config.Cards.Where(c=>c.RewardPool==pool&&c.RewardEligible!=false).Select(c=>{
                var source=c.Replaces??c.SourceCard;
                var constraint=source==null?CardMultiplayerConstraint.None:ModelDb.GetByIdOrNull<CardModel>(ModelId.Deserialize(source))?.MultiplayerConstraint??CardMultiplayerConstraint.None;
                return (Enum.Parse<CardType>(c.CardType),Enum.Parse<CardRarity>(c.Rarity),constraint);
            });
            var cards=native.Concat(modular).Where(c=>Rarities.Contains(c.Item2)).ToArray();
            foreach(var multi in new[]{false,true}){
                var available=cards.Where(c=>c.Item3!=(multi?CardMultiplayerConstraint.SingleplayerOnly:CardMultiplayerConstraint.MultiplayerOnly)).ToArray();
                string label=PoolNames[pool]+"（"+(multi?"联机":"单人")+"）";
                if(pool=="Colorless"){
                    foreach(var rarity in new[]{CardRarity.Uncommon,CardRarity.Rare})if(!available.Any(c=>c.Item2==rarity))missing.Add(label+"商店缺少"+(rarity==CardRarity.Rare?"稀有":"罕见")+"牌");
                }else{
                    foreach(var type in Types){int need=type==CardType.Power?1:2;int count=available.Count(c=>c.Item1==type);if(count<need)missing.Add(label+"商店缺 "+(need-count)+" 张"+TypeName(type));}
                    if(available.Length<10)missing.Add(label+"极速开局缺 "+(10-available.Length)+" 张候选");
                }
            }
        }
        return missing.Count==0?"牌池检查通过：商店与极速开局候选充足。":"牌池兼容检查：\n"+string.Join("\n",missing)+"\n缺口会在普通商店／极速开局自动补占位，优先使用真实卡牌；占位不加入战斗奖励或随机生成池。其它卡牌奖励不足时减少候选数，完全无牌时不给卡牌奖励。";
    }
}
