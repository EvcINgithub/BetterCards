using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Runs;
namespace BetterCards.Modular;

// A fixed generator must never resurrect a deleted canonical definition. Known references
// are rejected at profile validation; this guard also covers external mods/future generators.
[HarmonyPatch]
internal static class RemovedCardGuard
{
    private static IEnumerable<System.Reflection.MethodBase> TargetMethods()=>new[]{typeof(CombatState),typeof(RunState)}.Select(t=>AccessTools.Method(t,"CreateCard",[typeof(CardModel),typeof(Player)]));
    [HarmonyPrefix]private static void Prefix(CardModel canonicalCard)
    {if(ModularRuntime.Ready&&ModularRuntime.IsRemoved(canonicalCard))throw new InvalidDataException("当前方案已删除卡牌，生成入口不能恢复它："+canonicalCard.Id);}
}
