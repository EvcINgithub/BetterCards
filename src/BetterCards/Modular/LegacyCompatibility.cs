using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
namespace BetterCards.Modular;

// 0.114 removed DestroyAfterImpaled, Destroyed and ForceRemoveArrow together.
// Keep destroyed arrows unavailable for the remainder of this combat and detach them
// without firing retrieval hooks. The weak table dies with the native combat slots.
internal static class LegacyArrowDestruction
{
    private sealed class Marker { internal bool Destroyed; }
    private static readonly ConditionalWeakTable<ArrowSlot,Marker> Marked=new();
    internal static void Mark(ArrowSlot arrow)=>Marked.GetValue(arrow,_=>new());
    internal static void ClearPending(ArrowSlot arrow){if(!IsDestroyed(arrow))Marked.Remove(arrow);}
    internal static bool IsDestroyed(ArrowSlot arrow)=>Marked.TryGetValue(arrow,out var marker)&&marker.Destroyed;
    internal static void Destroy(ArrowSlot arrow){Marked.GetValue(arrow,_=>new()).Destroyed=true;arrow.Status=ArrowStatus.Away;}
    internal static bool IsMarked(ArrowSlot arrow)=>Marked.TryGetValue(arrow,out _);
    internal static async Task FinishImpale(Task original,ImpaledPower power,ArrowSlot arrow)
    {
        await original;if(!IsMarked(arrow))return;
        var remaining=power.Arrows.Where(a=>!ReferenceEquals(a,arrow)).ToArray();
        while(power.Arrows.Count>0)power.RemoveFirstArrow();
        foreach(var item in remaining)power.AddArrow(item);
        Destroy(arrow);
        await power.RemoveIfNoArrows();
    }
}
[HarmonyPatch(typeof(Hook),nameof(Hook.AfterArrowImpaled))]
internal static class LegacyDestroyAfterImpalePatch
{
    [HarmonyPostfix] private static void Postfix(ImpaledPower power,ArrowSlot arrow,ref Task __result)
    {if(LegacyArrowDestruction.IsMarked(arrow))__result=LegacyArrowDestruction.FinishImpale(__result,power,arrow);}
}
[HarmonyPatch(typeof(ArrowCmd),nameof(ArrowCmd.DislodgeArrow),[typeof(ICombatState),typeof(ImpaledPower),typeof(PlayerChoiceContext),typeof(CardModel)])]
internal static class LegacyDestroyedRetrievalPatch
{
    [HarmonyPrefix] private static bool Prefix(ImpaledPower impaledArrow,ref Task __result)
    {
        var arrow=impaledArrow.Arrows.FirstOrDefault();
        if(arrow==null||!LegacyArrowDestruction.IsMarked(arrow))return true;
        impaledArrow.RemoveFirstArrow();LegacyArrowDestruction.Destroy(arrow);__result=impaledArrow.RemoveIfNoArrows();return false;
    }
}
[HarmonyPatch(typeof(AimPower),nameof(AimPower.ModifyDamageAdditive))]
internal static class ModularHeavyAimPatch
{
    [HarmonyPostfix] private static void Postfix(CardModel? cardSource,ref decimal __result)
    {
        if(cardSource is not FoolPrototypeCard card || __result==0)return;
        var effect=card.ExecutingEffect ?? card.ActiveEffects.FirstOrDefault(e=>e.Template=="ShootWithAimMultiplier");
        if(effect?.Template=="ShootWithAimMultiplier")__result*=card.Value(effect,"multiplier");
    }
}

[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Nodes.Vfx.NImpaledArrowVfx),"OnArrowStatusUpdated")]
internal static class LegacyDestroyedArrowVfxPatch
{[HarmonyPrefix]private static bool Prefix(MegaCrit.Sts2.Core.Nodes.Vfx.NImpaledArrowVfx __instance,ArrowSlot? ____arrowSlot){if(____arrowSlot==null||!LegacyArrowDestruction.IsDestroyed(____arrowSlot))return true;__instance.QueueFree();return false;}}
[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Nodes.Combat.NFoolArrowUi),"UpdateVisuals")]
internal static class LegacyDestroyedArrowSlotPatch
{[HarmonyPostfix]private static void Postfix(MegaCrit.Sts2.Core.Nodes.Combat.NFoolArrowUi __instance){if(LegacyArrowDestruction.IsDestroyed(__instance.ArrowSlot))__instance.Hide();}}

[HarmonyPatch(typeof(ArrowCmd),"RetrieveArrow")]
internal static class LegacyClearCancelledShotPatch
{[HarmonyPostfix]private static void Postfix(ArrowSlot arrowSlot)=>LegacyArrowDestruction.ClearPending(arrowSlot);}
