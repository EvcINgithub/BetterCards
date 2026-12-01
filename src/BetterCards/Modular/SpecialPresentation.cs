using BetterCards.Core;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Events;
namespace BetterCards.Modular;
internal static class SpecialPresentation
{
    internal static string Science(EffectDefinition effect,Func<string,string> value,CardType? type=null,TinkerTime.RiderEffect? rider=null)
    {
        bool basic=effect.Template.EndsWith(".0",StringComparison.Ordinal);
        string Attack()=>"造成"+value("Damage")+"点伤害"+(rider==TinkerTime.RiderEffect.Violence?value("ViolenceHits")+"次":"")+"。";
        string Power(TinkerTime.RiderEffect r)=>r switch {
            TinkerTime.RiderEffect.Expertise=>$"获得{value("ExpertiseStrength")}点力量和{value("ExpertiseDexterity")}点敏捷。",
            TinkerTime.RiderEffect.Curious=>$"你的能力牌耗能降低{value("CuriousReduction")}。",
            TinkerTime.RiderEffect.Improvement=>"战斗结束时，升级牌组中的一张随机牌。",_=>""};
        string Rider(TinkerTime.RiderEffect r)=>r switch {
            TinkerTime.RiderEffect.Sapping=>$"给予{value("SappingWeak")}层虚弱和{value("SappingVulnerable")}层易伤。",
            TinkerTime.RiderEffect.Choking=>$"本回合每当{(effect.Numbers["legacy099"].Base>0?"任意玩家":"你")}打出一张牌，该敌人失去{value("ChokingDamage")}点生命。",
            TinkerTime.RiderEffect.Energized=>$"获得{value("EnergizedEnergy")}点能量。",
            TinkerTime.RiderEffect.Wisdom=>$"抽{value("WisdomCards")}张牌。",
            TinkerTime.RiderEffect.Chaos=>effect.Numbers["legacy099"].Base>0&&effect.Template!="History101.ScienceRider"?"将一张随机角色牌加入手牌，能量耗费降至0，持续至打出或回合结束（不免除星能）。":"将一张随机角色牌加入手牌，本回合可以免费打出。",
            _=>""};
        if(type==null)return basic?$"事件基础：攻击造成{value("Damage")}点伤害（暴力：{value("ViolenceHits")}次）；技能获得{value("Block")}点格挡；能力根据事件选择获得增益。":"事件附加：根据选择施加虚弱／易伤、紧勒，或获得能量、抽牌、生成牌。";
        if(basic)return type switch{CardType.Attack=>Attack(),CardType.Skill=>$"获得{value("Block")}点格挡。",CardType.Power=>Power(rider??TinkerTime.RiderEffect.None),_=>""};
        return rider is null or TinkerTime.RiderEffect.None?"？？？":Rider(rider.Value);
    }
}
