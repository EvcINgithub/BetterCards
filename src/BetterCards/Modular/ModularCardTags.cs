using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

internal static class ModularCardTags
{
    // Existing configurations retain their behavior without rewriting the locked run snapshot.
    // The Hang action carries this tag; any other card may opt in using its editable tags.
    internal static bool InheritedHang(ModularCardDefinition card, int level) =>
        card.Effects.Any(e => e.Template == "Role.Hang.1" && e.ActiveAt(level));
    internal static bool IsHang(FoolPrototypeCard card) =>
        card.Definition.Tags.Contains("Hang") || InheritedHang(card.Definition, card.CurrentUpgradeLevel);
}

[HarmonyPatch(typeof(HangPower), nameof(HangPower.ModifyDamageMultiplicative))]
internal static class ModularHangDamagePatch
{
    [HarmonyPrefix]
    private static bool Prefix(HangPower __instance, Creature? target, CardModel? cardSource, ref decimal __result)
    {
        if (cardSource is not FoolPrototypeCard modular) return true;
        __result = target == __instance.Owner && ModularCardTags.IsHang(modular) ? __instance.Amount : 1m;
        return false;
    }
}
