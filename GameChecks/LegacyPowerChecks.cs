using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using BetterCards.Modular;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

static class LegacyPowerChecks
{
    static bool PlayedKi;
    static int Decrements;
    static decimal Granted;
    static Creature? Recipient;
    static int Count;
    static void Check(bool value,string name){if(!value)throw new Exception(name);Count++;}
    internal static void Set(object obj,string name,object? value)
    {
        for(var t=obj.GetType();t!=null;t=t.BaseType)
            if(t.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public) is {} f){f.SetValue(obj,value);return;}
        throw new Exception("Missing field "+name);
    }
    internal static Player Player()
    {
        var p=(Player)RuntimeHelpers.GetUninitializedObject(typeof(Player));
        var c=(Creature)RuntimeHelpers.GetUninitializedObject(typeof(Creature));
        var state=(PlayerCombatState)RuntimeHelpers.GetUninitializedObject(typeof(PlayerCombatState));
        Set(p,"<Creature>k__BackingField",c);Set(c,"<Player>k__BackingField",p);
        Set(p,"<PlayerCombatState>k__BackingField",state);Set(p,"_runPiles",Array.Empty<CardPile>());
        foreach(var (name,type) in new[]{("Hand",PileType.Hand),("DrawPile",PileType.Draw),("DiscardPile",PileType.Discard),("ExhaustPile",PileType.Exhaust),("PlayPile",PileType.Play)})
            Set(state,$"<{name}>k__BackingField",new CardPile(type));
        return p;
    }
    internal static T Power<T>(Player p) where T:PowerModel
    {
        ModelDb.Inject(typeof(T));
        var power=(T)ModelDb.GetById<PowerModel>(ModelDb.GetId(typeof(T))).ToMutable();
        Set(power,"_owner",p.Creature);Set(power,"_amount",2);return power;
    }
    static CardModel Card(Player p,PileType pile)
    {
        var card=ModelDb.GetById<CardModel>(ModelDb.GetId(typeof(BetterCardsFool_113_StrikeFool))).ToMutable();
        Set(card,"_owner",p);pile.GetPile(p).AddInternal(card,silent:true);return card;
    }
    internal static CardPlay Play(CardModel card,int index=0,int total=1)=>new(){Card=card,Player=card.Owner,Target=null,ResultPile=PileType.Discard,
        Resources=new ResourceInfo{EnergySpent=0,EnergyValue=0,StarsSpent=0,StarValue=0},IsAutoPlay=false,PlayIndex=index,PlayCount=total};
    static bool Melody(ref bool __result){__result=PlayedKi;return false;}
    static bool Decrement(ref Task __result){Decrements++;__result=Task.CompletedTask;return false;}
    static bool Grant(Creature target,decimal amount,ref Task<BetterCardsFool_113_FreeCardPower?> __result)
    {Granted+=amount;Recipient=target;__result=Task.FromResult<BetterCardsFool_113_FreeCardPower?>(null);return false;}
    public static async Task Run()
    {
        var h=new Harmony("BetterCards.LegacyPowerChecks");
        try
        {
            h.Patch(AccessTools.Method(typeof(MelodyCmd),nameof(MelodyCmd.PlayedKiThisTurn)),prefix:new HarmonyMethod(typeof(LegacyPowerChecks),nameof(Melody)));
            h.Patch(AccessTools.Method(typeof(PowerCmd),nameof(PowerCmd.Decrement)),prefix:new HarmonyMethod(typeof(LegacyPowerChecks),nameof(Decrement)));
            var apply=typeof(PowerCmd).GetMethods().Single(m=>m.Name=="Apply" && m.IsGenericMethodDefinition && m.GetParameters()[1].ParameterType==typeof(Creature));
            h.Patch(AccessTools.Method(typeof(BetterCardsFool_113_TunePower).Assembly.GetType("BetterCards.Modular.LegacyFoolCommands"),"GrantFreeCards"),prefix:new HarmonyMethod(typeof(LegacyPowerChecks),nameof(Grant)));
            var owner=Player();var ally=Player();
            var ownHand=Card(owner,PileType.Hand);var ownDraw=Card(owner,PileType.Draw);var allyHand=Card(ally,PileType.Hand);var allyDiscard=Card(ally,PileType.Discard);
            var free=Power<BetterCardsFool_113_FreeCardPower>(owner);
            Check(free.TryModifyEnergyCostInCombatLate(ownHand,3,out var cost)&&cost==0,"Free card must zero own hand cost");
            Check(!free.TryModifyEnergyCostInCombatLate(allyHand,3,out cost)&&cost==3,"Free card must not discount ally");
            Check(!free.TryModifyEnergyCostInCombatLate(ownDraw,3,out cost)&&cost==3,"Free card must not discount draw pile");
            await free.BeforeCardPlayed(Play(allyHand));Check(Decrements==0,"Ally spent own free-card stack");
            await free.BeforeCardPlayed(Play(ownHand));Check(Decrements==1,"Own play did not spend free-card stack");
            var tune=Power<BetterCardsFool_113_TunePower>(owner);
            PlayedKi=false;await tune.AfterSideTurnEnd(new ThrowingPlayerChoiceContext(),CombatSide.Player,[owner.Creature]);Check(Granted==0,"Tune triggered without Ki");
            PlayedKi=true;await tune.AfterSideTurnEnd(new ThrowingPlayerChoiceContext(),CombatSide.Enemy,[ally.Creature]);Check(Granted==0,"Tune triggered on enemy turn");
            await tune.AfterSideTurnEnd(new ThrowingPlayerChoiceContext(),CombatSide.Player,[owner.Creature]);Check(Granted==2&&Recipient==owner.Creature,$"Tune grant mismatch: granted={Granted}, amount={tune.Amount}, recipient={ReferenceEquals(Recipient,owner.Creature)}, ki={MelodyCmd.PlayedKiThisTurn(owner)}");
            var ensemble=Power<BetterCardsFool_113_EnsemblePower>(owner);
            Check(!ensemble.TryModifyEnergyCostInCombatLate(ownHand,2,out cost)&&cost==2,"Ensemble discounted its owner");
            Check(ensemble.TryModifyEnergyCostInCombatLate(allyHand,2,out cost)&&cost==0,"Ensemble failed to discount teammate");
            Check(!ensemble.TryModifyEnergyCostInCombatLate(allyDiscard,2,out cost)&&cost==2,"Ensemble discounted discard pile");
            var before=Decrements;
            await ensemble.AfterCardPlayed(new ThrowingPlayerChoiceContext(),Play(ownHand));Check(Decrements==before,"Ensemble consumed on owner play");
            await ensemble.AfterCardPlayed(new ThrowingPlayerChoiceContext(),Play(allyHand,0,2));Check(Decrements==before+1,"Legacy Ensemble skipped intermediate repeat");
            await ensemble.AfterCardPlayed(new ThrowingPlayerChoiceContext(),Play(allyHand,1,2));Check(Decrements==before+2,"Legacy Ensemble skipped final repeat");
            Check(tune.Id!=ModelDb.GetId(typeof(MegaCrit.Sts2.Core.Models.Powers.TunePower)),"Legacy Tune collides with vanilla");
            Console.WriteLine($"PASS: {Count} legacy power callback checks against 0.114 models; command effects intercepted, no in-game visual claim.");
        }
        finally {h.UnpatchAll(h.Id);}
    }
}


