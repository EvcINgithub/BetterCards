using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace BetterCards.Modular;

// Presentation only: keep configured costs, upgrade rules and CanPlay unchanged.
[HarmonyPatch]
internal static class UnplayableCostPresentation
{
    private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(NCard),"UpdateEnergyCostVisuals");
        yield return AccessTools.Method(typeof(NCard),"UpdateStarCostVisuals");
        yield return AccessTools.Method(typeof(NCard),"UpdateStarCostText");
    }
    [HarmonyPostfix] private static void Postfix(NCard __instance,TextureRect ____energyIcon,TextureRect ____unplayableEnergyIcon,TextureRect ____starIcon,TextureRect ____unplayableStarIcon)
    {
        if(__instance.Visibility!=ModelVisibility.Visible||__instance.Model is not FoolPrototypeCard card||!card.Keywords.Contains(CardKeyword.Unplayable))return;
        ____energyIcon.Hide();____unplayableEnergyIcon.Hide();____starIcon.Hide();____unplayableStarIcon.Hide();
    }
}
