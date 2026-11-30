using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard
{
    internal EffectDefinition? ExecutingEffect {get;set;}
    internal MegaCrit.Sts2.Core.Localization.LocString SelectionPrompt=>SelectionScreenPrompt;
    internal int EnergyX=>ResolveEnergyXValue();
    internal void SetTransformation(CardModel value)=>TransformIntoAfterPlay=value;
    internal IEnumerable<EffectDefinition> ActiveEffects=>_definition.Effects.Where(e=>e.ActiveAt(CurrentUpgradeLevel));
    internal decimal Value(EffectDefinition e,string parameter)=>DynamicVars[e.InstanceId+"_"+parameter].BaseValue;
    [SavedProperty] public int FlorescenceCount {get;set;}
    // Serialized text is copied by value, so combat clones never share a mutable growth dictionary.
    [SavedProperty] public string PermanentModuleGrowth {get;set;}="{}";
    internal decimal GetPermanentGrowth(string id)=>ConfigurationJson.Read<Dictionary<string,decimal>>(PermanentModuleGrowth).GetValueOrDefault(id);
    internal void IncreasePermanentGrowth(string id,decimal amount)
    {
        AssertMutable();
        var values=ConfigurationJson.Read<Dictionary<string,decimal>>(PermanentModuleGrowth);
        values[id]=values.GetValueOrDefault(id)+amount;
        PermanentModuleGrowth=ConfigurationJson.Write(values);
        if(DeckVersion is FoolPrototypeCard deck && !ReferenceEquals(deck,this))deck.IncreasePermanentGrowth(id,amount);
    }
    protected override bool ShouldGlowRedInternal=>Owner!=null && ActiveEffects.Any(e=>e.Timing==EffectTiming.OnPlay && e.Template.StartsWith("Shoot",StringComparison.Ordinal)) && !ArrowCmd.PlayerHasAnyArrows(Owner);
    protected override bool HasEnergyCostX=>_definition.XCost;
    public override bool TryModifyEnergyCostInCombat(CardModel card,decimal originalCost,out decimal modifiedCost)
    {
        modifiedCost=originalCost;if(card!=this || Owner==null || originalCost<=0)return false;
        foreach(var e in ActiveEffects){
            if(e.Template=="ReduceCostPerMelody")modifiedCost-=Value(e,"amount")*MelodyCmd.MelodiesThisTurn(Owner);
            if(e.Template=="ReduceCostAfterWahOrKi" && (MelodyCmd.PlayedWahThisTurn(Owner)||MelodyCmd.PlayedKiThisTurn(Owner)))modifiedCost-=Value(e,"amount");
        }
        modifiedCost=Math.Max(0,modifiedCost);return modifiedCost!=originalCost;
    }
    protected override CardLocation GetResultLocationForCardPlay()
    {
        // Native powers disappear before the Exhaust keyword is checked. Fillers of every
        // shop-required type must actually exhaust, including the power-category filler.
        if(PoolCompatibility.IsFiller(this)&&!IsDupe&&Keywords.Contains(CardKeyword.Exhaust)){
            ExhaustOnNextPlay=false;return new CardLocation(Owner,PileType.Exhaust,CardPilePosition.Bottom);
        }
        var location=HistoryResultLocation(RoleGetResultLocationForCardPlay());
        if(location.pileType==PileType.Discard && ActiveEffects.Any(e=>e.Template=="ReturnToHandAfterPlay" || e.Template=="ReturnIfArrowAvailable" && ArrowCmd.PlayerHasAnyArrows(Owner)))location.pileType=PileType.Hand;
        return location;
    }
    public override async Task BeforeHandDraw(Player player,PlayerChoiceContext context,ICombatState state)
    {
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Bolas.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Bolas_BeforeHandDraw(player,context,state);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.ThrummingHatchet.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_ThrummingHatchet_BeforeHandDraw(player,context,state);
}finally{ExecutingEffect=previous;}}
        if(player==Owner && Pile?.Type==PileType.Exhaust && ActiveEffects.Any(e=>e.Template=="Legacy099.ExhaustPlayAtTurnStart"))await CardCmd.AutoPlay(context,this,null);
        if(player==Owner && ActiveEffects.Any(e=>e.Template=="ReturnNextTurnAfterPlay") && CombatManager.Instance.History.CardPlaysFinished.Any(e=>e.HappenedLastPlayerTurn(Owner)&&e.CardPlay.Card==this) && Pile?.Type!=PileType.Hand)
            await CardPileCmd.Add(this,PileType.Hand);
    }
    public override async Task AfterArrowDislodged(ImpaledPower power,ArrowSlot arrow,PlayerChoiceContext context,CardModel? source)
    {
        if(power.Applier!=Owner.Creature || source!=this)return;
        foreach(var e in ActiveEffects.Where(e=>e.Template=="EnergyOnArrowDislodged"))await PlayerCmd.GainEnergy(Value(e,"amount"),Owner);
    }
    public override async Task AfterArrowShot(Player owner,ArrowSlot? arrow,PlayerChoiceContext context,CardModel? source)
    {
        if(owner==Owner && arrow!=null && Pile?.Type==PileType.Discard && ActiveEffects.Any(e=>e.Template=="ReturnDiscardAfterArrowShot"))await CardPileCmd.Add(this,PileType.Hand);
    }
    public override decimal ModifyDamageMultiplicative(Creature? target,decimal amount,ValueProp props,Creature? dealer,CardModel? cardSource,CardPlay? cardPlay)
    {
        if(cardSource!=this || target==null || !target.HasPower<ImpaledPower>())return 1;
        var effects=ExecutingEffect is {} executing ? new[]{executing} : ActiveEffects;
        return effects.Where(e=>e.Template=="DamageMultiplyIfImpaled").Aggregate(1m,(factor,e)=>factor*Value(e,"multiplier"));
    }
}

