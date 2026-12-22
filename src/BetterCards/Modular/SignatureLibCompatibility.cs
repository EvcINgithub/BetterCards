using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace BetterCards.Modular;

// Keep a single set of preferences, owned and saved by SignatureLib under the native ID.
// Never change a model's ID, the actual pools, or the artwork stored in a profile.
internal static class SignatureLibCompatibility
{
    private const string Root = "SignatureLib.SignatureLibCode.";
    private static readonly Dictionary<ModelId, CardModel> Originals = new();
    private static readonly ConditionalWeakTable<FoolPrototypeCard, CardModel> Previews = new();
    private static IDictionary? _signatures;

    internal static void Install()
    {
        var manager = AccessTools.TypeByName(Root + "Core.SignatureManager");
        if (manager == null) return;
        var harmony = new Harmony("BetterCards.SignatureLib");
        try
        {
            var init = AccessTools.DeclaredMethod(manager, "Init", Type.EmptyTypes);
            var infos = AccessTools.DeclaredField(manager, "SignatureInfos");
            if (init == null || infos?.GetValue(null) is not IDictionary signatures)
                throw new NotSupportedException("Unknown SignatureManager API");

            // Include inactive versions and cards deleted from the startup profile. A later
            // profile switch rebuilds the modular instances but keeps their replacement IDs.
            foreach (var type in ModularRuntime.CardTypes)
            {
                var card = (FoolPrototypeCard)ModelDb.GetById<CardModel>(ModelDb.GetId(type));
                if (CardArtPresentation.Native(card.Definition.Replaces) is { } original)
                    Originals[card.Id] = original;
            }
            _signatures = signatures;
            harmony.Patch(init, transpiler: new HarmonyMethod(typeof(SignatureLibCompatibility), nameof(ExpandRegistration)));
            string[] names = ["HasSignature", "IsEnableSignature", "GetCurrentSignature", "GetSignatureInfos",
                "GetSignatureById", "SetCurrentSignature", "SetSignatureEnable"];
            var methods = AccessTools.GetDeclaredMethods(manager);
            foreach (var name in names)
            {
                var method = methods.Single(m => m.Name == name && m.GetParameters()[0].ParameterType == typeof(CardModel));
                harmony.Patch(method, prefix: new HarmonyMethod(typeof(SignatureLibCompatibility), nameof(UseOriginal)));
            }
            var byId = AccessTools.DeclaredMethod(manager, "GetSignatureInfos", [typeof(ModelId)]);
            if (byId != null)
                harmony.Patch(byId, prefix: new HarmonyMethod(typeof(SignatureLibCompatibility), nameof(UseOriginalId)));

            // The card library's bulk toggle reads and writes the dictionaries directly.
            // Its selectors and visible-node filter must use the same key as single-card edits.
            var library = manager.Assembly.GetType(Root + "Patch.NCardLibraryPatch");
            if (library != null)
                foreach (var method in Selectors(library))
                    harmony.Patch(method, transpiler: new HarmonyMethod(typeof(SignatureLibCompatibility), nameof(UseSignatureIds)));
            Godot.GD.Print($"[BetterCards] SignatureLib enabled for {Originals.Count} replacements.");
        }
        catch (Exception e)
        {
            harmony.UnpatchAll(harmony.Id);
            Originals.Clear();
            _signatures = null;
            Godot.GD.Print($"[BetterCards] SignatureLib compatibility unavailable: {e.Message}");
        }
    }

    private static IEnumerable<CodeInstruction> ExpandRegistration(IEnumerable<CodeInstruction> instructions)
    {
        var getter = AccessTools.PropertyGetter(typeof(ModelDb), nameof(ModelDb.AllCards));
        var found = false;
        foreach (var instruction in instructions)
        {
            yield return instruction;
            if (!instruction.Calls(getter)) continue;
            found = true;
            yield return CodeInstruction.Call(typeof(SignatureLibCompatibility), nameof(WithOriginals));
        }
        if (!found) throw new NotSupportedException("Unknown SignatureLib registration loop");
    }

    private static CardModel[] WithOriginals(IEnumerable<CardModel> cards) =>
        cards.Concat(Originals.Values).DistinctBy(c => c.Id).ToArray();

    // Custom copies only have SourceCard, so they never change the original card's settings.
    // Preserve providers targeting modular IDs directly when there is no native signature.
    private static CardModel Resolve(CardModel card) =>
        card is FoolPrototypeCard modular &&
        (Originals.TryGetValue(card.Id, out var original) || Previews.TryGetValue(modular, out original))
            && HasArt(original) ? original : card;

    private static bool HasArt(CardModel original) => _signatures?[original.Id] is IList { Count: > 0 };

    // Only the live workshop preview follows game visuals. The painter and art export
    // need to show the underlying editable artwork even when a signature is enabled.
    internal static void BindPreview(FoolPrototypeCard preview, string definitionId)
    {
        if (_signatures != null && Originals.TryGetValue(ModelId.Deserialize(definitionId), out var original))
            Previews.Add(preview, original);
    }

    private static void UseOriginalId(ref ModelId __0)
    {
        if (Originals.TryGetValue(__0, out var original) && HasArt(original)) __0 = original.Id;
    }

    private static void UseOriginal(ref CardModel __0) => __0 = Resolve(__0);

    private static IEnumerable<MethodInfo> Selectors(Type type)
    {
        foreach (var nested in type.GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Public))
        {
            foreach (var method in AccessTools.GetDeclaredMethods(nested))
                if (method.GetParameters() is [{ ParameterType: var arg }] &&
                    ((arg == typeof(CardModel) && method.ReturnType == typeof(ModelId)) ||
                     (arg == typeof(NCard) && method.ReturnType == typeof(bool))))
                    yield return method;
            foreach (var method in Selectors(nested)) yield return method;
        }
    }

    private static IEnumerable<CodeInstruction> UseSignatureIds(IEnumerable<CodeInstruction> instructions)
    {
        var getter = AccessTools.PropertyGetter(typeof(AbstractModel), nameof(AbstractModel.Id));
        foreach (var instruction in instructions)
        {
            if (instruction.Calls(getter))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = AccessTools.Method(typeof(SignatureLibCompatibility), nameof(SignatureId));
            }
            yield return instruction;
        }
    }

    private static ModelId SignatureId(AbstractModel model) => model is CardModel card ? Resolve(card).Id : model.Id;
}
