using BetterCards.Core;
using BetterCards.Extensions;
using MegaCrit.Sts2.Core.Modding;

namespace BetterCardsExampleActions;

[ModInitializer(nameof(Initialize))]
public static class Entry
{
    public static void Initialize()
    {
        ActionExtensions.Register(new("BetterCardsExampleActions","示例动作包","1.0.0"),
            new ActionModule("HandStrike","余牌打击",new HashSet<EffectTarget>{EffectTarget.SelectedEnemy},
                [new("amount",0,10000),new("perCard",0,10000),new("count",0,10)],
                [new("damage",ActionValueKind.Damage,v=>v.Number("amount")+v.HandCount*v.Number("perCard"))],
                value=>$"造成{value("damage")}点伤害（基础{value("amount")}，每张其它手牌增加{value("perCard")}）。抽{value("count")}张牌。",
                async (context,cancellation)=>{
                    // Calculate returns raw damage. Damage applies native strength/weak/vulnerable once.
                    await context.Damage(context.Calculate("damage"),cancellation:cancellation);
                    if(context.CanContinue)await context.Draw((int)context.Number("count"),cancellation);
                }),
            new ActionModule("DiscardGuard","弃牌护盾",new HashSet<EffectTarget>{EffectTarget.Self},
                [new("amount",0,10000),new("perCard",0,10000)],
                [new("block",ActionValueKind.Block,v=>v.Number("amount")+v.DiscardPileCount*v.Number("perCard"))],
                value=>$"获得{value("block")}点格挡（基础{value("amount")}，弃牌堆每张牌增加{value("perCard")}）。",
                (context,cancellation)=>context.GainBlock(context.Calculate("block"),cancellation)));
    }
}
