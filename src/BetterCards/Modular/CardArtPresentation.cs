using BetterCards.Core;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
namespace BetterCards.Modular;

internal static class CardArtPresentation
{
    internal static CardModel? Native(string? id)=>id==null?null:ModelDb.GetByIdOrNull<CardModel>(ModelId.Deserialize(id)) is { } model && model is not FoolPrototypeCard?model:null;
    internal static string? NativePath(string? id)
    {
        if(id==null)return null;
        if(Native(id) is {} model){
            if(ResourceLoader.Exists(model.PortraitPath))return model.PortraitPath;
            if(ResourceLoader.Exists(model.BetaPortraitPath))return model.BetaPortraitPath;
        }
        // Removed historical cards can retain their atlas sprites in the current game.
        foreach(var pool in new[]{"fool","ironclad","silent","regent","necrobinder","defect","colorless","event","curse","status","token"}){
            var path="res://images/atlases/card_atlas.sprites/"+pool+"/"+ModelId.Deserialize(id).Entry.ToLowerInvariant()+".tres";
            if(ResourceLoader.Exists(path))return path;
        }
        return null;
    }
    internal static Texture2D? Preview(ModularCardDefinition card)
    {
        if(CardArtStore.Texture(card.Artwork?.Asset) is {} custom)return custom;
        var path=NativePath(card.Artwork?.NativeCard)??NativePath(card.SourceCard??card.Replaces)??CardModel.MissingPortraitPath;
        return ResourceLoader.Exists(path)?ResourceLoader.Load<Texture2D>(path):null;
    }
    internal static Texture2D LocalPortrait(FoolPrototypeCard card)
    {
        // Image presence is a local presentation concern, never a lobby/save prerequisite.
        if(CardArtStore.Texture(card.Definition.Artwork?.Asset) is {} custom)return custom;
        try{
            // Use the model's fallback, including Mad Science's current type and removed-card art.
            var path=card.PortraitPath;
            if(ResourceLoader.Exists(path)&&ResourceLoader.Load<Texture2D>(path) is {} original)return original;
        }catch{ /* A broken local art reference must not prevent rendering the card. */ }
        return ResourceLoader.Load<Texture2D>(CardModel.MissingPortraitPath);
    }
}

// The game builds OverlayPath from the model ID, including for copied and generated cards.
[HarmonyPatch(typeof(CardModel),nameof(CardModel.OverlayPath),MethodType.Getter)]
internal static class ModularOverlayPathPatch
{
    [HarmonyPrefix]
    private static bool Prefix(CardModel __instance,ref string __result)
    {
        if(__instance is not FoolPrototypeCard card || card.NativeOverlayPath is not {} path)return true;
        __result=path;
        return false;
    }
}

[HarmonyPatch]
internal static class ModularCustomPortraitPatch
{
    private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
    {
        yield return AccessTools.PropertyGetter(typeof(CardModel),nameof(CardModel.Portrait));
        yield return AccessTools.PropertyGetter(typeof(CardModel),nameof(CardModel.BigPortrait));
    }
    [HarmonyPrefix]private static bool Prefix(CardModel __instance,ref Texture2D __result)
    {
        if(__instance is not FoolPrototypeCard card||card.Definition.Artwork==null)return true;
        // Apply the same fallback to the hand and inspect screen, without the big-art preload cache.
        __result=CardArtPresentation.LocalPortrait(card);return false;
    }
}
