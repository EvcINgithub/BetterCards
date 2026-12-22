using System.Runtime.CompilerServices;
using System.Globalization;
using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.TestSupport;
public partial class EngineSmoke:Node
{
    private static Dictionary<string,LocTable> LoadNativeTables()
    {
        var tables=new Dictionary<string,LocTable>();
        foreach(var language in new[]{"eng","zhs"}){
            var dir="res://localization/"+language;
            foreach(var file in DirAccess.GetFilesAt(dir).Where(f=>f.EndsWith(".json"))){
                var name=System.IO.Path.GetFileNameWithoutExtension(file);
                var values=System.Text.Json.JsonSerializer.Deserialize<Dictionary<string,string>>(Godot.FileAccess.GetFileAsString(dir+"/"+file))!;
                if(tables.TryGetValue(name,out var table))table.MergeWith(values);else tables[name]=new(name,values);
            }
        }
        return tables;
    }
    private int _checks;
    private void Check(bool condition,string message){if(!condition)throw new Exception(message);_checks++;}
    public override async void _Ready()
    {
        try{
            TestMode.IsOn=true;
            Check(ProjectSettings.LoadResourcePack(System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("STS2_INSTALL_DIR")??@"D:\Game\steamapps\common\Slay the Spire 2","SlayTheSpire2.pck"),false),"Cannot mount game assets");
            ModularRuntime.ConfigPathOverride=ProjectSettings.GlobalizePath("user://test-config.json");
            CardArtStore.ModDirectoryOverride=ProjectSettings.GlobalizePath("user://installed-mod/BetterCards");
            if(OS.GetCmdlineUserArgs().Contains("--portable-profiles"))PortableProfilesSmoke.Prepare();
            if(System.IO.File.Exists(ModularRuntime.ProfilesPath))System.IO.File.Delete(ModularRuntime.ProfilesPath);
            if(OS.GetCmdlineUserArgs().Contains("--flexible")){
                var file=System.IO.Path.GetFullPath(System.IO.Path.Combine(ProjectSettings.GlobalizePath("res://"),"../reference/silent-0.99.profile.json"));
                var document=ConfigurationJson.Read<ConfigurationProfileDocument>(System.IO.File.ReadAllText(file));
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ModularRuntime.ConfigPath)!);
                System.IO.File.WriteAllText(ModularRuntime.ConfigPath,ConfigurationJson.Write(document.Configuration));
            }
            if(OS.GetCmdlineUserArgs().Contains("--signature")){
#if SIGNATURELIB_TEST
                SignatureLibSmoke.Init();
#else
                throw new InvalidOperationException("Set SIGNATURELIB_DIR to your SignatureLib folder and rebuild EngineChecks.");
#endif
            }
            LoaderChecks.Load();
            CardVisualSmoke.BindNativeScripts();
            if(OS.GetCmdlineUserArgs().Contains("--extensions")){ExtensionSmoke.BeforeModels();LoaderChecks.LoadExample();}
            if(OS.GetCmdlineUserArgs().Contains("--extensions-missing"))ExtensionSmoke.PrepareMissing();
            
            ModelDb.Init();AssemblyInfo.Init();AssemblyInfo.ModMap![typeof(FoolPrototypeCard).Assembly]=new(){path="test",manifest=new(){id="BetterCards",affectsGameplay=true}};
            ModelIdSerializationCache.Init();ModelDb.InitIds();
            if(OS.GetCmdlineUserArgs().Contains("--flexible")){
                Check(ModularRuntime.Cards.Count==551,"Custom profile cold start");
                Check(ModelDb.GetByIdOrNull<CardModel>(ModelId.Deserialize("CARD.BETTER_CARDS_CUSTOM_SILENT_099_FOLLOW_THROUGH")) is BetterCardsDynamicCard,"Custom model cold registration");
                GD.Print("PASS: custom profile cold start before network index initialization.");
            }
            if(!OS.GetCmdlineUserArgs().Contains("--review-release")&&!OS.GetCmdlineUserArgs().Contains("--profile-workflow")&&!OS.GetCmdlineUserArgs().Contains("--selected-transfer")&&!OS.GetCmdlineUserArgs().Contains("--portable-profiles")){
                // Historical regression fixtures are not user-facing installed presets.
                var fixtures=(ConfigurationProfiles)AccessTools.Field(typeof(ModularRuntime),"_profiles").GetValue(null)!;
                fixtures.EnsureBuiltIn("builtin-fool-0113","测试·愚者0113",ModularRuntime.DefaultsFor("0.113"));
                fixtures.EnsureBuiltIn("builtin-fool-0114","测试·愚者0114",ModularRuntime.Defaults);
                fixtures.EnsureBuiltIn("builtin-all-0114","测试·角色0114",ModularRuntime.AllDefaults);
                BuiltIn099Profiles.Install(fixtures);
                ModularRuntime.SelectProfile("builtin-fool-0113");
            }
            var loc=(LocManager)RuntimeHelpers.GetUninitializedObject(typeof(LocManager));
            AccessTools.Field(typeof(LocManager),"_tables").SetValue(loc,LoadNativeTables());
            AccessTools.Property(typeof(LocManager),"CultureInfo").SetValue(loc,CultureInfo.GetCultureInfo("zh-CN"));
            AccessTools.Property(typeof(LocManager),"Language").SetValue(loc,"zhs");
            AccessTools.Method(typeof(LocManager),"LoadLocFormatters").Invoke(loc,null);
            AccessTools.Property(typeof(LocManager),"Instance").SetValue(null,loc);
#if SIGNATURELIB_TEST
            if(OS.GetCmdlineUserArgs().Contains("--signature")){SignatureLibSmoke.Run(this);GetTree().Quit();return;}
#endif
            if(OS.GetCmdlineUserArgs().Contains("--card-descriptions")){await CardDescriptionSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--version-115")){await Version115Smoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--module-glow")){await ModuleGlowSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--protected-specials")){ProtectedSpecialSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--jack-of-all-trades")){await JackOfAllTradesSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--sadness-tag")){await SadnessTagSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--blade-tag")){await BladeTagSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--soul-tag")){await SoulTagSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--split-actions")){await SplitActionSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--card-action-review")){await CardActionReviewSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--module-fixes")){await ModuleFixSmoke.Run();ModuleReviewExport.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--module-review")){ModuleReviewExport.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--approved-wording")){ApprovedWordingSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--card-resources")){await CardResourceSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--workbench")){await WorkbenchSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--card-visuals")){await CardVisualSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--extensions")){await ExtensionSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--extensions-missing")){ExtensionSmoke.CheckMissing();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--review-release")){await ReviewReleaseSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--special099-roster")){await RoleCombatSmoke.Run("builtin-all-complete-0099",["Ironclad","Silent","Regent","Necrobinder","Defect","Token","Colorless"]);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--hostload")){await HostLoadSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--history-export")){System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../reference/history-extras-0.114-default.json"),ConfigurationJson.Write(new BetterCards.Core.CardConfiguration{Cards=HistoricalExtras.Definitions.ToList()}));GD.Print("PASS: historical native extras export");GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--pool-compat")){await PoolCompatibilitySmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--legacy-text")){await LegacyTextSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--profile-workflow")){await ProfileWorkflowSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--selected-transfer")){await SelectedCardTransferSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--card-art")){await CardArtSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--portable-profiles")){PortableProfilesSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--local-multiplayer-art")){await LocalMultiplayerArtSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--fightme-fix")){await FightMeFixSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--history")){await HistorySmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--history-extras")){await HistoryExtraSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--history-ui")){await HistoryUiSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--history-roster")){foreach(var(id,_)in HistoricalProfiles.Read())await RoleCombatSmoke.Run(id,["Ironclad","Silent","Regent","Necrobinder","Defect","Token","Colorless","Event"]);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--special099-editing")){await SpecialEditingSmoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--special099-full")){await SpecialFullSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--special099")){await Special099Smoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--special099-export")){Special099Export.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--gameplay099")){await Gameplay099Smoke.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--gameplay099-full")){await RoleCombatSmoke.Run("builtin-all-colorless-0099-gameplay",["Ironclad","Silent","Regent","Necrobinder","Defect","Token","Colorless"]);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--colorless099")){await Colorless099Smoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--colorless099-full")){await RoleCombatSmoke.Run("builtin-all-colorless-0099",["Colorless"]);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--colorless-export")){System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../reference/colorless-0.114-default.json"),ConfigurationJson.Write(ModularRuntime.ColorlessDefaults));GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--roles099-full")){await RoleCombatSmoke.Run("builtin-all-0099");GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--roles099-regression")){await RoleMechanismSmoke.Run();await Silent099Smoke.Run(this);WordingSmoke.Run();await ProfileTransferSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--roles099")){await Roles099Smoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--wording-export")){WordingExport.Run();GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--wording")){WordingSmoke.Run();WordingExport.Run();await Silent099Smoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--profile-transfer")){await ProfileTransferSmoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--silent099")){await Silent099Smoke.Run(this);GetTree().Quit();return;}
            if(OS.GetCmdlineUserArgs().Contains("--flexible")){await FlexibleSmoke.Run(this);await Silent099Smoke.Run(this);GetTree().Quit();return;}
            foreach(var canonical in ModularRuntime.Cards){
                var card=(FoolPrototypeCard)canonical.ToMutable();
                foreach(var level in new[]{0,1}){
                    if(level>0){if(!card.IsUpgradable)continue;card.UpgradeInternal(true);}
                    var text=card.Description;card.DynamicVars.AddTo(text);var formatted=text.GetFormattedText();
                    Check(!formatted.Contains("{effect")&&!formatted.Contains("9000000"),"Unformatted description: "+card.Id);
                    Check(card.Title.Length>0,"Missing title");
                    var full=card.GetDescriptionForPile(PileType.None);Check(!string.IsNullOrWhiteSpace(full)&&!full.Contains("9000000"),"Native keyword/card description failed");
                    _=card.HoverTips.ToArray();
                }
            }
            foreach(var card in ModularRuntime.Cards){Check(ResourceLoader.Exists(card.PortraitPath),"Missing safe art: "+card.Id);Check(card.TitleLocString.GetFormattedText()==card.Definition.Name,"Missing localized title");}
            foreach(var spec in FoolPrototypeCatalog.Modules.Registry.All){var sample=new EffectDefinition{InstanceId="preview",Template=spec.Id,Target=spec.Targets.First(),Timing=spec.Timing,Numbers=spec.Parameters.ToDictionary(p=>p.Name,p=>new LevelNumber(Math.Max(1,p.Minimum)))};Check(!string.IsNullOrWhiteSpace(spec.Describe(sample,0)),"Empty module preview: "+spec.Id);}
            await RoleMechanismSmoke.Run();
            ModularRuntime.SelectProfile("builtin-fool-0113");
            await CombatSmoke.Run();
            await Combat114Smoke.Run();
            await RoleCombatSmoke.Run();
            ModularRuntime.SelectProfile("builtin-fool-0113");
            var parent=new Control();AddChild(parent);parent.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            ModularEditorOverlay.Open(parent);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            var overlay=parent.GetNode<Control>("BetterCardsModuleEditor");Check(overlay.GetChildCount()>0,"Editor did not build in Godot");
            var list=(ItemList)AccessTools.Field(typeof(ModularEditorOverlay),"_cards").GetValue(overlay)!;
            GD.Print("EDITOR: visiting legacy profile");
            Check(list.ItemCount==93,"Editor did not show all cards");
            for(var i=0;i<93;i++){AccessTools.Method(typeof(ModularEditorOverlay),"Select").Invoke(overlay,[(long)i]);if(i%8==0)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
            AccessTools.Method(typeof(ModularEditorOverlay),"Preview").Invoke(overlay,null);
            AccessTools.Method(typeof(ModularEditorOverlay),"Save").Invoke(overlay,null);
            Check(System.IO.File.Exists(ModularRuntime.ProfilesPath),"Editor save did not produce config");
            var saved=new ConfigurationProfiles(ModularRuntime.ProfilesPath,ModularRuntime.Defaults,ModularRuntime.ValidateComplete).Selected.Configuration;
            Check(saved.Cards.Count==93,"Editor lost card definitions");
            var status=(Label)AccessTools.Field(typeof(ModularEditorOverlay),"_status").GetValue(overlay)!;
            Check(status.Text.Contains("已保存"),"Editor save failed: "+status.Text);
            var originalProfile=ModularRuntime.Profiles.SelectedId;
            ModularProfilesOverlay.Open(parent);
            var profiles=parent.GetNode<ModularProfilesOverlay>("BetterCardsProfiles");
            var profileList=(ItemList)AccessTools.Field(typeof(ModularProfilesOverlay),"_profiles").GetValue(profiles)!;
            var profileName=(LineEdit)AccessTools.Field(typeof(ModularProfilesOverlay),"_name").GetValue(profiles)!;
            var description=(TextEdit)AccessTools.Field(typeof(ModularProfilesOverlay),"_description").GetValue(profiles)!;
            var profileStatus=(Label)AccessTools.Field(typeof(ModularProfilesOverlay),"_status").GetValue(profiles)!;
            void ChooseProfile(string id){for(var i=0;i<profileList.ItemCount;i++)if(profileList.GetItemMetadata(i).AsString()==id){profileList.Select(i);AccessTools.Method(typeof(ModularProfilesOverlay),"Choose").Invoke(profiles,[(long)i]);return;}throw new Exception("Profile not found");}
            Check(profiles.GetParent()==parent&&profiles.ZIndex>overlay.ZIndex,"Profile manager is not a separate screen");
            description.Text="用于愚者 0.113 的测试方案。\n保留基础数值，用于比较新旧版机制。";
            AccessTools.Method(typeof(ModularProfilesOverlay),"SaveDetails").Invoke(profiles,null);
            Check(ModularRuntime.Profiles.Profiles.Single(p=>p.Id==originalProfile).Description==description.Text,"Description was not saved");
            var beforeCopy=ModularRuntime.Profiles.Profiles.Select(p=>p.Id).ToHashSet();
            AccessTools.Method(typeof(ModularProfilesOverlay),"Duplicate").Invoke(profiles,null);
            var createdProfile=ModularRuntime.Profiles.Profiles.Single(p=>!beforeCopy.Contains(p.Id)).Id;
            Check(ModularRuntime.Profiles.SelectedId==originalProfile,"Copy silently loaded another profile");
            Check(ModularRuntime.Profiles.Profiles.Single(p=>p.Id==createdProfile).Description==description.Text,"Copy lost description");
            profileName.Text="引擎测试方案";AccessTools.Method(typeof(ModularProfilesOverlay),"SaveDetails").Invoke(profiles,null);
            AccessTools.Method(typeof(ModularProfilesOverlay),"LoadSelected").Invoke(profiles,null);
            Check(ModularRuntime.Profiles.SelectedId==createdProfile&&list.ItemCount==93,"Separate loader failed to refresh editor");
            ModularRuntime.Start("ui-lock");var fingerprint=ModularRuntime.Active!.Fingerprint;
            description.Text="局内记录说明，规则保持不变。";AccessTools.Method(typeof(ModularProfilesOverlay),"SaveDetails").Invoke(profiles,null);
            Check(ModularRuntime.Active.Fingerprint==fingerprint,"Description changed active rules");
            ChooseProfile(originalProfile);AccessTools.Method(typeof(ModularProfilesOverlay),"LoadSelected").Invoke(profiles,null);
            Check(ModularRuntime.Profiles.SelectedId==createdProfile&&profileStatus.Text.Contains("返回主菜单"),"Separate loader allowed in-run switch");
            ModularRuntime.End();AccessTools.Method(typeof(ModularProfilesOverlay),"LoadSelected").Invoke(profiles,null);
            ModularRuntime.DeleteProfile(createdProfile);AccessTools.Method(typeof(ModularProfilesOverlay),"Refresh").Invoke(profiles,[originalProfile]);
            ModularRuntime.Start("ui-mismatch");var mismatchSave=new MegaCrit.Sts2.Core.Saves.SerializableRun();
            ModularRuntime.AttachSnapshot(mismatchSave);ModularRuntime.End();
            Check(!ProfileMismatchDialog.Allow(profiles,mismatchSave),"Mismatch UI accepted incompatible save");
            var dialog=profiles.GetChildren().OfType<AcceptDialog>().Single();
            Check(dialog.Visible&&dialog.Title.Contains("配置不匹配"),"Mismatch reason was not displayed");dialog.QueueFree();
            ChooseProfile("builtin-fool-0114");AccessTools.Method(typeof(ModularProfilesOverlay),"LoadSelected").Invoke(profiles,null);
            description.Text="按 0.114 原版效果还原的愚者全套模块化方案。\n\n包含 94 张牌，全部解除进度解锁限制。\n可复制此方案，再记录自己的修改方向与玩法。";
            AccessTools.Method(typeof(ModularProfilesOverlay),"SaveDetails").Invoke(profiles,null);
            Check(new ConfigurationProfiles(ModularRuntime.ProfilesPath,ModularRuntime.Defaults,ModularRuntime.ValidateComplete).Selected.Description==description.Text,"Description was not persistent");
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            if(!DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase)){
                Check(description.Size.Y>GetViewport().GetVisibleRect().Size.Y*.3f&&profileList.Size.Y>GetViewport().GetVisibleRect().Size.Y*.4f,"Description or profile list collapsed");
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                GetViewport().GetTexture().GetImage().SavePng(ProjectSettings.GlobalizePath("user://profiles.png"));
            }
            description.Text+="\n返回自动保存检查。";AccessTools.Method(typeof(ModularProfilesOverlay),"Close").Invoke(profiles,null);
            Check(ModularRuntime.Profiles.Profiles.Single(p=>p.Id=="builtin-fool-0114").Description.EndsWith("返回自动保存检查。"),"Close lost edited description");
            Check(list.ItemCount==94&&ModularRuntime.Draft.RuleVersion=="0.114","Editor version switch did not load 94 cards");
            for(var i=0;i<94;i++){AccessTools.Method(typeof(ModularEditorOverlay),"Select").Invoke(overlay,[(long)i]);AccessTools.Method(typeof(ModularEditorOverlay),"Preview").Invoke(overlay,null);Check(!((Button)AccessTools.Field(typeof(ModularEditorOverlay),"_issue").GetValue(overlay)!).Visible,"0.114 editor preview failed");if(i%8==0)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
            AccessTools.Method(typeof(ModularEditorOverlay),"Save").Invoke(overlay,null);
            Check(status.Text.Contains("已保存")&&ModularRuntime.Draft.Cards.Count==94,"0.114 editor did not save full catalog");
            var scope=(Label)AccessTools.Field(typeof(ModularEditorOverlay),"_scope").GetValue(overlay)!;
            Check(scope.Text.Contains("0.114")&&scope.Text.Contains("94")&&scope.Text.Contains("全部解锁"),"Editor retained old version/count caption");
            ModularRuntime.SelectProfile("builtin-all-0114");
            AccessTools.Method(typeof(ModularEditorOverlay),"ReloadProfile").Invoke(overlay,null);
            var fullBefore=RunConfiguration.Start("ui",ModularRuntime.Draft,FoolPrototypeCatalog.Modules.Registry).Fingerprint;
            Check(list.ItemCount==554,"Full roster editor omitted cards");
            for(var i=0;i<554;i++){AccessTools.Method(typeof(ModularEditorOverlay),"Select").Invoke(overlay,[(long)i]);AccessTools.Method(typeof(ModularEditorOverlay),"Preview").Invoke(overlay,null);Check(!((Button)AccessTools.Field(typeof(ModularEditorOverlay),"_issue").GetValue(overlay)!).Visible,"Full roster preview failed at "+i+": "+status.Text);if(i%8==0)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);if(i%64==0)GD.Print("EDITOR VISIT: "+i+" / 554");}
            AccessTools.Method(typeof(ModularEditorOverlay),"Save").Invoke(overlay,null);
            Check(status.Text.Contains("已保存"),"Full roster editor save failed: "+status.Text);
            Check(RunConfiguration.Start("ui",ModularRuntime.Draft,FoolPrototypeCatalog.Modules.Registry).Fingerprint==fullBefore,"Editor changed default numbers merely by visiting cards");
            var filter=(OptionButton)AccessTools.Field(typeof(ModularEditorOverlay),"_poolFilter").GetValue(overlay)!;
            filter.Select(2);filter.EmitSignal(OptionButton.SignalName.ItemSelected,2L);Check(list.ItemCount==90,"Ironclad pool filter failed");
            filter.Select(0);filter.EmitSignal(OptionButton.SignalName.ItemSelected,0L);Check(list.ItemCount==554,"All-pools filter failed");
            status.Text="0.114 全角色 554 张模块化牌 · 全部解锁 · 默认原版规则";
            list.Select(0);AccessTools.Method(typeof(ModularEditorOverlay),"Select").Invoke(overlay,[0L]);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            if(!DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase))Check(overlay.Size.X>=GetViewport().GetVisibleRect().Size.X*.9f && overlay.Size.Y>=GetViewport().GetVisibleRect().Size.Y*.9f,"Editor does not fill viewport");
            if(!DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase))Check(list.Size.Y>=GetViewport().GetVisibleRect().Size.Y*.4f,"Card list is collapsed");
            if(!DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase)){
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                GetViewport().GetTexture().GetImage().SavePng(ProjectSettings.GlobalizePath("user://editor.png"));
            }
            GD.Print($"PASS: {_checks} real Godot checks; both Fool profiles and all 554 role cards visited, previewed and saved; pool filter and unchanged configuration fingerprint checked.");
            parent.QueueFree();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            GC.Collect();GC.WaitForPendingFinalizers();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            GetTree().Quit();
        }catch(Exception ex){GD.PrintErr(ex);GetTree().Quit(1);}
    }
}

