using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;

static class ProfileTransferSmoke
{
    internal static async Task Run(Node root)
    {
        var count=0;void Check(bool value,string reason){if(!value)throw new Exception("Transfer UI: "+reason);count++;}
        T Field<T>(object target,string name)=>(T)AccessTools.Field(target.GetType(),name).GetValue(target)!;
        var parent=new Control();root.AddChild(parent);parent.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        ModularRuntime.SelectProfile("builtin-all-0114");var original=ModularRuntime.Profiles;var originalJson=ConfigurationJson.Write(original);var selected=original.SelectedId;var metadata=original.Profiles.Single(p=>p.Id==selected);
        ModularEditorOverlay.Open(parent);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var editor=parent.GetNode<ModularEditorOverlay>("BetterCardsModuleEditor");
        var cardName=Field<LineEdit>(editor,"_name");cardName.Text="尚未保存的卡牌修改";
        var path=ProjectSettings.GlobalizePath("user://transfer.json");editor.ExportProfileFile(path);
        var document=ConfigurationJson.Read<ConfigurationProfileDocument>(System.IO.File.ReadAllText(path));
        Check(document.Name==metadata.Name&&document.Description==metadata.Description,"Editor export omitted metadata");
        Check(document.Configuration.Cards.Any(c=>c.Name==cardName.Text),"Editor export omitted unsaved rules");
        Check(ConfigurationJson.Write(ModularRuntime.Profiles)==originalJson,"Export wrote current profile");
        var draft=ConfigurationJson.Write(Field<CardConfiguration>(editor,"_draft"));
        cardName.Text="导入期间保留的未保存输入";editor.ImportProfileFile(path);
        Check(cardName.Text=="导入期间保留的未保存输入"&&ConfigurationJson.Write(Field<CardConfiguration>(editor,"_draft"))==draft,"Import touched editor inputs/draft");
        Check(ModularRuntime.Profiles.SelectedId==selected&&ModularRuntime.Profiles.Profiles.Count==original.Profiles.Count+1,"Editor import loaded or failed to create");
        Check(ConfigurationJson.Write(ModularRuntime.Profiles.Profiles.Single(p=>p.Id==selected))==ConfigurationJson.Write(metadata),"Editor import overwrote existing profile");
        ModularProfilesOverlay.Open(parent);var profiles=parent.GetNode<ModularProfilesOverlay>("BetterCardsProfiles");
        var name=Field<LineEdit>(profiles,"_name");var description=Field<TextEdit>(profiles,"_description");var list=Field<ItemList>(profiles,"_profiles");
        name.Text="待导出的方案名";description.Text="多行说明\n包含未保存的编辑。";
        profiles.ImportProfileFile(path);
        Check(name.Text=="待导出的方案名"&&description.Text=="多行说明\n包含未保存的编辑。","Manager import discarded pending metadata");
        Check(Field<string>(profiles,"_selected")==selected&&list.ItemCount==original.Profiles.Count+2,"Manager import selected new profile or list stale");
        profiles.ExportProfileFile(path);document=ConfigurationJson.Read<ConfigurationProfileDocument>(System.IO.File.ReadAllText(path));
        Check(document.Name==name.Text&&document.Description==description.Text&&document.Configuration.Cards.Any(c=>c.Name==cardName.Text),"Manager export omitted pending metadata/card edits");
        Check(ConfigurationJson.Write(ModularRuntime.Profiles.Profiles.Single(p=>p.Id==selected))==ConfigurationJson.Write(metadata),"Manager file operation saved current edits");
        ModularRuntime.Start("transfer-ui-lock");var fingerprint=ModularRuntime.Active!.Fingerprint;
        profiles.ImportProfileFile(path);Check(ModularRuntime.Active.Fingerprint==fingerprint&&ModularRuntime.Profiles.SelectedId==selected,"Import changed active run");ModularRuntime.End();
        name.Text=metadata.Name;description.Text=metadata.Description;
        for(var i=0;i<list.ItemCount;i++)if(list.GetItemMetadata(i).AsString()=="builtin-fool-0113"){list.Select(i);AccessTools.Method(typeof(ModularProfilesOverlay),"Choose").Invoke(profiles,[(long)i]);break;}
        profiles.ExportProfileFile(path);document=ConfigurationJson.Read<ConfigurationProfileDocument>(System.IO.File.ReadAllText(path));
        Check(document.Configuration.Cards.Count==93&&document.Name==ModularRuntime.Profiles.Profiles.Single(p=>p.Id=="builtin-fool-0113").Name,"Export used loaded profile instead of selected profile");
        var stable=ConfigurationJson.Write(ModularRuntime.Profiles);System.IO.File.WriteAllText(path,"{}");var failed=false;
        try{profiles.ImportProfileFile(path);}catch(System.IO.InvalidDataException){failed=true;}
        Check(failed&&ConfigurationJson.Write(ModularRuntime.Profiles)==stable,"Invalid import mutated library");
        await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        if(!DisplayServer.GetName().Equals("headless",StringComparison.OrdinalIgnoreCase)){
            await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            root.GetViewport().GetTexture().GetImage().SavePng(ProjectSettings.GlobalizePath("user://profiles.png"));
        }
        parent.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        foreach(var added in ModularRuntime.Profiles.Profiles.Where(p=>original.Profiles.All(o=>o.Id!=p.Id)))ModularRuntime.DeleteProfile(added.Id);
        GC.Collect();GC.WaitForPendingFinalizers();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        GD.Print($"PASS: {count} real Godot checks for profile transfer, unsaved inputs, selected-profile export, import isolation and active-run protection.");
    }
}
