using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Monsters;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard
{
    internal void AddHistoryAdjustment(EffectDefinition effect,string parameter,decimal delta)
    {
        var values=ConfigurationJson.Read<Dictionary<string,decimal>>(SpecialAdjustments);var key=effect.InstanceId+"_"+parameter;
        values[key]=values.GetValueOrDefault(key)+delta;SpecialAdjustments=ConfigurationJson.Write(values);
    }
    internal void SetWitherLevel(int level)
    {
        var values=ConfigurationJson.Read<Dictionary<string,decimal>>(SpecialAdjustments);
        foreach(var e in ActiveEffects.Where(e=>e.Template=="History105.Wither"))values[e.InstanceId+"_amount"]=level*Value(e,"increase");
        SpecialAdjustments=ConfigurationJson.Write(values);
    }
    private CardLocation HistoryResultLocation(CardLocation location)
    {
        if(CombatState==null||!ActiveEffects.Any(e=>e.Template=="History108.TheBall"))return location;
        var allies=CombatState.GetTeammatesOf(Owner.Creature).Where(c=>c!=null&&c.IsAlive&&c.IsPlayer&&c.Player!=Owner).ToList();
        if(allies.Count==0)return location;
        location.player=Owner.RunState.Rng.CombatTargets.NextItem(allies)!.Player!;
        if(location.pileType==PileType.Discard){location.pileType=PileType.Draw;location.position=CardPilePosition.Random;}
        return location;
    }
}
[HarmonyPatch(typeof(Aeonglass),"IncreasingIntensityMove")]
internal static class HistoricalWitherEscalation
{
    [HarmonyPrefix] private static void Prefix(IReadOnlyList<Creature> targets)
    {foreach(var target in targets)foreach(var c in target.Player?.PlayerCombatState?.AllCards.OfType<FoolPrototypeCard>().ToArray()??[])
        foreach(var e in c.ActiveEffects.Where(e=>e.Template=="History105.Wither"))c.AddHistoryAdjustment(e,"amount",c.Value(e,"increase"));}
}
[HarmonyPatch(typeof(Aeonglass),nameof(Aeonglass.AfterCardGeneratedForCombat))]
internal static class HistoricalWitherGeneration
{
    [HarmonyPostfix] private static void Postfix(Aeonglass __instance,CardModel card)
    {if(card is FoolPrototypeCard f && f.ActiveEffects.Any(e=>e.Template=="History105.Wither"))f.SetWitherLevel(__instance.WitherUpgradeCount);}
}
