using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;

static class ProfileWorkflowSmoke
{
    internal static async Task Run(Node root)
    {
        int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Profile workflow: "+why);checks++;}
        T Field<T>(object instance,string field)=>(T)AccessTools.Field(instance.GetType(),field).GetValue(instance)!;
        void Call(object instance,string method)=>AccessTools.Method(instance.GetType(),method).Invoke(instance,null);
        var defaults=BundledProfileCatalog.Current();
        Check(defaults.Length==15&&defaults.Select(p=>p.Name).Distinct().Count()==15,"One preset per available version");
        Check(ModularRuntime.Profiles.Profiles.Count==15&&ModularRuntime.Profiles.SelectedId=="builtin-history-114","Clean install defaults");
        Check(defaults.All(p=>p.Description.Length<120&&!p.Description.Contains("github")),"Concise product descriptions");
        var v99=defaults.Single(p=>p.Id=="builtin-all-complete-0099").Configuration;
        var v113=defaults.Single(p=>p.Id=="builtin-history-113").Configuration;
        var mixed=ProfileComposition.Compose(v113,v99,new HashSet<string>{"Silent"});
        string Section(CardConfiguration c,string role)=>ConfigurationJson.Write(c.Cards.Where(d=>ProfileComposition.Section(d)==role).OrderBy(d=>d.Id).ToList());
        Check(Section(mixed,"Silent")==Section(v99,"Silent"),"Complete 0.99 Silent with custom Follow Through");
        Check(Section(mixed,"Fool")==Section(v113,"Fool")&&mixed.RuleVersion=="0.113","0.113 Fool and compatibility retained");
        Check(ConfigurationJson.Write(mixed.Cards.Single(c=>c.Replaces=="CARD.SHIV"))==ConfigurationJson.Write(v99.Cards.Single(c=>c.Replaces=="CARD.SHIV")),"Shiv copied with Silent");
        foreach(var role in ProfileComposition.Sections.Where(s=>s!="Silent"))Check(Section(mixed,role)==Section(v113,role),"Unselected section unchanged "+role);
        var reverse=ProfileComposition.Compose(v99,v113,new HashSet<string>{"Fool"});
        Check(reverse.RuleVersion=="0.113"&&Section(reverse,"Fool")==Section(v113,"Fool")&&Section(reverse,"Silent")==Section(v99,"Silent"),"Fool copy carries emotions and rule version");
        var partialBase=ModularRuntime.DefaultsFor("0.113");
        var partial=ProfileComposition.Compose(partialBase,v99,new HashSet<string>{"Silent"});
        Check(partial.Scope=="AllCards"&&Section(partial,"Silent")==Section(v99,"Silent")&&Section(partial,"Fool")==Section(partialBase,"Fool"),"Partial baseline expanded without reviving removed Fool cards");
        var before=ConfigurationJson.Write(v99);mixed.Cards.First(c=>ProfileComposition.Section(c)=="Silent").Effects.Clear();
        Check(ConfigurationJson.Write(v99)==before,"Composition does not alias source");

        // Simulate an installed library with retired defaults, revision copies and user edits.
        var dir=System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("TEMP")!,"catalog-test");System.IO.Directory.CreateDirectory(dir);
        var path=System.IO.Path.Combine(dir,"profiles.json");if(System.IO.File.Exists(path))System.IO.File.Delete(path);
        var store=new ConfigurationProfiles(path,ModularRuntime.Defaults,ModularRuntime.ValidateComplete);
        foreach(var (id,doc) in BuiltIn099Profiles.Read())store.EnsureBuiltIn(id,doc.Name,doc.Configuration,doc.Description);
        foreach(var p in defaults.Where(p=>p.Id.StartsWith("builtin-history-")))store.EnsureBuiltIn(p.Id,p.Name,p.Configuration,"开发记录：测试");
        store.EnsureBuiltIn("builtin-history-113-fightme-fix","0.113 修正版",v113);
        var custom=store.Create("我的方案",v99,"自己的描述");
        store.Select("builtin-history-113");var edited=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(v113));edited.Cards[0]=edited.Cards[0] with{Name="我的卡牌修改"};store.Save(edited);
        BundledProfileCatalog.Install(store);
        Check(store.Read().Profiles.Count==17,"Retired defaults pruned and edited preset preserved");
        Check(ConfigurationJson.Write(store.Selected.Configuration)==ConfigurationJson.Write(edited)&&store.Selected.Id.StartsWith("preserved-"),"Selected edited rules survive migration");
        Check(store.Read().Profiles.Single(p=>p.Id==custom).Description=="自己的描述","Custom metadata untouched");
        Check(System.IO.File.Exists(path+".before-catalog-cleanup.json"),"Migration backup");
        var migrated=System.IO.File.ReadAllText(path);BundledProfileCatalog.Install(store);Check(System.IO.File.ReadAllText(path)==migrated,"Migration idempotent");

        var parent=new Control();root.AddChild(parent);ModularEditorOverlay.Open(parent);
        await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var editor=parent.GetNode<ModularEditorOverlay>("BetterCardsModuleEditor");var search=Field<LineEdit>(editor,"_search");
        search.Text="打击";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);
        Call(editor,"SelectVisibleCards");var list=Field<ItemList>(editor,"_cards");int selected=list.GetSelectedItems().Length;
        Check(selected>1&&selected==list.ItemCount,"Batch selects filtered results");
        var draftBefore=ConfigurationJson.Write(Field<CardConfiguration>(editor,"_draft"));
        Call(editor,"ConfirmBatchDelete");var dialog=editor.GetNode<ConfirmationDialog>("BatchDeleteCards");dialog.EmitSignal(ConfirmationDialog.SignalName.Confirmed);
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Count==defaults.Last().Configuration.Cards.Count-selected,"Batch deletion applies all selections");
        Call(editor,"UndoDelete");Check(ConfigurationJson.Write(Field<CardConfiguration>(editor,"_draft"))==draftBefore,"Undo restores batch and original order");
        ModularProfilesOverlay.Open(parent);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var panel=parent.GetNode<ModularProfilesOverlay>("BetterCardsProfiles");
        var profileList=Field<ItemList>(panel,"_profiles");int index=Enumerable.Range(0,profileList.ItemCount).Single(i=>profileList.GetItemMetadata(i).AsString()=="builtin-history-113");
        AccessTools.Method(panel.GetType(),"Choose").Invoke(panel,[(long)index]);Call(panel,"ShowComposition");
        var compose=panel.GetNode<ConfirmationDialog>("ProfileComposition");var source=compose.FindChildren("Source","OptionButton",true,false).OfType<OptionButton>().Single();
        int sourceIndex=Enumerable.Range(0,source.ItemCount).Single(i=>source.GetItemMetadata(i).AsString()=="builtin-all-complete-0099");source.Select(sourceIndex);source.EmitSignal(OptionButton.SignalName.ItemSelected,(long)sourceIndex);
        compose.FindChildren("Silent","CheckBox",true,false).OfType<CheckBox>().Single().ButtonPressed=true;
        compose.FindChildren("ProfileName","LineEdit",true,false).OfType<LineEdit>().Single().Text="0.99猎人＋0.113愚者";
        var selectedProfile=ModularRuntime.Profiles.SelectedId;compose.EmitSignal(ConfirmationDialog.SignalName.Confirmed);
        var saved=ModularRuntime.Profiles.Profiles.Single(p=>p.Name=="0.99猎人＋0.113愚者");
        Check(Section(saved.Configuration,"Silent")==Section(v99,"Silent")&&Section(saved.Configuration,"Fool")==Section(v113,"Fool"),"Composition UI saves requested hybrid");
        Check(ModularRuntime.Profiles.SelectedId==selectedProfile,"Composition never auto-loads");
        var imported=ModularRuntime.ImportProfile(ProfileShareCode.Decode(ProfileShareCode.Encode(ModularRuntime.ExportProfile(saved.Id))),"ignored");
        Check(ConfigurationJson.Write(imported.Configuration)==ConfigurationJson.Write(saved.Configuration),"Composed profile share-code roundtrip");
        ModularRuntime.DeleteProfile(imported.Id);ModularRuntime.DeleteProfile(saved.Id);parent.QueueFree();
        GD.Print($"PASS: {checks} profile workflow checks (catalog migration, section composition, filtered batch delete/undo, UI and sharing).");
    }
}
