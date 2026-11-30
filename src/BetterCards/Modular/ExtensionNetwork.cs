using BetterCards.Extensions;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace BetterCards.Modular;

// Reuse the native symmetric handshake and its user-facing missing/mismatched mod list.
// This runs before either new-run or loaded-run lobby entry; no new packet layout is introduced.
[HarmonyPatch(typeof(ModManager),nameof(ModManager.GetGameplayRelevantModNameList))]
internal static class ExtensionHandshakePatch
{
    [HarmonyPostfix] internal static void Postfix(ref List<string>? __result)
    {
        var identities=ActionExtensions.NetworkIdentities().ToArray();
        if(identities.Length==0)return;
        __result=(__result??[]).Concat(identities).Distinct(StringComparer.Ordinal).ToList();
    }
}
