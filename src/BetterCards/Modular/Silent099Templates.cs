using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BetterCards.Modular;

// Versioned finite actions. These do not change the native 0.114 cards or powers.
internal static class Silent099Templates
{
    internal const string Prefix="Legacy099.";
    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        void Add(string name,string text,EffectTarget target,params NumberParameter[] parameters)
        {
            var id=Prefix+name;
            registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{target},parameters,
                (e,l)=>parameters.Aggregate("[0.99] "+text,(s,p)=>s.Replace("{"+p.Name+"}",e.Numbers[p.Name].At(l).ToString(System.Globalization.CultureInfo.InvariantCulture)))));
            executor.Register(id,(e,l,p,c)=>p is GameCombatPort game?game.Silent099(e,l,c):throw new InvalidOperationException("Game adapter required."));
        }
        Add("BladeOfInk","墨之刃：本回合每打出一张攻击牌，获得 {amount} 点本回合的力量。",EffectTarget.Self,new NumberParameter("amount",0,999999));
        Add("Expertise","独门技术：抽牌，直到手牌达到 {count} 张。",EffectTarget.Self,new NumberParameter("count",0,999));
        Add("MementoMori","铭记死亡：造成 {amount} 点伤害，本回合每弃一张牌额外造成 {perCard} 点伤害。",EffectTarget.SelectedEnemy,new NumberParameter("amount",0,999999),new NumberParameter("perCard",0,999999));
        Add("Outbreak","毒性爆发：每施加 3 次中毒，对所有敌人造成 {amount} 点伤害。",EffectTarget.Self,new NumberParameter("amount",0,999999));
        Add("WellLaidPlans","计划妥当：每回合结束时，选择至多 {count} 张手牌保留。",EffectTarget.Self,new NumberParameter("count",0,999));
        Add("FollowThrough","跟进：对所有敌人造成 {amount} 点伤害；若你本回合上一张打出的牌是技能，对所有敌人施加 {power} 层虚弱。",EffectTarget.AllEnemies,new NumberParameter("amount",0,999999),new NumberParameter("power",0,999999));
        FoolPowerTemplates.PowerTypes[Prefix+"BladeOfInk"]=typeof(BetterCardsSilent_099_BladeOfInkPower);
        FoolPowerTemplates.PowerTypes[Prefix+"Outbreak"]=typeof(BetterCardsSilent_099_OutbreakPower);
        FoolPowerTemplates.PowerTypes[Prefix+"WellLaidPlans"]=typeof(BetterCardsSilent_099_WellLaidPlansPower);
    }
    internal static int Discards(CardModel card)=>card.IsMutable && card.Owner?.PlayerCombatState!=null && card.CombatState!=null
        ? CombatManager.Instance.History.Entries.OfType<CardDiscardedEntry>().Count(e=>e.Card.Owner==card.Owner && e.HappenedThisTurn(card.CombatState)):0;
    internal static bool PreviousWasSkill(CardModel card)=>CombatManager.Instance.History.CardPlaysFinished
        .LastOrDefault(e=>e.CardPlay.Player==card.Owner && e.HappenedThisTurn(card.CombatState))?.CardPlay.Card.Type==CardType.Skill;
}

internal sealed partial class GameCombatPort
{
    internal async Task Silent099(EffectDefinition effect,int level,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        decimal N(string key)=>effect.Numbers[key].At(level);
        switch(effect.Template){
            case "Legacy099.BladeOfInk":
                await ApplySelfPower<BetterCardsSilent_099_BladeOfInkPower>(N("amount"),cancellation);break;
            case "Legacy099.Expertise":
                // Native drawing handles No Draw, empty decks, reshuffles and the hand cap.
                var missing=Math.Max(0,(int)N("count")-PileType.Hand.GetPile(card.Owner).Cards.Count);
                if(missing>0)await CardPileCmd.Draw(context,missing,card.Owner);
                break;
            case "Legacy099.MementoMori":
                await Damage(effect.Target,N("amount")+N("perCard")*Silent099Templates.Discards(card),1,cancellation);break;
            case "Legacy099.Outbreak":
                await ApplySelfPower<BetterCardsSilent_099_OutbreakPower>(N("amount"),cancellation);break;
            case "Legacy099.WellLaidPlans":
                await ApplySelfPower<BetterCardsSilent_099_WellLaidPlansPower>(N("count"),cancellation);break;
            case "Legacy099.FollowThrough":
                // Snapshot before damage: reactive plays during damage must not change the condition.
                var afterSkill=Silent099Templates.PreviousWasSkill(card);
                await Damage(EffectTarget.AllEnemies,N("amount"),1,cancellation);
                if(afterSkill && CanContinue)await ApplyPower<WeakPower>(EffectTarget.AllEnemies,N("power"),cancellation);
                break;
            default:throw new InvalidDataException("Unknown 0.99 action: "+effect.Template);
        }
    }
}

