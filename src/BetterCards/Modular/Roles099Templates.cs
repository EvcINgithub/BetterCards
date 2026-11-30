using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

internal static class Roles099Templates
{
    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        void Add(string name,string text,EffectTarget target,params string[] numbers)
        {
            var id="Legacy099."+name;
            registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{target},numbers.Select(n=>new NumberParameter(n,0,n=="upgradeMode"?1:999999)).ToArray(),
                (e,l)=>numbers.Aggregate(text,(s,n)=>s.Replace("{"+n+"}",e.Numbers[n].At(l).ToString(System.Globalization.CultureInfo.InvariantCulture)))));
            executor.Register(id,(e,l,p,c)=>p is GameCombatPort game?game.Roles099(e,l,c):throw new InvalidOperationException("Game adapter required."));
        }
        Add("NeowsFury","随机将弃牌堆中的 {count} 张牌放入手牌（0.99）。",EffectTarget.Self,"count");
        Add("ExhaustDrawTop","消耗抽牌堆顶的 {count} 张牌。",EffectTarget.Self,"count");
        Add("Conflagration","对所有敌人造成 {amount} 点伤害。本回合你每打出过一张其它攻击牌，伤害增加 {perCard}。",EffectTarget.AllEnemies,"amount","perCard");
        Add("DrumOfBattle","在你的回合开始时，消耗抽牌堆顶的 {count} 张牌。",EffectTarget.Self,"count");
        Add("ExpectAFight","手牌中每有一张攻击牌，获得 {amount} 点能量。",EffectTarget.Self,"amount");
        Add("DrawAfterHpLoss","如果你本回合失去过生命，抽 {count} 张牌。",EffectTarget.Self,"count");
        Add("Stoke","消耗你的手牌。每消耗一张，抽 {count} 张牌。",EffectTarget.Self,"count");
        Add("ExhaustPlayAtTurnStart","在你的回合开始时，若此牌在消耗堆中，打出它。",EffectTarget.Self);
        Add("PactsEnd","仅当消耗堆中至少有 {count} 张牌时才能打出。对所有敌人造成 {amount} 点伤害。",EffectTarget.AllEnemies,"amount","count");
        Add("Grapple","本回合每当你获得格挡，对该敌人造成 {amount} 点伤害。",EffectTarget.SelectedEnemy,"amount");
        Add("Tank","受到攻击的伤害变为 {multiplier} 倍，队友受到的攻击伤害减半。",EffectTarget.Self,"multiplier");
        Add("Arsenal","每当你打出一张无色牌，获得 {amount} 点力量。",EffectTarget.Self,"amount");
        Add("Parry","每当你打出君王之剑，获得 {amount} 点格挡。",EffectTarget.Self,"amount");
        Add("SwordSage","君王之剑的费用增加 {amount}，攻击次数增加 {amount}。",EffectTarget.Self,"amount");
        Add("Begone","将手牌中的 {count} 张牌变化为仆从俯冲轰炸（升级：{upgradeMode}）。",EffectTarget.Self,"count","upgradeMode");
        Add("Charge","将抽牌堆中的 {count} 张牌变化为仆从打击（升级：{upgradeMode}）。",EffectTarget.Self,"count","upgradeMode");
        Add("SoulToDraw","将 {count} 张灵魂加入抽牌堆（升级：{upgradeMode}）。",EffectTarget.Self,"count","upgradeMode");
        Add("Seance","将抽牌堆中的 {count} 张牌变化为灵魂（升级：{upgradeMode}）。",EffectTarget.Self,"count","upgradeMode");
        Add("Eidolon","消耗你的手牌。若消耗了至少 {count} 张牌，获得 {amount} 层无实体。",EffectTarget.Self,"count","amount");
        Add("Sacrifice","若奥斯提存活，杀死它，并获得其最大生命值 {multiplier} 倍的格挡。",EffectTarget.Self,"multiplier");
        Add("LoseFocus","失去 {amount} 点集中。",EffectTarget.Self,"amount");
        Add("EvokeAll","激发所有充能球 {count} 次。",EffectTarget.Self,"count");
        Add("RocketPunchCost","每当一张状态牌被创建，此牌的费用降至 0，持续至本回合结束或打出。",EffectTarget.Self);
        Add("HiddenGem","抽牌堆中的一张随机可打出牌获得重放 {amount}，可继续增加已有的重放。",EffectTarget.Self,"amount");
        Add("Discovery","从 {count} 张随机角色牌中选择一张加入手牌，本回合能量费用变为 0。",EffectTarget.Self,"count");
        Add("DiscoveryOnce","从 {count} 张随机角色牌中选择一张加入手牌，能量费用变为 0，持续至本回合结束或首次打出；保留星能费用。",EffectTarget.Self,"count");
        Add("BeaconOfHope","你在己方回合每获得格挡，其他玩家获得其一半的格挡；叠加 {amount} 层。",EffectTarget.Self,"amount");
        FoolPowerTemplates.PowerTypes["Legacy099.BeaconOfHope"]=typeof(BetterCardsRoles_099_BeaconOfHopePower);
        Roles099Gameplay.Register(registry,executor);
        foreach(var (name,type) in new (string,Type)[]{("DrumOfBattle",typeof(BetterCardsRoles_099_DrumOfBattlePower)),("Grapple",typeof(BetterCardsRoles_099_GrapplePower)),("Arsenal",typeof(BetterCardsRoles_099_ArsenalPower)),("Parry",typeof(BetterCardsRoles_099_ParryPower)),("SwordSage",typeof(BetterCardsRoles_099_SwordSagePower)),("Tank",typeof(BetterCardsRoles_099_TankPower))})
            FoolPowerTemplates.PowerTypes["Legacy099."+name]=type;
    }
    internal static int Attacks(CardModel card)=>card.IsMutable && card.Owner?.PlayerCombatState!=null
        ?CombatManager.Instance.History.CardPlaysFinished.Count(e=>e.CardPlay.Player==card.Owner&&e.HappenedThisTurn(card.CombatState)&&e.CardPlay.Card.Type==CardType.Attack):0;
    internal static async Task<int> ExhaustHand(PlayerChoiceContext ctx,CardModel source)
    {
        var cards=PileType.Hand.GetPile(source.Owner).Cards.ToArray();
        foreach(var c in cards)await CardCmd.Exhaust(ctx,c);
        return cards.Length;
    }
}

internal sealed partial class GameCombatPort
{
    internal async Task Roles099(EffectDefinition effect,int level,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        decimal N(string name)=>effect.Numbers[name].At(level);
        switch(effect.Template){
        case "Legacy099.NeowsFury":
            foreach(var retrieved in MegaCrit.Sts2.Core.Extensions.IEnumerableExtensions.TakeRandom(PileType.Discard.GetPile(card.Owner).Cards,(int)N("count"),card.Owner.RunState.Rng.CombatCardSelection).ToArray())await CardPileCmd.Add(retrieved,PileType.Hand);break;
        case "Legacy099.HiddenGem":
            var eligible=PileType.Draw.GetPile(card.Owner).Cards.Where(c=>!c.Keywords.Contains(CardKeyword.Unplayable)&&(uint)(c.Type-5)>1u).ToList();
            var preferred=eligible.Where(c=>(uint)(c.Type-1)<=2u).ToList();
            var gem=card.Owner.RunState.Rng.CombatCardSelection.NextItem(preferred.Count>0?preferred:eligible);
            if(gem!=null){gem.BaseReplayCount+=(int)N("amount");CardCmd.Preview(gem);}break;
        case "Legacy099.Discovery":case "Legacy099.DiscoveryOnce":
            var choices=MegaCrit.Sts2.Core.Factories.CardFactory.GetDistinctForCombat(card.Owner,card.Owner.Character.CardPool.GetUnlockedCards(card.Owner.UnlockState,card.Owner.RunState.CardMultiplayerConstraint),(int)N("count"),card.Owner.RunState.Rng.CombatCardGeneration).ToList();
            var discovery=await CardSelectCmd.FromChooseACardScreen(context,choices,card.Owner,canSkip:true);
            if(discovery!=null){if(effect.Template=="Legacy099.DiscoveryOnce")discovery.EnergyCost.SetThisTurnOrUntilPlayed(0);else discovery.EnergyCost.SetThisTurn(0);await CardPileCmd.AddGeneratedCardToCombat(discovery,PileType.Hand,card.Owner);}break;
        case "Legacy099.BeaconOfHope":await ApplySelfPower<BetterCardsRoles_099_BeaconOfHopePower>(N("amount"),cancellation);break;
        case "Legacy099.ExhaustDrawTop":
            for(var i=0;i<N("count");i++){await CardPileCmd.ShuffleIfNecessary(context,card.Owner);if(PileType.Draw.GetPile(card.Owner).Cards.FirstOrDefault() is {} top)await CardCmd.Exhaust(context,top);}break;
        case "Legacy099.Conflagration":await Damage(effect.Target,N("amount")+N("perCard")*Roles099Templates.Attacks(card),1,cancellation);break;
        case "Legacy099.DrumOfBattle":await ApplySelfPower<BetterCardsRoles_099_DrumOfBattlePower>(N("count"),cancellation);break;
        case "Legacy099.ExpectAFight":await PlayerCmd.GainEnergy(N("amount")*PileType.Hand.GetPile(card.Owner).Cards.Count(c=>c.Type==CardType.Attack),card.Owner);break;
        case "Legacy099.DrawAfterHpLoss":
            if(CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>().Any(e=>e.HappenedThisTurn(card.CombatState)&&e.Receiver==card.Owner.Creature&&e.Result.UnblockedDamage>0))await CardPileCmd.Draw(context,N("count"),card.Owner);break;
        case "Legacy099.Stoke":var exhausted=await Roles099Templates.ExhaustHand(context,card);await CardPileCmd.Draw(context,exhausted*N("count"),card.Owner);break;
        case "Legacy099.PactsEnd":if(PileType.Exhaust.GetPile(card.Owner).Cards.Count>=N("count"))await Damage(effect.Target,N("amount"),1,cancellation);break;
        case "Legacy099.Grapple":await ApplyPower<BetterCardsRoles_099_GrapplePower>(effect.Target,N("amount"),cancellation);break;
        case "Legacy099.Tank":
            await ApplySelfPower<BetterCardsRoles_099_TankPower>(1,cancellation);
            card.Owner.Creature.GetPower<BetterCardsRoles_099_TankPower>()!.DynamicVars["Multiplier"].BaseValue=N("multiplier");break;
        case "Legacy099.Arsenal":await ApplySelfPower<BetterCardsRoles_099_ArsenalPower>(N("amount"),cancellation);break;
        case "Legacy099.Parry":await ApplySelfPower<BetterCardsRoles_099_ParryPower>(N("amount"),cancellation);break;
        case "Legacy099.SwordSage":await ApplySelfPower<BetterCardsRoles_099_SwordSagePower>(N("amount"),cancellation);break;
        case "Legacy099.Begone":case "Legacy099.Charge":case "Legacy099.Seance":
            var prefs=new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt,(int)N("count"));
            var chosen=effect.Template=="Legacy099.Begone"?await CardSelectCmd.FromHand(context,card.Owner,prefs,filter:null,source:card):await CardSelectCmd.FromCombatPile(context,PileType.Draw.GetPile(card.Owner),card.Owner,prefs);
            foreach(var c in chosen.ToArray()){
                var name=effect.Template switch{"Legacy099.Begone"=>"MinionDiveBomb","Legacy099.Charge"=>"MinionStrike",_=>"Soul"};
                var generated=card.CombatState!.CreateCard(ModularRuntime.Replace(RoleCatalog.Native(name)),card.Owner);
                if(N("upgradeMode")>0)CardCmd.Upgrade(generated);
                await CardCmd.Transform(c,generated);
            }break;
        case "Legacy099.SoulToDraw":
            for(var i=0;i<N("count");i++){
                var soul=card.CombatState!.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("Soul")),card.Owner);
                if(N("upgradeMode")>0)CardCmd.Upgrade(soul);
                await CardPileCmd.AddGeneratedCardToCombat(soul,PileType.Draw,card.Owner);
            }break;
        case "Legacy099.Eidolon":if(await Roles099Templates.ExhaustHand(context,card)>=N("count"))await ApplySelfPower<IntangiblePower>(N("amount"),cancellation);break;
        case "Legacy099.Sacrifice":
            if(card.Owner.IsOstyAlive){var block=card.Owner.Osty!.MaxHp*N("multiplier");await CreatureCmd.Kill(card.Owner.Osty,card);await CreatureCmd.GainBlock(card.Owner.Creature,block,ValueProp.Move,play);}break;
        case "Legacy099.LoseFocus":await ApplySelfPower<FocusPower>(-N("amount"),cancellation);break;
        case "Legacy099.EvokeAll":
            var orbs=card.Owner.PlayerCombatState!.OrbQueue.Orbs.Count;
            for(var i=0;i<orbs;i++)for(var j=0;j<N("count");j++)await OrbCmd.EvokeNext(context,card.Owner,dequeue:j+1>=N("count"));break;
        case "Legacy099.ExhaustPlayAtTurnStart":case "Legacy099.RocketPunchCost":break; // Passive card callbacks below.
        default:throw new InvalidDataException("Unknown historical action: "+effect.Template);
        }
    }
}
