#if SIGNATURELIB_TEST
// Optional integration test with the locally installed library, two fixture providers
// and a memory-only signature_settings.save. No third-party resources are distributed.
using System.Reflection;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Saves;
using SignatureLib.SignatureLibCode.Core;
using SignatureLib.SignatureLibCode;

internal static class SignatureLibSmoke
{
    public class SettingsStore : DispatchProxy
    {
        internal string Json = """{"signature_enable_setting":{"CARD.STRIKE_IRONCLAD":true},"signature_current_select":{"CARD.STRIKE_IRONCLAD":"by-set"}}""";
        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            if (args?[0] is not "signature_settings.save") throw new Exception("Unexpected save path");
            switch (method!.Name)
            {
                case "FileExists": return true;
                case "ReadFile": return Json;
                case "WriteFile": Json = (string)args[1]!; return null;
                default: throw new NotSupportedException(method.Name);
            }
        }
    }

    internal static void Init()
    {
        var path = System.Environment.GetEnvironmentVariable("SIGNATURELIB_DIR")!;
        if (!ProjectSettings.LoadResourcePack(System.IO.Path.Combine(path,"SignatureLib.pck"), false))
            throw new Exception("Cannot mount SignatureLib assets");
        SignatureLibMain.Initialize();
    }

    internal static void Run(Node root)
    {
        var field = AccessTools.Field(typeof(SaveManager), "_saveStore");
        var old = field.GetValue(SaveManager.Instance);
        var store = (SettingsStore)DispatchProxy.Create(field.FieldType, typeof(SettingsStore));
        field.SetValue(SaveManager.Instance, store);
        try { Verify(root,store); }
        finally { field.SetValue(SaveManager.Instance, old); }
    }

    private static void Verify(Node root, SettingsStore store)
    {
        static void Check(bool ok,string why) { if (!ok) throw new Exception("SignatureLib: " + why); }
        ModularRuntime.SelectProfile("builtin-history-115");
        var cards = ModularRuntime.Cards.Where(c => c.Definition.Replaces != null && c.Original != null &&
            c.Definition.RewardPool is "Ironclad" or "Silent" or "Regent" or "Necrobinder" or "Defect" or "Fool").ToArray();
        var keys = cards.Select(c => c.Original!.Id.Entry).ToHashSet();
        var sample = cards.Single(c => c.Definition.Replaces == "CARD.STRIKE_IRONCLAD");
        var original = sample.Original!;
        var before = sample.Id;
        var img = original.PortraitPath;
        int visits = 0;
        SignatureManager.RegisterSignatureInfosProvider(card => {
            if (card.Id == original.Id) visits++;
            return keys.Contains(card.Id.Entry) ? [new SignatureInfo { Id = "by-entry", Img = img }] : [];
        });
        SignatureManager.RegisterSignatureSetsProvider(card => card.Id.Entry == "STRIKE_IRONCLAD" ?
            [("by-set",img,Vector2.One,(Func<LocString>)null!,(Func<LocString>)null!)] : []);
        AccessTools.Method(typeof(SignatureManager),"Init").Invoke(null,null);
        int matched = cards.Count(c => c.GetSignatureById("by-entry") != null);
        GD.Print($"SignatureLib by-entry={matched}/{cards.Length} visits={visits} settings={sample.GetCurrentSignature()?.Id}");
        Check(cards.Length > 0 && matched == cards.Length && visits == 1 && sample.GetSignatureInfos().Count() == 2, "registration");
        Check(sample.HasSignature() && sample.IsEnableSignature() && sample.GetCurrentSignature()?.Id == "by-set", "saved choice");
        sample.SetSignatureEnable(false);
        sample.SetCurrentSignature(sample.GetSignatureById("by-entry")!);
        Check(!original.IsEnableSignature() && original.GetCurrentSignature()?.Id == "by-entry", "modular to original");
        Check(store.Json.Contains("\"CARD.STRIKE_IRONCLAD\":false") && store.Json.Contains("\"CARD.STRIKE_IRONCLAD\":\"by-entry\"") &&
            !store.Json.Contains("BETTER_CARDS"), "saved keys");
        original.SetSignatureEnable(true);
        original.SetCurrentSignature(original.GetSignatureById("by-set")!);
        SignatureManager.CurrentSignature.Clear();
        SignatureManager.SignatureEnable.Clear();
        SignatureManager.LoadSignatureSetting();
        foreach (string id in new[]{"builtin-history-114","builtin-history-115"})
        {
            ModularRuntime.SelectProfile(id);
            var active = ModularRuntime.Cards.Single(c => c.Definition.Replaces == "CARD.STRIKE_IRONCLAD").ToMutable();
            Check(active.Id == before && active.GetCurrentSignature()?.Id == "by-set" &&
                active.IsEnableSignature() && active.GetCurrentSignature()!.ImgTexture != null, "roundtrip " + id);
        }
        var config = ModularRuntime.Draft;
        using var image = Image.CreateEmpty(96,64,false,Image.Format.Rgba8);
        image.Fill(Colors.Red);
        var asset = CardArtStore.Save(image);
        var changed = sample.Definition with { Artwork = new(Asset:asset) };
        var copy = CustomCards.Copy(changed);
        var custom = ModularRuntime.CreateProfile("异画测试",config with {
            Cards = [..config.Cards.Select(c => c.Id == changed.Id ? changed : c), copy] });
        ModularRuntime.SelectProfile(custom);
        var edited = ModularRuntime.Cards.Single(c => c.Id == before);
        Check(!ModularRuntime.Cards.Single(c => c.Definition.Id == copy.Id).HasSignature(), "independent copy");
        Check(edited.IsEnableSignature() && edited.GetCurrentSignature()?.Id == "by-set", "art priority");
        Check(SignatureManager.GetSignatureById(edited.Id,"by-set") != null, "lookup by modular ID");
        var selectors = typeof(SignatureManager).Assembly.GetTypes()
            .Where(t => t.FullName!.Contains("NCardLibraryPatch+"))
            .SelectMany(t => AccessTools.GetDeclaredMethods(t))
            .Where(m => m.ReturnType == typeof(ModelId) && m.GetParameters() is [{ ParameterType:var arg }] && arg == typeof(CardModel))
            .ToArray();
        Check(selectors.Length >= 2 && selectors.All(m => original.Id.Equals(m.Invoke(
            m.IsStatic ? null : Activator.CreateInstance(m.DeclaringType!, true), [edited]))), "library bulk selectors");
        var preview = new WorkshopCardPreview();
        root.AddChild(preview);
        preview.ShowCard(changed, 1, showSignature:true);
        Check(preview.CardView!.SignatureImg() is { Visible:true }, "live workshop preview");
        preview.ShowCard(changed);
        Check(preview.CardView!.SignatureImg() is not { Visible:true }, "art editor preview");
        preview.QueueFree();
        var node = ResourceLoader.Load<PackedScene>("res://scenes/cards/card.tscn").Instantiate<NCard>();
        root.AddChild(node);
        node.Model = edited;
        node.UpdateVisuals(PileType.None,CardPreviewMode.Normal);
        var signature = node.SignatureImg();
        Check(signature is { Visible:true } && signature.Texture == edited.GetCurrentSignature()!.ImgTexture, "visible signature");
        var portrait = (TextureRect)NCardHelper.Portrait.GetValue(node)!;
        Check(!portrait.Visible, "original portrait hidden");
        edited.SetSignatureEnable(false);
        node.HideSignature();
        Check(!signature!.Visible && portrait.Visible && portrait.Texture == CardArtStore.Texture(asset), "local fallback");
        node.QueueFree();
        GD.Print("PASS: SignatureLib providers, saved settings, profile switches, custom art priority and fallback.");
    }
}
#endif
