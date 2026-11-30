using BetterCards.Core;
namespace BetterCards.Modular;
internal static class MelodyDefinitions
{
    internal static EffectDefinition Damage(decimal amount,decimal growth,EffectTarget target=EffectTarget.SelectedEnemy)=>new()
    {InstanceId="damage",Template="Damage",Target=target,Numbers=new(){["amount"]=new(amount,growth),["hits"]=new(1)}};
}
public sealed class BetterCardsFool_113_WahSweep() : FoolPrototypeCard(EmotionDefinitions.Card("WAH_SWEEP","WahSweep","Attack","Common",1,
    [MelodyDefinitions.Damage(8,3,EffectTarget.AllEnemies)]) with {Tags=["Wah"]});
public sealed class BetterCardsFool_113_WahCho() : FoolPrototypeCard(EmotionDefinitions.Card("WAH_CHO","WahCho","Attack","Uncommon",0,
    [EmotionDefinitions.Effect("block","GainBlock","amount",3,2),MelodyDefinitions.Damage(3,2)]) with {Tags=["Wah","Cho"]});
public sealed class BetterCardsFool_113_WahChoKi() : FoolPrototypeCard(EmotionDefinitions.Card("WAH_CHO_KI","WahChoKi","Attack","Rare",1,
    [EmotionDefinitions.Effect("block","GainBlock","amount",9,3),MelodyDefinitions.Damage(9,3),EmotionDefinitions.Effect("draw","Draw","count",1,1)]) with {Tags=["Wah","Cho","Ki"]});
public sealed class BetterCardsFool_113_ChoReady() : FoolPrototypeCard(EmotionDefinitions.Card("CHO_READY","ChoReady","Skill","Common",1,
    [EmotionDefinitions.Effect("block","GainBlock","amount",8,3),EmotionDefinitions.Effect("aim","ApplySelf.AimPower","amount",3,2)]) with {Tags=["Cho"]});
