using System.Collections;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace BetterCards.Modular;

internal static class RitsuLibCompatibility
{
    private static bool _installed;

    // RitsuLib's final-content cache reads the backing dictionary rather than ModelDb.All.
    // Keep profile-specific instances out of that view too: their packets already use the
    // stable BetterCardsDynamicCard carrier plus a string ID. Never remove other mods' IDs,
    // mutate the real model database, or weaken the native peer hash comparison.
    internal static void Install()
    {
        if (_installed) return;
        var type = AccessTools.TypeByName("STS2RitsuLib.Content.Patches.ModelIdSerializationCacheDynamicContentPatch");
        if (type == null) return; // Optional interoperability; no RitsuLib dependency.
        var getter = AccessTools.DeclaredMethod(type, "GetModelDbContentById", Type.EmptyTypes);
        if (getter == null || !getter.IsStatic || getter.ReturnType != typeof(IDictionary))
        {
            Godot.GD.Print("[BetterCards] RitsuLib model-cache API is unrecognized; compatibility adapter was not installed.");
            return;
        }
        new Harmony("BetterCards.RitsuLibModelCatalog").Patch(getter,
            postfix: new HarmonyMethod(typeof(RitsuLibCompatibility), nameof(FilterProfileInstances)));
        _installed = true;
        Godot.GD.Print("[BetterCards] RitsuLib model-cache compatibility enabled; profile cards use the stable network carrier.");
    }

    private static void FilterProfileInstances(ref IDictionary? __result)
    {
        if (__result == null) return;
        var view = new Dictionary<ModelId, AbstractModel>();
        foreach (DictionaryEntry entry in __result)
        {
            // Preserve an unfamiliar dictionary unchanged rather than silently dropping data.
            if (entry.Key is not ModelId id || entry.Value is not AbstractModel model) return;
            if (model is BetterCardsDynamicCard && CustomCards.IsCustom(id.ToString())) continue;
            view.Add(id, model);
        }
        __result = view;
    }
}
