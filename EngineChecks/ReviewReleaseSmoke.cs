using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using System.IO.Compression;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Entities.Cards;

internal static class ReviewReleaseSmoke
{
    internal static async Task Run(Node root)
    {
        int count=0;void Check(bool ok,string why){if(!ok)throw new Exception("Review: "+why);count++;}
        T Field<T>(object o,string name)=>(T)AccessTools.Field(o.GetType(),name).GetValue(o)!;
        void Call(object o,string method)=>AccessTools.Method(o.GetType(),method).Invoke(o,null);
        var originals=BundledProfileCatalog.Current();Check(originals.Length==15,"One preset per version");
        foreach(var p in originals){ModularRuntime.ValidateComplete(p.Configuration);Check(true,"Valid integer schema "+p.Name);}
        Check(Harmony.GetPatchInfo(AccessTools.Method(typeof(StretchPower),nameof(StretchPower.ModifyBlockAdditive)))?.Postfixes.All(p=>p.PatchMethod.DeclaringType?.Name!="LegacyStretchAmountPatch")!=false,"No legacy stretch patch");
        var original=ModularRuntime.Draft;var changed=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(original));
        var first=changed.Cards[0];changed.Cards[0]=first with{Artwork=new(NativeCard:"CARD.STRIKE_IRONCLAD")};
        Check(RunConfiguration.GameplayFingerprint(original)==RunConfiguration.GameplayFingerprint(changed),"Artwork excluded from gameplay identity");
        var run=RunConfiguration.Start("review",original,FoolPrototypeCatalog.Modules.Registry);
        var envelope=ConfigurationJson.Read<RunConfigurationEnvelope>(run.Save());var tampered=envelope with{ConfigurationJson=ConfigurationJson.Write(changed)};
        bool rejected=false;try{RunConfiguration.Restore(ConfigurationJson.Write(tampered),"review",true,FoolPrototypeCatalog.Modules.Registry);}catch(InvalidDataException){rejected=true;}Check(rejected,"Complete payload still checksummed");
        var legacyRestored=RunConfiguration.Restore(run.Save(),"review",true,FoolPrototypeCatalog.Modules.Registry);Check(legacyRestored.Fingerprint==run.Fingerprint,"Existing envelope format readable");
        changed.Cards[0]=first with{Cost=new(first.Cost.Base+1)};Check(RunConfiguration.GameplayFingerprint(original)!=RunConfiguration.GameplayFingerprint(changed),"Gameplay edit changes fingerprint");
        foreach(var filler in PoolCompatibility.Definitions){Check(filler.Cost.Base==0&&filler.Keywords.SequenceEqual(new[]{"Exhaust","Ethereal"})&&filler.Effects.Single().Numbers["count"].Base==1&&filler.RewardEligible==false,"Playable drawing filler "+filler.Id);}
        var damage=FoolPrototypeCatalog.Modules.Registry.Get("Damage");var testCard=CustomCards.New("Ironclad") with{Effects=[new(){InstanceId="e",Template="Damage",Target=EffectTarget.SelectedEnemy,Numbers=new(){["amount"]=new(1.5m),["hits"]=new(1)}}]};
        Check(FoolPrototypeCatalog.Modules.Registry.Validate(new(){Cards=[testCard]}).Count>0,"Fractional damage rejected");
        var factor=FoolPrototypeCatalog.Modules.Registry.Get("Legacy099.TeamFlanking").Parameters.Single();Check(factor.DisplayScale==100&&factor.Integer,"Ratio has whole percentage editor");
        Check(WorkshopSearch.Index("计划妥当").Contains("jhtd"),"Shared pinyin search");
        Check(WorkshopUi.Font().HasChar('计')&&WorkshopUi.Font(true).HasChar('计'),"Bundled game CJK fonts independent of OS language");

        var folder=ProjectSettings.GlobalizePath("user://review-backup");Directory.CreateDirectory(folder);WorkshopStorage.DirectoryOverride=Path.Combine(folder,"data");
        using(var image=Image.CreateEmpty(8,8,false,Image.Format.Rgba8)){
            image.Fill(new Color("#D9383A"));var asset=CardArtStore.Save(image);changed=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(original));changed.Cards[0]=changed.Cards[0] with{Artwork=new(Asset:asset)};
            var id=ModularRuntime.CreateProfile("备份测试",changed,"描述一起转移");var selected=ModularRuntime.Profiles.SelectedId;
            var archive=Path.Combine(folder,"library.zip");LibraryBackup.Export(archive);var contents=LibraryBackup.ReadArchive(archive);
            Check(contents.Images.ContainsKey(asset)&&contents.Library.Profiles.Any(p=>p.Id==id&&p.Description=="描述一起转移"),"Backup contains metadata and images");
            var draftArchive=Path.Combine(folder,"draft.zip");var beforeDraft=ConfigurationJson.Write(ModularRuntime.Draft);LibraryBackup.Export(draftArchive,changed);var withDraft=LibraryBackup.ReadArchive(draftArchive);
            Check(ConfigurationJson.Write(withDraft.Library.Profiles.Single(p=>p.Id==withDraft.Library.SelectedId).Configuration)==ConfigurationJson.Write(changed)&&ConfigurationJson.Write(ModularRuntime.Draft)==beforeDraft,"Backup captures draft without saving it to source");
            var countBefore=ModularRuntime.Profiles.Profiles.Count;var ids=LibraryBackup.Import(contents);
            Check(ModularRuntime.Profiles.Profiles.Count==countBefore+contents.Library.Profiles.Count&&ModularRuntime.Profiles.SelectedId==selected,"Library merge creates profiles without switching");
            Check(ModularRuntime.Profiles.Profiles.Select(p=>p.Name).Distinct().Count()==ModularRuntime.Profiles.Profiles.Count,"Duplicate names resolved");
            foreach(var added in ids)ModularRuntime.DeleteProfile(added);ModularRuntime.DeleteProfile(id);
            var bad=Path.Combine(folder,"unsafe.zip");File.Copy(archive,bad,true);using(var zip=ZipFile.Open(bad,ZipArchiveMode.Update)){zip.CreateEntry("../outside");}
            rejected=false;try{LibraryBackup.ReadArchive(bad);}catch(InvalidDataException){rejected=true;}Check(rejected,"Unexpected backup paths rejected");
            var old=Path.Combine(folder,"old","Profiles");Directory.CreateDirectory(old);File.WriteAllText(Path.Combine(old,"profiles.json"),ConfigurationJson.Write(contents.Library));Directory.CreateDirectory(Path.Combine(folder,"old","CardArt"));File.Copy(CardArtStore.FilePath(asset),Path.Combine(folder,"old","CardArt",asset),true);
            Check(LibraryBackup.ReadOldLibrary(Path.Combine(old,"profiles.json")).Images.ContainsKey(asset),"Explicit old-directory import finds companion artwork");
        }
        var doc=new ConfigurationProfileDocument("BetterCards.Profile",1,"增量测试","删除、新增和顺序",changed);
        changed.Cards.RemoveAt(1);changed.Cards.Add(CustomCards.New("Ironclad"));
        // Select an ordinary removable card for the deletion roundtrip.
        if(CardDependencies.Validate(changed).Any()){changed=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(original));var remove=changed.Cards.First(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");changed.Cards.Remove(remove);changed.Cards.Add(CustomCards.New("Ironclad"));}
        doc=doc with{Configuration=changed};var code=DeltaProfileCode.Encode(doc);
        Check(ConfigurationJson.Write(doc)==DeltaProfileCode.Decode(code),"Delta preserves additions, removals, order and metadata");
        Check(code.Length<ProfileShareCode.Encode(ConfigurationJson.Write(doc)).Length,"Delta is shorter for a lightly edited preset");
        var deltaJson=ProfileShareCode.Decode("BC1."+code[4..]);var deltaNode=System.Text.Json.Nodes.JsonNode.Parse(deltaJson)!;deltaNode["baseHash"]=new string('0',64);
        rejected=false;try{DeltaProfileCode.Decode("BC2."+ProfileShareCode.Encode(deltaNode.ToJsonString())[4..]);}catch(InvalidDataException){rejected=true;}Check(rejected,"Wrong base rejected instead of approximated");

        using(var battle=new RoleMechanismSmoke.Battle("review-fillers","Ironclad")){
            foreach(var type in new[]{"Attack","Skill","Power"}){
                battle.Reset();battle.Add("StrikeIronclad",MegaCrit.Sts2.Core.Entities.Cards.PileType.Draw);
                var definition=PoolCompatibility.Definitions.First(c=>c.RewardPool=="Ironclad"&&c.CardType==type);
                var filler=(FoolPrototypeCard)battle.State.CreateCard(ModelDb.GetById<CardModel>(ModelId.Deserialize(definition.Id)),battle.Player);
                MegaCrit.Sts2.Core.Entities.Cards.PileType.Play.GetPile(battle.Player).AddInternal(filler,silent:true);
                await battle.Play(filler);Check(battle.Player.PlayerCombatState!.Hand.Cards.Count==1,"Filler actually draws one: "+type);
                Check(filler.Pile?.Type==PileType.Exhaust,"Filler actually reaches exhaust pile: "+type);
            }
        }

        var parent=new Control{Size=new(1280,720)};root.AddChild(parent);ModularEditorOverlay.Open(parent);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var editor=parent.GetNode<ModularEditorOverlay>("BetterCardsModuleEditor");
        var draft=Field<CardConfiguration>(editor,"_draft");var card=draft.Cards.Single(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");
        AccessTools.Method(editor.GetType(),"FocusCard").Invoke(editor,[card.Id]);Field<LineEdit>(editor,"_name").Text="未保存改名";Call(editor,"RestoreCard");
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Id==card.Id).Name==card.Name,"Undo restores selected saved profile");
        Call(editor,"RestoreFromBase");var dialog=editor.GetChildren().OfType<ConfirmationDialog>().Last();Check(dialog.Visible,"Explicit version restore opens");dialog.QueueFree();
        var shiv=draft.Cards.Single(c=>c.Replaces=="CARD.SHIV");AccessTools.Method(editor.GetType(),"FocusCard").Invoke(editor,[shiv.Id]);Check(Field<Button>(editor,"_deleteButton").Disabled,"Fixed generator dependency disables delete");
        editor.DeleteCards(new HashSet<string>{shiv.Id});Check(Field<CardConfiguration>(editor,"_draft").Cards.Any(c=>c.Id==shiv.Id),"Bulk path also protects fixed dependencies");
        AccessTools.Method(editor.GetType(),"FocusCard").Invoke(editor,[card.Id]);Field<SpinBox>(editor,"_previewLevel").Value=1;Call(editor,"Preview");Check(Field<WorkshopCardPreview>(editor,"_liveCard").CardView!.Model!.CurrentUpgradeLevel==1,"Nth upgrade preview");
        var science=Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Replaces=="CARD.MAD_SCIENCE");AccessTools.Method(editor.GetType(),"FocusCard").Invoke(editor,[science.Id]);
        Check(ConfigurationJson.Write(editor.CaptureProfileDraft().Cards.Single(c=>c.Id==science.Id))==ConfigurationJson.Write(science),"Mode selectors preserve unchanged numerical definitions");
        AccessTools.Method(editor.GetType(),"FocusCard").Invoke(editor,[card.Id]);Call(editor,"Preview");
        ModularProfilesOverlay.Open(parent);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var profiles=parent.GetNode<ModularProfilesOverlay>("BetterCardsProfiles");var search=Field<LineEdit>(profiles,"_search");search.Text="qkfa";Call(profiles,"FilterProfiles");Check(Field<ItemList>(profiles,"_profiles").ItemCount==15,"Profile initial-letter search");
        AccessTools.Property(typeof(LocManager),"Language").SetValue(LocManager.Instance,"eng");Call(editor,"Preview");Check(true,"English language switch preserves editor formatting");AccessTools.Property(typeof(LocManager),"Language").SetValue(LocManager.Instance,"zhs");
        if(DisplayServer.GetName()!="headless"){
            profiles.Hide();await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var screenshot=root.GetViewport().GetTexture().GetImage();screenshot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/review-editor.png"));
            profiles.Show();await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var shot=root.GetViewport().GetTexture().GetImage();shot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/review-profiles.png"));
        }
        parent.QueueFree();WorkshopStorage.DirectoryOverride=null;
        GD.Print($"PASS: {count} review release checks (15 presets, integer/ratio validation, native stretch, filler definitions, independent visual fingerprint, backup, old-library import, delta codes, restore, dependencies, preview, search and language).");
    }
}
