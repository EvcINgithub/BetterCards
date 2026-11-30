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
        root.GetTree().Root.GuiEmbedSubwindows=true;ModularRuntime.SelectProfile("builtin-history-114");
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
        var live=Field<WorkshopCardPreview>(editor,"_liveCard");Check(live.CardView?.Model!=null,"Native card preview rendered");
        var cost=Field<SpinBox>(editor,"_cost");Input(cost.GetLineEdit(),"2");await Tick();
        Check(live.CardView!.Model!.EnergyCost.GetWithModifiers(CostModifiers.None)==2,"Typed number updates live without focus loss");Input(cost.GetLineEdit(),"1");await Tick();
        var name=Field<LineEdit>(editor,"_name");Input(name,"未保存测试");await Tick();
        Check(editor.HasUnsavedChanges,"Name marks dirty");Check(live.CardView!.Model!.Title.Contains("未保存测试"),"Live title refresh");
        Check(ConfigurationJson.Write(ModularRuntime.Draft)==saved,"Live preview doesn't save configuration");
        var old=live.CardView.Model;Input(Field<LineEdit>(editor,"_costMax"),"错误");await Tick();
        Check(Field<Button>(editor,"_issue").Visible,"Invalid input error always visible");Check(ReferenceEquals(old,live.CardView.Model),"Retain previous valid card");
        Call(editor,"RequestClose");Check(editor.GetNodeOrNull<ConfirmationDialog>("UnsavedWorkshop")!=null,"Dirty close asks");
        var close=editor.GetNode<ConfirmationDialog>("UnsavedWorkshop");close.EmitSignal(ConfirmationDialog.SignalName.Confirmed);Check(GodotObject.IsInstanceValid(editor)&&editor.HasUnsavedChanges,"Failed save doesn't close");close.EmitSignal(ConfirmationDialog.SignalName.Canceled);await Tick();
        Input(Field<LineEdit>(editor,"_costMax"),"");await Tick();Call(editor,"Save");await Tick();Check(!editor.HasUnsavedChanges,"Save clears dirty");
        Check(ModularRuntime.Draft.Cards.Single(c=>c.Id==strike.Id).Name=="未保存测试","Save persisted name");
        Call(editor,"ShowModuleChooser");await Tick();var chooser=editor.GetNode<ConfirmationDialog>("ModuleChooser");
        Check(chooser.Position.Y+chooser.Size.Y<=root.GetTree().Root.Size.Y,"Chooser buttons fit the viewport");
        var search=chooser.FindChildren("*","LineEdit",true,false).OfType<LineEdit>().Single();Input(search,"zaocheng");await Tick();
        Check(Field<ItemList>(editor,"_modulePicker").ItemCount>1,"Pinyin returns multiple modules");
        if(DisplayServer.GetName()!="headless"){await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var shot=root.GetViewport().GetTexture().GetImage();shot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/workbench-actions.png"));}
        int effects=Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Id==strike.Id).Effects.Count;chooser.EmitSignal(ConfirmationDialog.SignalName.Confirmed);await Tick();
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Id==strike.Id).Effects.Count==effects+1,"Chooser adds action");
        Check(editor.HasUnsavedChanges,"Adding action marks dirty");
        Call(editor,"UndoDelete");Call(editor,"CopyCard");await Tick();Check(editor.HasUnsavedChanges,"Copy marks dirty");Check(Field<OptionButton>(editor,"_poolFilter").Text=="全部牌池","Pool filter label retained after copy: "+Field<OptionButton>(editor,"_poolFilter").Text);Call(editor,"DeleteCard");Call(editor,"UndoDelete");await Tick();
        Check(Field<CardConfiguration>(editor,"_draft").Cards.Count==ModularRuntime.Draft.Cards.Count+1,"Delete undo retains independent card");
        foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(1920,1080)}){
            root.GetTree().Root.Size=size;await Tick();
            Check(Field<bool>(editor,"_wide")== (size.X==1920),"Responsive width "+size);
            if(size.X==1280){Field<Button>(editor,"_drawerButton").EmitSignal(Button.SignalName.Pressed);await Tick();Check(Field<PanelContainer>(editor,"_previewPanel").Visible,"Drawer opens");}
            if(DisplayServer.GetName()!="headless") {await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var shot=root.GetViewport().GetTexture().GetImage();shot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/workbench-"+size.X+".png"));}
        }
        var profiles=new ModularProfilesOverlay(editor);parent.AddChild(profiles);profiles.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);await Tick();
        var load=Field<Button>(profiles,"_load");Check(!load.Disabled&&load.Text=="保存当前草稿","Same selected profile still offers saving dirty draft");if(DisplayServer.GetName()!="headless"){await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var shot=root.GetViewport().GetTexture().GetImage();shot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/workbench-profiles.png"));}profiles.QueueFree();
        parent.QueueFree();await Tick();GC.Collect();GC.WaitForPendingFinalizers();await Tick();
        GD.Print($"PASS: {checks} workbench preview, draft, chooser, responsive layout and save checks.");
    }
}
