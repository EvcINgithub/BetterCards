using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;

static class SelectedCardTransferSmoke
{
    internal static async Task Run(Node root)
    {
        int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Selected transfer: "+why);checks++;}
        void Reject(Action action,string why){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("Accepted "+why);}
        T Field<T>(object instance,string field)=>(T)AccessTools.Field(instance.GetType(),field).GetValue(instance)!;
        var all=BundledProfileCatalog.Current();var source=all.Single(p=>p.Id=="builtin-all-complete-0099").Configuration;var target=all.Single(p=>p.Id=="builtin-history-114").Configuration;
        var ids=source.Cards.Where(c=>c.Replaces is "CARD.BLADE_OF_INK" or "CARD.MEMENTO_MORI"||c.Id=="CARD.BETTER_CARDS_CUSTOM_SILENT_099_FOLLOW_THROUGH").Select(c=>c.Id).ToHashSet();
        Check(ids.Count==3,"Test has two native replacements and old independent Follow Through");
        var sourceBefore=ConfigurationJson.Write(source);var targetBefore=ConfigurationJson.Write(target);
        var result=SelectedCardTransfer.Build(target,source,ids,false);
        Check(result.Replaced==2&&result.Added==1&&result.Configuration.Cards.Count==target.Cards.Count+1,"Replace selected plus add absent independent card");
        foreach(var card in target.Cards.Where(c=>!ids.Contains(c.Id)))Check(ConfigurationJson.Write(result.Configuration.Cards.Single(c=>c.Id==card.Id))==ConfigurationJson.Write(card),"Unselected target unchanged "+card.Id);
        Check(result.Configuration.Scope==target.Scope&&result.Configuration.RuleVersion==target.RuleVersion,"No whole-profile rules changed");
        var copies=SelectedCardTransfer.Build(target,source,ids,true);
        Check(copies.Replaced==0&&copies.Added==3&&copies.Configuration.Cards.Count==target.Cards.Count+3,"Independent copies add only selected count");
        Check(copies.Configuration.Cards.Take(target.Cards.Count).Select(ConfigurationJson.Write).SequenceEqual(target.Cards.Select(ConfigurationJson.Write)),"Independent copies leave originals untouched");
        Check(copies.Configuration.Cards.Skip(target.Cards.Count).All(c=>CustomCards.IsCustom(c.Id)&&c.Replaces==null&&c.StartingCopies==0&&!ids.Contains(c.Id)),"Independent identities and no extra starter copies");
        var sameName=CustomCards.New("Silent") with{Name=source.Cards.First(c=>ids.Contains(c.Id)).Name};
        var colliding=target with{Cards=target.Cards.Append(sameName).ToList()};
        Check(SelectedCardTransfer.Build(colliding,source,ids,false).Configuration.Cards.Any(c=>c.Id==sameName.Id),"Same name cannot overwrite independent target");
        var partialBase=ModularRuntime.DefaultsFor("0.113");
        var partial=SelectedCardTransfer.Build(partialBase,source,ids,false);
        Check(partial.Configuration.Cards.Count==partialBase.Cards.Count+3&&partial.Configuration.Scope==partialBase.Scope&&partial.Configuration.RuleVersion==partialBase.RuleVersion,"Partial target stays partial and keeps compatibility rules");
        Reject(()=>SelectedCardTransfer.Build(target,source,new HashSet<string>(),false),"empty selection");
        Reject(()=>SelectedCardTransfer.Build(target,source,new HashSet<string>{"missing"},false),"stale selection");
        result.Configuration.Cards.First(c=>ids.Contains(c.Id)).Effects.Clear();
        Check(ConfigurationJson.Write(source)==sourceBefore&&ConfigurationJson.Write(target)==targetBefore,"Build does not mutate either input");

        var original=ModularRuntime.Profiles.SelectedId;ModularRuntime.SelectProfile("builtin-all-complete-0099");
        var parent=new Control();root.AddChild(parent);ModularEditorOverlay.Open(parent);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var editor=parent.GetNode<ModularEditorOverlay>("BetterCardsModuleEditor");var visible=Field<List<ModularCardDefinition>>(editor,"_visible");var list=Field<ItemList>(editor,"_cards");
        Field<CheckBox>(editor,"_batchMode").ButtonPressed=true;
        int index=visible.FindIndex(c=>ids.Contains(c.Id));AccessTools.Method(editor.GetType(),"Select").Invoke(editor,[(long)index]);
        var editedId=Field<string>(editor,"_selected");Field<LineEdit>(editor,"_name").Text="部分复制未保存的牌名";
        for(int i=0;i<visible.Count;i++)if(ids.Contains(visible[i].Id))list.Select(i,false);
        ModularRuntime.Start("selected-copy-test");var fingerprint=ModularRuntime.Active!.Fingerprint;var libraryBefore=ConfigurationJson.Write(ModularRuntime.Profiles);
        editor.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="复制到其他方案").EmitSignal(Button.SignalName.Pressed);
        var dialog=editor.GetNode<ConfirmationDialog>("SelectedCardTransfer");
        var picker=dialog.FindChildren("Target","OptionButton",true,false).OfType<OptionButton>().Single();
        int targetIndex=Enumerable.Range(0,picker.ItemCount).Single(i=>picker.GetItemMetadata(i).AsString()=="builtin-history-114");picker.Select(targetIndex);picker.EmitSignal(OptionButton.SignalName.ItemSelected,(long)targetIndex);
        Check(dialog.FindChildren("Preview","Label",true,false).OfType<Label>().Single().Text.Contains("覆盖 2 张、新增 1 张"),"UI previews replacement and addition counts");
        Check(ConfigurationJson.Write(ModularRuntime.Profiles)==libraryBefore,"Preview does not write library");
        dialog.FindChildren("ProfileName","LineEdit",true,false).OfType<LineEdit>().Single().Text="三张牌的部分复制";
        dialog.Size=new Vector2I(540,300);
        await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var form=dialog.GetNode<ScrollContainer>("TransferForm");
        var ok=dialog.GetOkButton();
        Check(form.GetVScrollBar().IsVisibleInTree()&&ok.IsVisibleInTree()&&!ok.Disabled,"Small transfer dialog shows a scrollable form and an enabled confirmation button");
        Check(ok.GetGlobalRect().Position.Y>=form.GetGlobalRect().End.Y&&dialog.GetVisibleRect().Encloses(ok.GetGlobalRect()),"Confirmation button stays below the form and inside the dialog");
        ok.EmitSignal(Button.SignalName.Pressed);
        var saved=ModularRuntime.Profiles.Profiles.Single(p=>p.Name=="三张牌的部分复制");
        Check(saved.Configuration.Cards.Single(c=>c.Id==editedId).Name=="部分复制未保存的牌名","UI includes unsaved selected edit");
        Check(saved.Configuration.Cards.Count==target.Cards.Count+1&&target.Cards.Where(c=>!ids.Contains(c.Id)).All(card=>ConfigurationJson.Write(saved.Configuration.Cards.Single(c=>c.Id==card.Id))==ConfigurationJson.Write(card)),"UI saves new profile while preserving every unselected target card");
        Check(ModularRuntime.Profiles.SelectedId=="builtin-all-complete-0099"&&ModularRuntime.Active!.Fingerprint==fingerprint,"No automatic load or active-run change");
        Check(ConfigurationJson.Write(ModularRuntime.Profiles.Profiles.Single(p=>p.Id=="builtin-all-complete-0099").Configuration)==sourceBefore,"Source unsaved edit not written back");
        var imported=ModularRuntime.ImportProfile(ProfileShareCode.Decode(ProfileShareCode.Encode(ModularRuntime.ExportProfile(saved.Id))),"ignored");
        Check(ConfigurationJson.Write(imported.Configuration)==ConfigurationJson.Write(saved.Configuration),"Selected transfer remains portable");
        await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        Field<CheckBox>(editor,"_batchMode").ButtonPressed=false;
        list.Select(index);
        list.EmitSignal(ItemList.SignalName.ItemSelected,(long)index);
        editor.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="复制到其他方案").EmitSignal(Button.SignalName.Pressed);
        var single=editor.GetNode<ConfirmationDialog>("SelectedCardTransfer");
        var singleTarget=single.FindChildren("Target","OptionButton",true,false).OfType<OptionButton>().Single();
        singleTarget.Select(targetIndex);
        singleTarget.EmitSignal(OptionButton.SignalName.ItemSelected,(long)targetIndex);
        single.FindChildren("ProfileName","LineEdit",true,false).OfType<LineEdit>().Single().Text="单卡复制检查";
        Check(single.GetOkButton().IsVisibleInTree()&&!single.GetOkButton().Disabled,"Single selection can be confirmed outside batch mode");
        single.GetOkButton().EmitSignal(Button.SignalName.Pressed);
        var singleSaved=ModularRuntime.Profiles.Profiles.Single(p=>p.Name=="单卡复制检查");
        Check(singleSaved.Configuration.Cards.Single(c=>c.Id==editedId).Name=="部分复制未保存的牌名","Single-card confirmation saves the chosen edit");
        ModularRuntime.DeleteProfile(singleSaved.Id);
        ModularRuntime.End();ModularRuntime.SelectProfile(original);ModularRuntime.DeleteProfile(saved.Id);ModularRuntime.DeleteProfile(imported.Id);parent.QueueFree();
        GD.Print($"PASS: {checks} selected card transfer checks (unselected preservation, identity matching, copies, partial scopes, UI, active run and sharing).");
    }
}
