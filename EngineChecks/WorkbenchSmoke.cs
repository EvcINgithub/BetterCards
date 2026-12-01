using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
internal static class WorkbenchSmoke
{
    internal static async Task Run(Node root)
    {
        int checks=0;void Check(bool value,string text){if(!value)throw new Exception("Workbench: "+text);checks++;}
        T Field<T>(object obj,string key)=>(T)AccessTools.Field(obj.GetType(),key).GetValue(obj)!;
        void Call(object obj,string key,params object[] args)=>AccessTools.Method(obj.GetType(),key).Invoke(obj,args);
        void Input(LineEdit line,string value){line.Text=value;line.EmitSignal(LineEdit.SignalName.TextChanged,value);}
        async Task Tick(){await root.ToSignal(root.GetTree().CreateTimer(.35),SceneTreeTimer.SignalName.Timeout);}
        root.GetTree().Root.GuiEmbedSubwindows=true;
        // Headless Godot starts with a 64x64 window even when --resolution is supplied.
        root.GetTree().Root.Size=new(1440,1000);
        ModularRuntime.SelectProfile("builtin-history-114");
        var saved=ConfigurationJson.Write(ModularRuntime.Draft);var count=ModelDb.All.Count();
        var strike=ModularRuntime.Draft.Cards.Single(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");
        var test=strike with{MaximumUpgradeLevel=null,Cost=new(1,0),Keywords=["Unplayable"],KeywordChanges=[new(1,"Unplayable",false)]};
        test=ConfigurationJson.Read<ModularCardDefinition>(ConfigurationJson.Write(test));
        var damage=test.Effects.First(e=>e.Template=="Damage");damage.Numbers["amount"]=new(6,3,0,999999);
        foreach(int level in new[]{0,1,100000000}){
            var model=CustomCards.ArtPreview(test);model.SetWorkshopPreviewLevel(level);
            Check(model.CurrentUpgradeLevel==level,"Direct level "+level);
            Check(model.DynamicVars[damage.InstanceId+"_amount"].BaseValue==damage.Numbers["amount"].At(level),"Direct numerical evaluation "+level);
            Check(model.Keywords.Contains(CardKeyword.Unplayable)==(level==0),"Keyword boundary "+level);
        }
        foreach(var definition in ModularRuntime.Draft.Cards)foreach(int level in new[]{0,Math.Min(1,definition.MaximumUpgradeLevel??1)}.Distinct()){
            var preview=CustomCards.ArtPreview(definition,"ALL_CARD_SMOKE");preview.SetWorkshopPreviewLevel(level);
            Check(preview.EnergyCost.GetWithModifiers(CostModifiers.None)==(definition.XCost?0:definition.Cost.At(level)) && preview.CanonicalStarCost==(definition.StarCost?.At(level)??-1),"Direct preview costs "+definition.Id+" +"+level);
        }
        Check(ModelDb.All.Count()==count,"Detached previews never enter database");
        var parent=new Control();root.AddChild(parent);parent.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var editor=new ModularEditorOverlay{Name="BetterCardsModuleEditor"};parent.AddChild(editor);editor.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);Call(editor,"FocusCard",strike.Id);await Tick();
        Check(!Field<Button>(editor,"_issue").Visible,"Initial preview valid: "+Field<Button>(editor,"_issue").Text);
        Check(!editor.HasUnsavedChanges,"Opening doesn't modify draft");
        var hangDefinition=ModularRuntime.Draft.Cards.Single(c=>c.Replaces=="CARD.HANG");
        Call(editor,"FocusCard",hangDefinition.Id);
        var inheritedHang=Field<Dictionary<string,CheckBox>>(editor,"_tags")["Hang"];
        Check(inheritedHang.ButtonPressed&&inheritedHang.Disabled,"Hang action exposes its inherited tag");
        Call(editor,"FocusCard",strike.Id);
        Check(!editor.HasUnsavedChanges,"Inspecting inherited tag changed configuration");
        var optionalHang=Field<Dictionary<string,CheckBox>>(editor,"_tags")["Hang"];
        Check(!optionalHang.Disabled&&!optionalHang.ButtonPressed,"Ordinary card can opt into Hang");
        optionalHang.ButtonPressed=true;Call(editor,"Capture");
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Id==strike.Id).Tags.Contains("Hang"),"Explicit Hang tag not captured");
        optionalHang.ButtonPressed=false;Call(editor,"Capture");await Tick();
        Check(!editor.HasUnsavedChanges,"Removing optional Hang tag did not restore clean draft");
        Call(editor,"FocusCard",ModularRuntime.Draft.Cards.Single(c=>c.Replaces=="CARD.SOUL").Id);
        var inheritedSoul=Field<Dictionary<string,CheckBox>>(editor,"_tags")["Soul"];
        Check(inheritedSoul.ButtonPressed&&inheritedSoul.Disabled,"Existing Soul exposes inherited tag");
        Call(editor,"FocusCard",strike.Id);
        Check(!editor.HasUnsavedChanges,"Inspecting Soul tag changed configuration");
        var optionalSoul=Field<Dictionary<string,CheckBox>>(editor,"_tags")["Soul"];
        Check(!optionalSoul.Disabled&&!optionalSoul.ButtonPressed,"Ordinary card can opt into Soul");
        optionalSoul.ButtonPressed=true;Call(editor,"Capture");
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Id==strike.Id).Tags.Contains("Soul"),"Explicit Soul tag not captured");
        optionalSoul.ButtonPressed=false;Call(editor,"Capture");await Tick();
        Check(!editor.HasUnsavedChanges,"Removing optional Soul tag did not restore clean draft");
        Call(editor,"FocusCard",ModularRuntime.Draft.Cards.Single(c=>c.Replaces=="CARD.SOVEREIGN_BLADE").Id);
        var bladeTag=Field<Dictionary<string,CheckBox>>(editor,"_tags")["SovereignBlade"];
        Check(bladeTag.ButtonPressed && bladeTag.Disabled,"Default blade missing inherited tag");
        Call(editor,"FocusCard",strike.Id);
        bladeTag=Field<Dictionary<string,CheckBox>>(editor,"_tags")["SovereignBlade"];
        Check(!bladeTag.ButtonPressed && !bladeTag.Disabled,"Ordinary card cannot opt into blade tag");
        bladeTag.ButtonPressed=true;Call(editor,"Capture");
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Id==strike.Id).Tags.Contains("SovereignBlade"),"Blade tag not captured");
        bladeTag.ButtonPressed=false;Call(editor,"Capture");await Tick();
        Check(!editor.HasUnsavedChanges,"Blade tag editing changed original draft");
        var sadBox=Field<Dictionary<string,CheckBox>>(editor,"_tags")["Sadness"];
        sadBox.ButtonPressed=true;Call(editor,"Capture");
        var secondCard=ModularRuntime.Draft.Cards.Single(c=>c.Replaces=="CARD.STRIKE_SILENT");
        Call(editor,"FocusCard",secondCard.Id);
        sadBox=Field<Dictionary<string,CheckBox>>(editor,"_tags")["Sadness"];
        sadBox.ButtonPressed=true;Call(editor,"Capture");
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Tags.Contains("Sadness")).Id==secondCard.Id,"Sadness tag must transfer");
        sadBox.ButtonPressed=false;Call(editor,"Capture");Call(editor,"FocusCard",strike.Id);await Tick();
        Check(!editor.HasUnsavedChanges,"Removing explicit Sadness must restore legacy default");
        var initialList=Field<ItemList>(editor,"_cards");
        var items=Enumerable.Range(0,initialList.ItemCount).Select(initialList.GetItemText).ToArray();
        Check(items.Contains("[攻] 打击 · 铁甲战士")&&items.Contains("[攻] 打击 · 静默猎手"),"Same-name cards identify the reward pool");
        Check(!Action("全选结果").IsVisibleInTree()&&!Action("取消选择").IsVisibleInTree(),"Single selection leaves batch controls hidden");
        Button Section(string name)=>(Button)editor.FindChild(name+"Section",true,false);
        var sectionKeys=new[]{"Basic","Cost","Keywords","Effects"};
        Check(sectionKeys.Count(key=>Section(key).ButtonPressed)==1&&Section("Effects").ButtonPressed,"First visit opens effects");
        Check(sectionKeys.All(key=>Section(key).TooltipText.Length>0),"Every section has a current summary");
        if(DisplayServer.GetName()!="headless"){
            await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var shot=root.GetViewport().GetTexture().GetImage();
            shot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/workbench-sections.png"));
        }
        var table=(GridContainer)editor.FindChild("EffectParameters",true,false);
        bool Compare(string value)=>table.GetChildren().OfType<Label>().Any(label=>label.Text==value);
        var damageInput=table.GetChildren().OfType<SpinBox>().Single(input=>input.AccessibilityName=="伤害基础值");
        Check(Compare("6 → 9"),"Default damage and upgrade displayed");
        Input(damageInput.GetLineEdit(),"8");await Tick();Check(Compare("8 → 11"),"Damage comparison follows typed edits");
        Input(damageInput.GetLineEdit(),"6");await Tick();
        Press("费用");await Tick();
        Check(Section("Cost").ButtonPressed&&Section("Effects").ButtonPressed&&Action("费用").ButtonPressed,"Navigation opens a second section");
        Section("Effects").ButtonPressed=false;
        Call(editor,"FocusCard",ModularRuntime.Draft.Cards.First(c=>c.Id!=strike.Id).Id);
        Call(editor,"FocusCard",strike.Id);await Tick();
        Check(Section("Cost").ButtonPressed&&!Section("Effects").ButtonPressed&&Action("费用").ButtonPressed,"Switching cards preserves expanded sections and shortcut");
        Check(!editor.HasUnsavedChanges,"Section navigation leaves the draft clean");
        var live=Field<WorkshopCardPreview>(editor,"_liveCard");Check(live.CardView?.Model!=null,"Native card preview rendered");
        var cost=Field<SpinBox>(editor,"_cost");Input(cost.GetLineEdit(),"2");await Tick();
        Check(live.CardView!.Model!.EnergyCost.GetWithModifiers(CostModifiers.None)==2,"Typed number updates live without focus loss");
        Section("Cost").ButtonPressed=false;
        Check(Section("Cost").TooltipText.StartsWith("2 能量"),"Collapsed header shows edited energy cost");
        Input(cost.GetLineEdit(),"1");await Tick();
        var name=Field<LineEdit>(editor,"_name");Input(name,"未保存测试");await Tick();
        Check(editor.HasUnsavedChanges,"Name marks dirty");Check(live.CardView!.Model!.Title.Contains("未保存测试"),"Live title refresh");
        Check(ConfigurationJson.Write(ModularRuntime.Draft)==saved,"Live preview doesn't save configuration");
        var old=live.CardView.Model;Input(Field<LineEdit>(editor,"_costMax"),"错误");await Tick();
        Check(Field<Button>(editor,"_issue").Visible,"Invalid input error always visible");Check(ReferenceEquals(old,live.CardView.Model),"Retain previous valid card");
        Field<Button>(editor,"_issue").EmitSignal(Button.SignalName.Pressed);await Tick();
        Check(Section("Cost").ButtonPressed&&Field<LineEdit>(editor,"_costMax").IsVisibleInTree(),"Error navigation reveals the collapsed section and advanced field");
        Call(editor,"RequestClose");Check(editor.GetNodeOrNull<ConfirmationDialog>("UnsavedWorkshop")!=null,"Dirty close asks");
        var close=editor.GetNode<ConfirmationDialog>("UnsavedWorkshop");close.EmitSignal(ConfirmationDialog.SignalName.Confirmed);Check(GodotObject.IsInstanceValid(editor)&&editor.HasUnsavedChanges,"Failed save doesn't close");close.EmitSignal(ConfirmationDialog.SignalName.Canceled);await Tick();
        Input(Field<LineEdit>(editor,"_costMax"),"");await Tick();Call(editor,"Save");await Tick();Check(!editor.HasUnsavedChanges,"Save clears dirty");
        Check(ModularRuntime.Draft.Cards.Single(c=>c.Id==strike.Id).Name=="未保存测试","Save persisted name");
        Call(editor,"ShowModuleChooser");await Tick();var chooser=editor.GetNode<ConfirmationDialog>("ModuleChooser");
        Check(chooser.Position.Y+chooser.Size.Y<=root.GetTree().Root.Size.Y,$"Chooser buttons fit the viewport: dialog {chooser.Position}/{chooser.Size}, viewport {root.GetTree().Root.Size}");
        var search=chooser.FindChildren("*","LineEdit",true,false).OfType<LineEdit>().Single(line=>line.PlaceholderText.StartsWith("搜索效果"));
        Input(search,"zaocheng");await Tick();
        Check(Field<Tree>(editor,"_modulePicker").GetRoot().GetChildCount()>1,"Pinyin returns multiple modules");
        var tree=Field<Tree>(editor,"_modulePicker");
        foreach(var (queryText,expected) in new[]{("你好世界","RolePower.HelloWorldPower"),("随机普通牌","RolePower.HelloWorldPower"),("弹回","RolePower.ReboundPower")}){
            Input(search,queryText);
            Check(tree.GetRoot().GetChildren().Any(row=>row.GetMetadata(0).AsString()==expected&&row.GetText(0).Contains('\n')),"Search by effect name or rules: "+queryText);
        }
        Check(tree.GetSelected().GetMetadata(0).AsString()=="RolePower.ReboundPower","Exact search selects Rebound");
        var detail=(Label)chooser.FindChild("EffectDetails",true,false);
        Check(detail.Text.Contains("作用目标")&&detail.Text.Contains("可编辑参数"),"Chooser details explain editable fields and supported targets");
        await Tick();
        Check(detail.IsVisibleInTree()&&detail.Size.Y>=2*detail.GetLineHeight()&&detail.GetGlobalRect().End.Y<=chooser.GetOkButton().GetGlobalRect().Position.Y,"Effect details have space above confirmation");
        if(DisplayServer.GetName()!="headless"){await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var shot=root.GetViewport().GetTexture().GetImage();shot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/workbench-actions.png"));}
        int effects=Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Id==strike.Id).Effects.Count;chooser.EmitSignal(ConfirmationDialog.SignalName.Confirmed);await Tick();
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Id==strike.Id).Effects.Count==effects+1,"Chooser adds action");
        Check(Section("Effects").ButtonPressed&&Action("动作").ButtonPressed,"Adding an effect opens its section");
        Check(editor.HasUnsavedChanges,"Adding action marks dirty");
        Call(editor,"UndoDelete");Call(editor,"CopyCard");await Tick();Check(editor.HasUnsavedChanges,"Copy marks dirty");Check(Field<OptionButton>(editor,"_poolFilter").Text=="全部牌池","Pool filter label retained after copy: "+Field<OptionButton>(editor,"_poolFilter").Text);Call(editor,"DeleteCard");Call(editor,"UndoDelete");await Tick();
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Count==ModularRuntime.Draft.Cards.Count+1,"Delete undo retains independent card");
        Button Action(string text)=>editor.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text==text);
        void Press(string text)=>Action(text).EmitSignal(Button.SignalName.Pressed);
        var pool=Field<OptionButton>(editor,"_poolFilter");
        int silent=Enumerable.Range(0,pool.ItemCount).Single(i=>pool.GetItemMetadata(i).AsString()=="Silent");
        pool.Select(silent);pool.EmitSignal(OptionButton.SignalName.ItemSelected,(long)silent);
        Press("技");
        var query=Field<LineEdit>(editor,"_search");
        Input(query,"筛选案例");
        var draft=Field<CardConfiguration>(editor,"_draft");
        var visible=Field<List<ModularCardDefinition>>(editor,"_visible");
        var list=Field<ItemList>(editor,"_cards");
        void CheckFilters()=>Check(pool.Selected==silent&&Action("技").ButtonPressed&&Field<string>(editor,"_typeFilter")=="Skill"&&query.Text=="筛选案例","Pool, type and search survive card operations");
        foreach(var suffix in new[]{"甲","乙"}){
            Press("+ 新增");CheckFilters();
            var added=draft.Cards.Single(c=>c.Id==Field<string>(editor,"_selected"));
            Check(added.CardType=="Skill"&&added.RewardPool=="Silent"&&!visible.Any(c=>c.Id==added.Id),"Unmatched new card remains editable with filtered defaults");
            Input(Field<LineEdit>(editor,"_name"),"筛选案例"+suffix);
        }
        Input(query,"筛选案例");
        Check(visible.Count==2,"Both renamed cards now match the search");
        Press("复制到本方案");CheckFilters();
        var singleCopy=Field<string>(editor,"_selected");
        Check(visible.Count==3&&visible[list.GetSelectedItems().Single()].Id==singleCopy,"Copied card is focused within the filter");
        Field<Button>(editor,"_deleteButton").EmitSignal(Button.SignalName.Pressed);CheckFilters();
        Check(visible.Count==2&&visible[list.GetSelectedItems().Single()].Id==Field<string>(editor,"_selected"),"Deletion focuses a remaining result");
        Call(editor,"UndoDelete");CheckFilters();
        Field<CheckBox>(editor,"_batchMode").ButtonPressed=true;
        Check(Action("全选结果").IsVisibleInTree()&&Action("取消选择").IsVisibleInTree(),"Batch selection reveals its controls");
        var originals=visible.Where(c=>c.Id!=singleCopy).ToArray();
        foreach(var original in originals){
            int i=visible.FindIndex(c=>c.Id==original.Id);
            list.Select(i,false);list.EmitSignal(ItemList.SignalName.MultiSelected,(long)i,true);
        }
        Input(Field<LineEdit>(editor,"_name"),"筛选案例正在编辑");
        int beforeCopy=draft.Cards.Count;
        Press("复制到本方案");CheckFilters();
        var copies=list.GetSelectedItems().Select(i=>visible[i]).ToArray();
        Check(draft.Cards.Count==beforeCopy+2&&copies.Length==2&&copies.All(c=>c.StartingCopies==0&&CustomCards.IsCustom(c.Id)),"Batch copies exactly the selected rows as independent cards");
        foreach(var original in originals){
            var source=draft.Cards.Single(c=>c.Id==original.Id);
            var copy=copies.Single(c=>c.Name==source.Name+"（副本）");
            Check(copy.Id!=source.Id&&!ReferenceEquals(copy.Effects,source.Effects),"Copies include current edits and own their effects");
        }
        Check(copies.Any(c=>c.Name=="筛选案例正在编辑（副本）"),"Batch copy captures the active edit");
        Press("取消选择");Press("复制到本方案");Check(draft.Cards.Count==beforeCopy+2,"Empty batch selection is a no-op");
        Press("全选结果");
        var bar=Field<HFlowContainer>(editor,"_batchBar");
        bar.GetChildren().OfType<Button>().Single(b=>b.Text=="删除选中").EmitSignal(Button.SignalName.Pressed);
        editor.GetNode<ConfirmationDialog>("BatchDeleteCards").GetOkButton().EmitSignal(Button.SignalName.Pressed);
        CheckFilters();Check(visible.Count==0&&list.GetSelectedItems().Length==0&&Field<string?>(editor,"_selected")==null,"Deleting every match leaves an empty filtered list");
        Check(Action("撤销删除").IsVisibleInTree()&&Field<Label>(editor,"_operationMessage").Text.Contains("5 张"),"Sidebar reports removal and offers undo");
        Press("撤销删除");CheckFilters();Check(visible.Count==5,"Undo restores the filtered rows");
        Call(editor,"FocusCard",strike.Id);await Tick();
        foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(1920,1080)}){
            root.GetTree().Root.Size=size;await Tick();
            Check(Field<bool>(editor,"_wide")== (size.X==1920),"Responsive width "+size);
            if(size.X==1280){
                Check(Field<Label>(editor,"_compactDescription").IsVisibleInTree()&&Field<Label>(editor,"_compactDescription").Text.Contains("点伤害"),"Compact preview displays the native card rules");
                Field<Button>(editor,"_drawerButton").EmitSignal(Button.SignalName.Pressed);await Tick();
                var preview=Field<PanelContainer>(editor,"_previewPanel");Check(preview.IsVisibleInTree(),"Narrow card preview opens");
                Check(!preview.GetGlobalRect().Intersects(Field<ScrollContainer>(editor,"_editScroll").GetGlobalRect()),"Narrow preview keeps editor unobstructed");
            }
            if(DisplayServer.GetName()!="headless") {await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var shot=root.GetViewport().GetTexture().GetImage();shot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/workbench-"+size.X+".png"));}
        }
        var profiles=new ModularProfilesOverlay(editor);parent.AddChild(profiles);profiles.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);await Tick();
        var load=Field<Button>(profiles,"_load");Check(!load.Disabled&&load.Text=="保存当前草稿","Same selected profile still offers saving dirty draft");if(DisplayServer.GetName()!="headless"){await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var shot=root.GetViewport().GetTexture().GetImage();shot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/workbench-profiles.png"));}profiles.QueueFree();
        parent.QueueFree();await Tick();GC.Collect();GC.WaitForPendingFinalizers();await Tick();
        GD.Print($"PASS: {checks} workbench preview, draft, chooser, responsive layout and save checks.");
    }
}
