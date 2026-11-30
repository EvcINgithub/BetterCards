using System.Reflection;
using Godot;
using HarmonyLib;
using BetterCards.Modular;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;
namespace BetterCards;
[ModInitializer(nameof(Initialize))]
public partial class Main:Node
{
    // Retained for opening historical editor data in development; no live vanilla hooks use this manifest.
    internal static CardEditManifest Manifest {get;set;}=CardEditManifest.Empty();
    internal static readonly string ManifestPath=CardEditManifestStore.DefaultPath;
    internal static void SaveManifest()=>CardEditManifestStore.Save(ManifestPath,Manifest);
    public static void Initialize()
    {
        if(GameCompatibility.BlockReason is {} reason){
            GD.Print("[BetterCards] "+reason);
            new Harmony("BetterCards.version-guard").CreateClassProcessor(typeof(SettingsScreenPatch)).Patch();return;
        }
        new Harmony("BetterCards").PatchAll(Assembly.GetExecutingAssembly());
        CardArtStore.InitializeDirectory();
        GD.Print("[BetterCards] 0.114 all-character modular cards; preserved Fool 0.113 profiles, fully unlocked cards and guarded run snapshots.");
    }
}
[HarmonyPatch(typeof(NSettingsScreen),"_Ready")]
internal static class SettingsScreenPatch
{
    [HarmonyPostfix]private static void AddEditorButton(NSettingsScreen __instance)
    {
        var panel=__instance.GetNode<NSettingsPanel>("%GeneralSettings");
        var content=panel.Content;
        if(content.GetNodeOrNull<Control>("BetterCardsSettingsEntry")!=null)return;
        var row=new HBoxContainer{Name="BetterCardsSettingsEntry",CustomMinimumSize=new(0,76),Theme=CardEditorOverlay.CreateTheme()};
        row.Theme.DefaultFontSize=28;
        row.AddThemeConstantOverride("separation",16);
        row.AddChild(new Label{Text="BetterCards",SizeFlagsHorizontal=Control.SizeFlags.ExpandFill});
        var button=new Button{Name="BetterCardsButton",Text="卡牌工坊",CustomMinimumSize=new(240,60),SizeFlagsVertical=Control.SizeFlags.ShrinkCenter};
        var profiles=new Button{Name="BetterCardsProfilesButton",Text="配置方案",CustomMinimumSize=new(240,60),SizeFlagsVertical=Control.SizeFlags.ShrinkCenter};
        button.Pressed+=()=>ModularEditorOverlay.Open(__instance);
        profiles.Pressed+=()=>ModularProfilesOverlay.Open(__instance);
        row.AddChild(button);row.AddChild(profiles);
        if(GameCompatibility.BlockReason is {} error){button.Disabled=true;profiles.Disabled=true;button.TooltipText=error;profiles.TooltipText=error;}
        content.AddChild(row);content.MoveChild(row,0);
        panel.CallDeferred("RefreshSize");
    }
}
