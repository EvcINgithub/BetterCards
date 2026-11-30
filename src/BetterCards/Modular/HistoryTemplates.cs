using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

// IDs mark the first historical ruleset using a behavior, not the active profile.
internal static class HistoryTemplates
{
    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        void Add(string id,string text,EffectTarget target,params string[] numbers){
            registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{target},numbers.Select(n=>new NumberParameter(n,0,999999)).ToArray(),
                (e,l)=>numbers.Aggregate(text,(s,n)=>s.Replace("{"+n+"}",e.Numbers[n].At(l).ToString(System.Globalization.CultureInfo.InvariantCulture)))));
            executor.Register(id,(e,l,p,c)=>p is GameCombatPort game?game.HistoryAction(e,l,c):throw new InvalidOperationException("Game adapter required."));
        }
        Add("History100.NoEnergyGain","本回合无法再获得能量。",EffectTarget.Self);
        Add("History113.ScalingDagger","造成基础 {amount} 点伤害。每次升级增加 {perUpgrade} 点伤害，再额外增加升级次数 × {acceleration} 点伤害。",EffectTarget.SelectedEnemy,"amount","perUpgrade","acceleration");
        Add("History113.DiscountColorless","将 {count} 张随机无色牌加入手牌。本回合它们的能量费用降低 {discount}。",EffectTarget.Self,"count","discount");
        Add("History113.SootDiscard","在你的弃牌堆中加入 {count} 张煤灰。",EffectTarget.Self,"count");
        Add("History100.Discard","选择并丢弃 {count} 张手牌。",EffectTarget.Self,"count");
        Add("History100.RocketPunchCost","每当你生成状态牌，此牌的能量费用降至 0，持续至打出。",EffectTarget.Self);
        Add("History100.Spite","造成 {amount} 点伤害。如果你本回合失去过生命，改为造成 {hits} 次伤害。",EffectTarget.SelectedEnemy,"amount","hits");
        Add("History101.SwordSageHits","君王之剑的攻击次数增加 {amount}。",EffectTarget.Self,"amount");
        Add("History103.FollowThrough","造成 {amount} 点伤害。如果手牌中至少有 {count} 张其它牌，额外造成一次伤害。",EffectTarget.SelectedEnemy,"amount","count");
        Add("History105.Wither","回合结束时，若此牌仍在手中，受到 {amount} 点伤害。沙漏怪强化此牌时，伤害增加 {increase}。",EffectTarget.Self,"amount","increase");
        Add("History108.TheBall","造成 {amount} 点伤害，本场战斗此效果的伤害增加 {increase}。打出后将此牌传给随机队友，通常洗入其抽牌堆。",EffectTarget.SelectedEnemy,"amount","increase");
        Add("History108.Outbreak","每当你施加中毒，对所有敌人造成 {amount} 点伤害。",EffectTarget.Self,"amount");
        Add("History109.DrawRetain","抽 {count} 张牌。抽到的牌获得本回合保留。",EffectTarget.Self,"count");
        Add("History109.FirstCreationBlock","每回合首次生成卡牌时，获得 {amount} 点格挡。",EffectTarget.Self,"amount");
        Add("History109.ChoosePower","从 {count} 张随机能力牌中选择一张加入手牌，本回合免费。候选牌升级：{upgradeMode}。",EffectTarget.Self,"count","upgradeMode");
        Add("History111.BlockPerStrength","获得 {amount} 点格挡。每有 1 点力量，额外获得 {perStrength} 点格挡。",EffectTarget.Self,"amount","perStrength");
        Add("History100.RecipientSupermassive","造成 {amount} 点伤害。本场战斗中，每有一张由玩家为你生成的牌，伤害增加 {perCard}。",EffectTarget.SelectedEnemy,"amount","perCard");
        Add("History101.RecipientArsenal","每当任意玩家为你生成一张牌，获得 {amount} 点力量。",EffectTarget.Self,"amount");
        var science=registry.Get("Role.MadScience.1");
        registry.Register(science with{Id="History101.ScienceRider",Describe=(e,l)=>SpecialPresentation.Science(e,k=>e.Numbers[k].At(l).ToString())});
        executor.Register("History101.ScienceRider",(e,l,p,c)=>p is GameCombatPort game?game.HistoryAction(e,l,c):throw new InvalidOperationException("Game adapter required."));
        FoolPowerTemplates.PowerTypes["History100.NoEnergyGain"]=typeof(NoEnergyGainPower);
        FoolPowerTemplates.PowerTypes["History101.SwordSageHits"]=typeof(BetterCardsHistory_101_SwordSagePower);
        FoolPowerTemplates.PowerTypes["History101.RecipientArsenal"]=typeof(BetterCardsHistory_101_RecipientArsenalPower);
        FoolPowerTemplates.PowerTypes["History108.Outbreak"]=typeof(BetterCardsHistory_108_OutbreakPower);
        FoolPowerTemplates.PowerTypes["History109.FirstCreationBlock"]=typeof(BetterCardsHistory_109_FirstCreationPower);
    }
}

internal sealed partial class GameCombatPort
{
    internal async Task HistoryAction(EffectDefinition effect,int level,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();decimal N(string key)=>effect.Numbers[key].At(level);
        switch(effect.Template){
        case "History113.ScalingDagger":await Damage(effect.Target,Math.Min(int.MaxValue,N("amount")+N("perUpgrade")*level+N("acceleration")*level*(level+1m)/2),1,cancellation);break;
        case "History113.SootDiscard":await CardPileCmd.AddToCombatAndPreview<BetterCardsRole_114_Soot>(card.Owner.Creature,PileType.Discard,(int)N("count"),card.Owner);break;
        case "History113.DiscountColorless":
            var colorless=MegaCrit.Sts2.Core.Factories.CardFactory.GetDistinctForCombat(card.Owner,ModelDb.CardPool<MegaCrit.Sts2.Core.Models.CardPools.ColorlessCardPool>().GetUnlockedCards(card.Owner.UnlockState,card.Owner.RunState.CardMultiplayerConstraint),(int)N("count"),card.Owner.RunState.Rng.CombatCardGeneration).ToList();
            foreach(var created in colorless)created.EnergyCost.AddThisTurn(-(int)N("discount"));
            await CardPileCmd.AddGeneratedCardsToCombat(colorless,PileType.Hand,card.Owner);break;
        case "History100.Discard":await CardCmd.Discard(context,await CardSelectCmd.FromHandForDiscard(context,card.Owner,new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt,(int)N("count")),null,card));break;
        case "History100.NoEnergyGain":await ApplySelfPower<NoEnergyGainPower>(1,cancellation);break;
        case "History100.RocketPunchCost":break;
        case "History100.RecipientSupermassive":await Damage(effect.Target,N("amount")+N("perCard")*CombatManager.Instance.History.Entries.OfType<CardGeneratedEntry>().Count(e=>e.Creator!=null&&e.Actor==card.Owner.Creature),1,cancellation);break;
        case "History100.Spite":
            var hurt=CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>().Any(e=>e.HappenedThisTurn(card.CombatState)&&e.Receiver==card.Owner.Creature&&e.Result.UnblockedDamage>0);
            await Damage(effect.Target,N("amount"),hurt?(int)N("hits"):1,cancellation);break;
        case "History101.SwordSageHits":await ApplySelfPower<BetterCardsHistory_101_SwordSagePower>(N("amount"),cancellation);break;
        case "History101.RecipientArsenal":await ApplySelfPower<BetterCardsHistory_101_RecipientArsenalPower>(N("amount"),cancellation);break;
        case "History101.ScienceRider":
            switch((MegaCrit.Sts2.Core.Models.Events.TinkerTime.RiderEffect)((FoolPrototypeCard)card).SpecialScienceRiderChoice){
            case MegaCrit.Sts2.Core.Models.Events.TinkerTime.RiderEffect.Sapping:
                await PowerCmd.Apply<WeakPower>(context,play.Target!,N("SappingWeak"),card.Owner.Creature,card);await PowerCmd.Apply<VulnerablePower>(context,play.Target!,N("SappingVulnerable"),card.Owner.Creature,card);break;
            case MegaCrit.Sts2.Core.Models.Events.TinkerTime.RiderEffect.Choking:await PowerCmd.Apply<BetterCardsRoles_099_TeamStranglePower>(context,play.Target!,N("ChokingDamage"),card.Owner.Creature,card);break;
            case MegaCrit.Sts2.Core.Models.Events.TinkerTime.RiderEffect.Energized:await PlayerCmd.GainEnergy(N("EnergizedEnergy"),card.Owner);break;
            case MegaCrit.Sts2.Core.Models.Events.TinkerTime.RiderEffect.Wisdom:await CardPileCmd.Draw(context,N("WisdomCards"),card.Owner);break;
            case MegaCrit.Sts2.Core.Models.Events.TinkerTime.RiderEffect.Chaos:
                var random=MegaCrit.Sts2.Core.Factories.CardFactory.GetDistinctForCombat(card.Owner,card.Owner.Character.CardPool.GetUnlockedCards(card.Owner.UnlockState,card.Owner.RunState.CardMultiplayerConstraint),1,card.Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault();
                if(random!=null){random.SetToFreeThisTurn();await CardPileCmd.AddGeneratedCardToCombat(random,PileType.Hand,card.Owner);}break;
            }break;
        case "History103.FollowThrough":await Damage(effect.Target,N("amount"),PileType.Hand.GetPile(card.Owner).Cards.Count(c=>c!=card)>=N("count")?2:1,cancellation);break;
        case "History105.Wither":break;
        case "History108.TheBall":await Damage(effect.Target,N("amount"),1,cancellation);((FoolPrototypeCard)card).AddHistoryAdjustment(effect,"amount",N("increase"));break;
        case "History108.Outbreak":await ApplySelfPower<BetterCardsHistory_108_OutbreakPower>(N("amount"),cancellation);break;
        case "History109.DrawRetain":foreach(var drawn in await CardPileCmd.Draw(context,N("count"),card.Owner))CardCmd.ApplySingleTurnRetain(drawn);break;
        case "History109.FirstCreationBlock":await ApplySelfPower<BetterCardsHistory_109_FirstCreationPower>(N("amount"),cancellation);break;
        case "History109.ChoosePower":
            var pool=card.Owner.Character.CardPool.GetUnlockedCards(card.Owner.UnlockState,card.Owner.RunState.CardMultiplayerConstraint).Where(c=>c.Type==CardType.Power);
            var choices=MegaCrit.Sts2.Core.Factories.CardFactory.GetDistinctForCombat(card.Owner,pool,(int)N("count"),card.Owner.RunState.Rng.CombatCardGeneration).ToList();
            if(N("upgradeMode")>0)foreach(var choice in choices)CardCmd.Upgrade(choice);
            var chosen=await CardSelectCmd.FromChooseACardScreen(context,choices,card.Owner);
            if(chosen!=null){chosen.SetToFreeThisTurn();await CardPileCmd.AddGeneratedCardToCombat(chosen,PileType.Hand,card.Owner);}break;
        case "History111.BlockPerStrength":await CreatureCmd.GainBlock(card.Owner.Creature,Math.Max(0,N("amount")+N("perStrength")*card.Owner.Creature.GetPowerAmount<StrengthPower>()),ValueProp.Move,play);break;
        default:throw new InvalidDataException("Unknown historical module: "+effect.Template);
        }
    }
}
