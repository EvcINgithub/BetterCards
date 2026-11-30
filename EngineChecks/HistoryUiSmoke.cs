using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
static class HistoryUiSmoke
{
 internal static async Task Run(Node root)
 {
  int count=0;void Check(bool ok,string why){if(!ok)throw new Exception("History UI: "+why);count++;}
  T Field<T>(object instance,string field)=>(T)AccessTools.Field(instance.GetType(),field).GetValue(instance)!;
  var parent=new Control();root.AddChild(parent);parent.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
  ModularProfilesOverlay.Open(parent);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
  var panel=parent.GetNode<ModularProfilesOverlay>("BetterCardsProfiles");var list=Field<ItemList>(panel,"_profiles");
  panel.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="检查牌池").EmitSignal(Button.SignalName.Pressed);
  var poolReport=panel.GetNode<AcceptDialog>("PoolCompatibilityReport");
  Check(poolReport.Visible&&poolReport.FindChildren("*","RichTextLabel",true,false).OfType<RichTextLabel>().Single().Text.StartsWith("牌池"),"Pool compatibility report UI");poolReport.QueueFree();
  foreach(var document in BundledProfileCatalog.Current().Where(p=>p.Id.StartsWith("builtin-history-"))){var id=document.Id;
   var i=Enumerable.Range(0,list.ItemCount).Single(i=>list.GetItemMetadata(i).AsString()==id);list.Select(i);AccessTools.Method(panel.GetType(),"Choose").Invoke(panel,[(long)i]);
   Check(Field<LineEdit>(panel,"_name").Text==document.Name&&Field<TextEdit>(panel,"_description").Text==document.Description,"Historical name/description "+id);
   Check(Field<Label>(panel,"_info").Text.StartsWith("适用游戏 0.114.0"),"Runtime version label must not masquerade as historical rules");
   AccessTools.Method(panel.GetType(),"LoadSelected").Invoke(panel,null);Check(ModularRuntime.Profiles.SelectedId==id&&ModularRuntime.Cards.Count==document.Configuration.Cards.Count,"UI load "+id);
  }
  var profileSearch=Field<LineEdit>(panel,"_search");
  profileSearch.Text="0.109 全卡";profileSearch.EmitSignal(LineEdit.SignalName.TextChanged,profileSearch.Text);
  Check(list.ItemCount>0 && Enumerable.Range(0,list.ItemCount).All(i=>list.GetItemText(i).Contains("0.109") || list.GetItemText(i).Contains("全卡")),"Profile search");
  profileSearch.Text="zzzznonexistent";profileSearch.EmitSignal(LineEdit.SignalName.TextChanged,profileSearch.Text);
  Check(list.ItemCount==0,"Empty profile search");
  ModularEditorOverlay.Open(parent);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
  var editor=parent.GetNode<ModularEditorOverlay>("BetterCardsModuleEditor");AccessTools.Method(editor.GetType(),"ShowModuleChooser").Invoke(editor,null);var chooser=editor.GetNode<ConfirmationDialog>("ModuleChooser");var picker=Field<Tree>(editor,"_modulePicker");
  foreach(var version in new[]{100,101,103,105,108,109,111,113})Check(picker.GetRoot().GetChildren().Any(item=>item.GetText(0).Contains("[0."+version+"]")),"Version label "+version);
  Check(Field<ItemList>(editor,"_cards").ItemCount==713,"Complete editor roster");
  var cardSearch=Field<LineEdit>(editor,"_search");var cards=Field<ItemList>(editor,"_cards");
  cardSearch.Text="铁甲 FIGHT_ME";cardSearch.EmitSignal(LineEdit.SignalName.TextChanged,cardSearch.Text);
  Check(cards.ItemCount==1 && cards.GetItemText(0).Contains("与我一战"),"Combined pool and card ID search");
  var moduleSearch=editor.FindChildren("*","LineEdit",true,false).OfType<LineEdit>().Single(c=>c.PlaceholderText.StartsWith("搜索效果"));
  moduleSearch.Text="0.111 格挡";moduleSearch.EmitSignal(LineEdit.SignalName.TextChanged,moduleSearch.Text);
  Check(picker.GetRoot().GetChildCount()==1 && picker.GetSelected().GetMetadata(0).AsString()=="History111.BlockPerStrength","Filtered module identity");
  var addModule=chooser.GetOkButton();
  moduleSearch.Text="造成1点伤害";moduleSearch.EmitSignal(LineEdit.SignalName.TextChanged,moduleSearch.Text);
  Check(picker.GetRoot().GetChildCount()>1,"Damage phrase shows multiple results");
  moduleSearch.Text="zaocheng1dianshanghai";moduleSearch.EmitSignal(LineEdit.SignalName.TextChanged,moduleSearch.Text);
  Check(picker.GetRoot().GetChildCount()>1,"Pinyin damage phrase shows multiple results");
  cardSearch.Text="ywyz";cardSearch.EmitSignal(LineEdit.SignalName.TextChanged,cardSearch.Text);
  Check(Enumerable.Range(0,cards.ItemCount).Any(i=>cards.GetItemText(i).Contains("与我一战")),"Card initials");
  moduleSearch.Text="zzzznonexistent";moduleSearch.EmitSignal(LineEdit.SignalName.TextChanged,moduleSearch.Text);
  Check(picker.GetRoot().GetChildCount()==0 && addModule.Disabled,"Empty module selection cannot add");
  moduleSearch.Text="0.111 格挡";moduleSearch.EmitSignal(LineEdit.SignalName.TextChanged,moduleSearch.Text);
  chooser.EmitSignal(ConfirmationDialog.SignalName.Confirmed);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
  Check(Field<BetterCards.Core.CardConfiguration>(editor,"_draft").Cards.Single(c=>c.Id==Field<string>(editor,"_selected")).Effects.Last().Template=="History111.BlockPerStrength","Filtered action added to current draft");
  AccessTools.Method(editor.GetType(),"Preview").Invoke(editor,null);Check(!Field<Button>(editor,"_issue").Visible,"Historical editor preview");
  var sampleNumber=Field<SpinBox>(editor,"_cost");sampleNumber.Value=3.7;Check(sampleNumber.Value==4 && sampleNumber.Step==1,"Integer controls");
  AccessTools.Method(editor.GetType(),"AddCard").Invoke(editor,null);
  var working=Field<CardConfiguration>(editor,"_draft");var selected=Field<string>(editor,"_selected");var index=working.Cards.FindIndex(c=>c.Id==selected);
  working.Cards[index]=working.Cards[index] with { MaximumUpgradeLevel=null,Effects=[new EffectDefinition{InstanceId="attack",Template="Damage",Target=EffectTarget.SelectedEnemy,Numbers=new(){["amount"]=new(1,20),["hits"]=new(1)}}]};
  AccessTools.Method(editor.GetType(),"Render").Invoke(editor,null);
  AccessTools.Method(editor.GetType(),"Preview").Invoke(editor,null);
  Check(!Field<Button>(editor,"_issue").Visible,"Unlimited damage preview");
  AccessTools.Method(editor.GetType(),"Save").Invoke(editor,null);
  var stored=ModularRuntime.Draft.Cards.Single(c=>c.Id==selected);
  var growth=stored.Effects.Single().Numbers["amount"];
  Check(stored.MaximumUpgradeLevel==null && growth.At(0)==1 && growth.At(1)==21 && growth.At(10)==201,"Saved unlimited growth");
  Check(growth.At(107374182)==2147483641m && growth.At(107374183)==int.MaxValue && growth.At(int.MaxValue)==int.MaxValue,"Damage saturates at first overflowing upgrade");
  var sharePanel=new ModularProfilesOverlay(editor);parent.AddChild(sharePanel);
  Field<LineEdit>(sharePanel,"_name").Text="方案码测试";Field<TextEdit>(sharePanel,"_description").Text="自定义规则\n分享说明🎴";
  // Exercise export of the unsaved editor draft and metadata, not only the stored configuration.
  Field<LineEdit>(editor,"_name").Text="尚未保存的分享牌";
  var activeId=ModularRuntime.Profiles.SelectedId;var beforeShare=ConfigurationJson.Write(ModularRuntime.Profiles);
  var shareCode=sharePanel.ExportProfileCode();var shareDocument=ConfigurationJson.Read<ConfigurationProfileDocument>(ProfileShareCode.Decode(shareCode));
  Check(shareDocument.Name=="方案码测试"&&shareDocument.Description=="自定义规则\n分享说明🎴"&&shareDocument.Configuration.Cards.Single(c=>c.Id==selected).Name=="尚未保存的分享牌","Share unsaved metadata and card draft");
  Check(ConfigurationJson.Write(ModularRuntime.Profiles)==beforeShare,"Share export leaves library unchanged");
  var importButton=sharePanel.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="粘贴方案码");
  importButton.EmitSignal(Button.SignalName.Pressed);
  var codeDialog=sharePanel.GetNode<ConfirmationDialog>("ProfileCodeImport");
  var codeInput=codeDialog.FindChildren("*","TextEdit",true,false).OfType<TextEdit>().Single();
  codeInput.Text="BC1."+new string('A',16000);
  await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
  await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
  var bar=codeInput.GetVScrollBar();
  Check(bar.IsVisibleInTree()&&bar.Size.X>=16&&bar.MaxValue>bar.Page,"Long unbroken code has a visible scrollbar");
  bar.Value=bar.MaxValue;
  Check(codeInput.ScrollVertical>0,"Dragging the scrollbar moves through the code");
  codeInput.Text=shareCode[..^8];codeDialog.EmitSignal(ConfirmationDialog.SignalName.Confirmed);
  Check(codeDialog.Visible&&ConfigurationJson.Write(ModularRuntime.Profiles)==beforeShare&&codeDialog.FindChildren("Error","Label",true,false).OfType<Label>().Single().Text.StartsWith("导入失败"),"Truncated code stays editable without mutating profiles");
  codeInput.Text=shareCode;codeDialog.EmitSignal(ConfirmationDialog.SignalName.Confirmed);
  var importedShare=ModularRuntime.Profiles.Profiles.Single(p=>p.Name=="方案码测试");
  Check(ModularRuntime.Profiles.SelectedId==activeId&&ConfigurationJson.Write(importedShare.Configuration)==ConfigurationJson.Write(shareDocument.Configuration),"Code dialog creates new exact profile without loading");
  sharePanel.ImportProfileCode(shareCode);
  Check(ModularRuntime.Profiles.Profiles.Count(p=>p.Name.StartsWith("方案码测试"))==2,"Duplicate sharing code creates another profile");
  ModularRuntime.Start("share-locked");var activeFingerprint=ModularRuntime.Active!.Fingerprint;
  sharePanel.ImportProfileCode(shareCode);
  Check(ModularRuntime.Active.Fingerprint==activeFingerprint&&ModularRuntime.Profiles.SelectedId==activeId,"Code import cannot switch an active run");
  ModularRuntime.End();
  var sharePath=System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("TEMP")!,"share-code.txt");System.IO.File.WriteAllText(sharePath,shareCode);
  GD.Print($"SHARE CODE: {shareCode.Length} characters for {shareDocument.Configuration.Cards.Count} cards.");
  if(OS.GetCmdlineUserArgs().Contains("--paint-export")){
    var painter=new CardPainter();var model=ModularRuntime.Draft.Cards.First(c=>c.Replaces=="CARD.FIGHT_ME");
    var art=new Dictionary<string,Image>();painter.Open(editor,model,"与我一战！",art);
    await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
    var preview=Field<TextureRect>(painter,"_preview");var face=Field<SubViewport>(painter,"_face");
    var pos=painter.PreviewPoint(new Vector2(80,80));
    preview.EmitSignal(Control.SignalName.GuiInput,new InputEventMouseButton{Position=pos,ButtonIndex=MouseButton.Left,Pressed=true});
    Check(art[model.Id].GetPixel(80,80).R>0.8f,"Brush writes to drawing surface");
    var path=System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("TEMP")!,"绘制测试.png");
    Check(await painter.SaveImage(path)==Error.Ok,"Export PNG");
    using var image=Image.LoadFromFile(path);
    Check(image.GetWidth()==720 && image.GetHeight()==1000,"PNG dimensions and brush pixel");
    painter.QueueFree();
  }
  parent.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
  GD.Print($"PASS: {count} historical profile UI checks.");
 }
}




