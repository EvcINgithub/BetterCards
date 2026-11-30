using BetterCards.Core;
using MegaCrit.Sts2.Core.Entities.Cards;
namespace BetterCards.Modular;
internal static class EmotionDefinitions
{
    internal static EffectDefinition Effect(string id,string template,string parameter,decimal value,decimal growth=0)=>new()
    {InstanceId=id,Template=template,Target=EffectTarget.Self,Numbers=new(){[parameter]=new(value,growth)}};
    internal static ModularCardDefinition Card(string id,string name,string type,string rarity,int cost,List<EffectDefinition> effects,List<string>? keywords=null,int? cap=1,int costGrowth=0)=>new()
    {Id="CARD.BETTER_CARDS_FOOL_113_"+id,Replaces="CARD."+id,Name=name,CardType=type,Rarity=rarity,VisualPool=id=="SADNESS"?"Status":id=="JOY"?"Token":"Fool",RewardPool=id=="SADNESS"?"Status":id=="JOY"?"Token":"Fool",Cost=new(cost,costGrowth),Effects=effects,Keywords=keywords??[],MaximumUpgradeLevel=cap};
}
public sealed class BetterCardsFool_113_Sadness() : FoolPrototypeCard(EmotionDefinitions.Card("SADNESS","悲伤","Status","Status",-1,[],["Retain","Unplayable"],0))
{ public override bool CanBeGeneratedInCombat=>false; }
public sealed class BetterCardsFool_113_Joy() : FoolPrototypeCard(EmotionDefinitions.Card("JOY","喜悦","Skill","Token",0,
    [EmotionDefinitions.Effect("energy","GainEnergy","amount",1,1),EmotionDefinitions.Effect("draw","Draw","count",1)],["Exhaust"]));
public sealed class BetterCardsFool_113_Rummage() : FoolPrototypeCard(EmotionDefinitions.Card("RUMMAGE","Rummage","Skill","Uncommon",1,
    [EmotionDefinitions.Effect("draw","Draw","count",3,1),EmotionDefinitions.Effect("sadness","GenerateModularSadness","count",1)]));
public sealed class BetterCardsFool_113_BrightenUp() : FoolPrototypeCard(EmotionDefinitions.Card("BRIGHTEN_UP","BrightenUp","Skill","Rare",1,
    [EmotionDefinitions.Effect("sadness","GenerateModularSadness","count",2),EmotionDefinitions.Effect("joy","GenerateModularJoy","count",2,1)],["Exhaust"]));
public sealed class BetterCardsFool_113_Growth() : FoolPrototypeCard(EmotionDefinitions.Card("GROWTH","Growth","Skill","Uncommon",1,
    [EmotionDefinitions.Effect("growth","ExhaustModularSadnessForStretch","perCard",4,2)]));
public sealed class BetterCardsFool_113_Tune() : FoolPrototypeCard(EmotionDefinitions.Card("TUNE","Tune","Power","Uncommon",2,
    [EmotionDefinitions.Effect("tune","ApplySelf.LegacyTune","amount",1)],costGrowth:-1));
public sealed class BetterCardsFool_113_Ensemble() : FoolPrototypeCard(EmotionDefinitions.Card("ENSEMBLE","Ensemble","Skill","Rare",3,
    [EmotionDefinitions.Effect("ensemble","ApplySelf.LegacyEnsemble","amount",4,1)],["Exhaust"])) { public override CardMultiplayerConstraint MultiplayerConstraint=>CardMultiplayerConstraint.MultiplayerOnly; }



