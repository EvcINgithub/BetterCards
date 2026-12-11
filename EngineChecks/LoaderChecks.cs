using Godot;
using HarmonyLib;
using BetterCards.Modular;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;
static class LoaderChecks
{
    public static void LoadExample()
    {
        var previousState=ModManager.State;
        AccessTools.Property(typeof(ModManager),"State").SetValue(null,default(ModManagerState));
        var manifest=System.Text.Json.JsonSerializer.Deserialize(System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://../examples/BetterCardsExampleActions/BetterCardsExampleActions.json")),JsonSerializationUtility.GetTypeInfo<ModManifest>())!;
        var mod=new Mod{path=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug"),manifest=manifest,modSource=ModSource.ModsDirectory};
        ((List<Mod>)AccessTools.Field(typeof(ModManager),"_mods").GetValue(null)!).Add(mod);
        TestMode.IsOn=false;
        try{AccessTools.Method(typeof(ModManager),"TryLoadMod").Invoke(null,[mod]);}finally{TestMode.IsOn=true;AccessTools.Property(typeof(ModManager),"State").SetValue(null,previousState);}
        if(mod.state!=ModLoadState.Loaded||mod.errors is {Count:>0}||mod.assemblies.Count!=1)throw new Exception("Native loader rejected independent example extension");
        GD.Print("PASS: independent example DLL loaded and registered through native ModInitializer.");
    }
    public static void Load()
    {
        // The standalone Godot harness has no release_info.json beside its executable.
        AccessTools.Field(typeof(MegaCrit.Sts2.Core.Debug.ReleaseInfoManager),"<SemVer>k__BackingField").SetValue(MegaCrit.Sts2.Core.Debug.ReleaseInfoManager.Instance,new MegaCrit.Sts2.Core.Debug.SemanticVersion(0,115,0));
        // Exercise the real DLL loader/initializer, using isolated test settings, without Steam startup.
        var manifest=System.Text.Json.JsonSerializer.Deserialize(System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://../src/BetterCards/BetterCards.json")),JsonSerializationUtility.GetTypeInfo<ModManifest>())!;
        var mod=new Mod{path=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug"),manifest=manifest,modSource=ModSource.ModsDirectory};
        AccessTools.Field(typeof(ModManager),"_settings").SetValue(null,new ModSettings{PlayerAgreedToModLoading=true});
        AccessTools.Field(typeof(ModManager),"_fileIo").SetValue(null,new ModManagerFileIo());
        ((List<Mod>)AccessTools.Field(typeof(ModManager),"_mods").GetValue(null)!).Add(mod);
        TestMode.IsOn=false;
        try{AccessTools.Method(typeof(ModManager),"TryLoadMod").Invoke(null,[mod]);}
        finally{TestMode.IsOn=true;}
        if(mod.state!=ModLoadState.Loaded || mod.errors is {Count:>0} || mod.assemblies.Count!=1)throw new Exception("Native mod loader rejected packaged DLL/initializer");
        AccessTools.Property(typeof(ModManager),"State").SetValue(null,ModManagerState.Initialized);
        GD.Print("PASS: native mod DLL loader, manifest, initializer and dependency discovery.");
    }
}
