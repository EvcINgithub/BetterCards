using BetterCards.Core;
using BetterCards.Modular;
using Godot;

internal static class PortableProfilesSmoke
{
    private static string _legacy="",_legacyBytes="",_asset="";
    private static CardConfiguration _config=null!;
    internal static void Prepare()
    {
        ModularRuntime.ConfigPathOverride=null;
        ModularRuntime.LegacyConfigPathOverride=ProjectSettings.GlobalizePath("user://old-AppData/BetterCards/fool-modules.json");
        CardArtStore.ModDirectoryOverride=ProjectSettings.GlobalizePath("user://portable/"+Guid.NewGuid().ToString("N")+"/Game/mods/BetterCards");
        _legacy=ModularRuntime.LegacyConfigPath;
        _config=ConfigurationJson.Read<ConfigurationProfileDocument>(System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://../src/BetterCards/Modular/Profiles099/AllComplete.json"))).Configuration;
        using var image=Image.CreateEmpty(16,16,false,Image.Format.Rgba8);image.Fill(Colors.Gold);var bytes=image.SavePngToBuffer();_asset=CardArtStore.HashName(bytes);
        System.IO.Directory.CreateDirectory(CardArtStore.LegacyDirectoryPath);System.IO.File.WriteAllBytes(System.IO.Path.Combine(CardArtStore.LegacyDirectoryPath,_asset),bytes);
        _config.Cards[0]=_config.Cards[0] with{Name="我的便携卡牌",Artwork=new(Asset:_asset)};
        var library=new ConfigurationLibrary(1,"portable-selected",[new("portable-selected","我的组合",_config){Description="保留名称、描述、卡图和当前选择"},new("portable-other","另一个方案",_config){Description="第二个自定义方案"}]);
        _legacyBytes=ConfigurationJson.Write(library);System.IO.File.WriteAllText(_legacy+".profiles.json",_legacyBytes);
        System.IO.File.WriteAllText(_legacy,"outdated single config must not override profile library");
    }
    internal static void Run()
    {
        int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Portable profiles: "+why);checks++;}
        void Reject(Action action,string why){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("Accepted "+why);}
        var initial=ModularRuntime.Profiles;
        Check(ModularRuntime.ProfilesPath==System.IO.Path.Combine(CardArtStore.ModDirectory,"Profiles","profiles.json"),"Production library path inside loaded mod");
        Check(initial.SelectedId=="portable-selected"&&ModularRuntime.SelectedProfileName=="我的组合","Actual startup migrates selected profile");
        Check(initial.Profiles.Single(p=>p.Id=="portable-selected").Description=="保留名称、描述、卡图和当前选择"&&initial.Profiles.Any(p=>p.Id=="portable-other"),"Startup preserves all custom profiles and descriptions");
        Check(ConfigurationJson.Write(ModularRuntime.Draft)==ConfigurationJson.Write(_config),"Startup preserves exact selected rules and artwork references");
        Check(RunConfiguration.Start("portable",ModularRuntime.Draft,FoolPrototypeCatalog.Modules.Registry).Fingerprint==RunConfiguration.Start("portable",_config,FoolPrototypeCatalog.Modules.Registry).Fingerprint,"Storage migration preserves run fingerprint");
        Check(System.IO.File.ReadAllText(_legacy+".profiles.json")==_legacyBytes,"Old library retained unchanged");
        Check(System.IO.File.Exists(CardArtStore.FilePath(_asset))&&CardArtStore.Texture(_asset)!=null,"Legacy art still migrates independently from AppData");
        var id=ModularRuntime.CreateProfile("新建便携方案",_config,"在新目录保存");ModularRuntime.SelectProfile(id);
        Check(ConfigurationJson.Read<ConfigurationLibrary>(System.IO.File.ReadAllText(ModularRuntime.ProfilesPath)).SelectedId==id,"New profile and selection persist inside mod");
        Check(System.IO.File.ReadAllText(_legacy+".profiles.json")==_legacyBytes,"Saving portable profile never writes old AppData library");
        var originalMod=CardArtStore.ModDirectory;var originalFile=ModularRuntime.ProfilesPath;
        var originalBytes=System.IO.File.ReadAllText(originalFile);
        var receiver=ProjectSettings.GlobalizePath("user://receiver/"+Guid.NewGuid().ToString("N")+"/OtherGame/mods/BetterCards");
        foreach(var file in System.IO.Directory.GetFiles(originalMod,"*",SearchOption.AllDirectories)){
            var target=System.IO.Path.Combine(receiver,System.IO.Path.GetRelativePath(originalMod,file));System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(target)!);System.IO.File.Copy(file,target);
        }
        CardArtStore.ModDirectoryOverride=receiver;
        Check(ModularRuntime.ProfilesPath==System.IO.Path.Combine(System.IO.Path.GetFullPath(receiver),"Profiles","profiles.json"),"Moving mod folder relocates profile path");
        Check(!PortableProfiles.Migrate(_legacy,ModularRuntime.ConfigPath,ModularRuntime.ProfilesPath,_config,ModularRuntime.ValidateComplete),"Existing portable library takes precedence over receiving PC's old library");
        var copied=new ConfigurationProfiles(ModularRuntime.ProfilesPath,_config,ModularRuntime.ValidateComplete);
        Check(copied.Read().SelectedId==id&&ConfigurationJson.Write(copied.Read())==originalBytes,"Folder copy preserves complete library and selected profile");
        Check(CardArtStore.Texture(_asset)!=null&&copied.Selected.Configuration.Cards[0].Artwork?.Asset==_asset,"Folder copy restores matching artwork without path edits");
        copied.Create("接收端新方案",_config,"仅写入接收端");
        Check(System.IO.File.ReadAllText(originalFile)==originalBytes,"Receiver edits do not affect original folder");
        Check(!originalBytes.Contains(originalMod)&&!originalBytes.Contains(receiver),"Configuration has no machine-specific resource paths");
        CardArtStore.ModDirectoryOverride=originalMod;
        var cases=ProjectSettings.GlobalizePath("user://migration-cases/"+Guid.NewGuid().ToString("N"));System.IO.Directory.CreateDirectory(cases);
        var old=System.IO.Path.Combine(cases,"old.json");var targetConfig=System.IO.Path.Combine(cases,"mod","Profiles","fool-modules.json");var targetProfiles=System.IO.Path.Combine(cases,"mod","Profiles","profiles.json");
        System.IO.File.WriteAllText(old,ConfigurationJson.Write(_config));
        Check(PortableProfiles.Migrate(old,targetConfig,targetProfiles,_config,ModularRuntime.ValidateComplete),"Legacy single configuration migrates");
        var fromSingle=new ConfigurationProfiles(targetProfiles,ConfigurationJson.Read<CardConfiguration>(System.IO.File.ReadAllText(targetConfig)),ModularRuntime.ValidateComplete);
        Check(ConfigurationJson.Write(fromSingle.Selected.Configuration)==ConfigurationJson.Write(_config),"Legacy single config becomes portable profile without rule changes");
        Check(!PortableProfiles.Migrate(old,targetConfig,targetProfiles,_config,ModularRuntime.ValidateComplete),"Repeat startup cannot overwrite portable configuration");
        var bad=System.IO.Path.Combine(cases,"bad.json");System.IO.File.WriteAllText(bad+".profiles.json","corrupt");
        var failed=System.IO.Path.Combine(cases,"failed","profiles.json");
        Reject(()=>PortableProfiles.Migrate(bad,failed+".single",failed,_config,ModularRuntime.ValidateComplete),"corrupt legacy library");
        Check(!System.IO.File.Exists(failed)&&!System.IO.Directory.EnumerateFiles(System.IO.Path.GetDirectoryName(failed)!).Any(),"Failed migration leaves no partial/default library");
        System.IO.File.WriteAllText(failed,"keep destination");
        Check(!PortableProfiles.Migrate(bad,failed+".single",failed,_config,ModularRuntime.ValidateComplete)&&System.IO.File.ReadAllText(failed)=="keep destination","Even damaged existing portable files are never overwritten by old local data");
        GD.Print($"PASS: {checks} portable profile checks (real startup, migration, selection, artwork, folder copy, receiver precedence and corrupt files).");
    }
}
