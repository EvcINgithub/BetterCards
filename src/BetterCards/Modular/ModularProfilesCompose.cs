using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;

internal sealed partial class ModularProfilesOverlay
{
    private void ShowComposition()
    {
        if(_selected==null)return;
        try{
            var baseline=ConfigurationJson.Read<ConfigurationProfileDocument>(ExportSelectedProfile());
            var library=ModularRuntime.Profiles;
            var dialog=new ConfirmationDialog{Name="ProfileComposition",Title="按角色拼接 · 保存为新方案",OkButtonText="保存为新方案",CancelButtonText="取消",DialogHideOnOk=false};
            var body=new VBoxContainer();dialog.AddChild(body);
            body.AddChild(new Label{Text="基准方案："+baseline.Name+"\n将来源方案中勾选的角色/分类整体复制到基准底版，替换对应部分（配套衍生牌会一并复制）。",AutowrapMode=TextServer.AutowrapMode.WordSmart});
            var source=new OptionButton{Name="Source"};body.AddChild(source);
            foreach(var profile in library.Profiles){source.AddItem(profile.Name);source.SetItemMetadata(source.ItemCount-1,profile.Id);}
            source.Select(Math.Max(0,library.Profiles.FindIndex(p=>p.Id!=_selected)));
            var choices=new GridContainer{Columns=3};body.AddChild(choices);var checks=new List<(string Section,CheckBox Box)>();
            for(int i=0;i<ProfileComposition.Sections.Length;i++){var box=new CheckBox{Text=ProfileComposition.Labels[i],Name=ProfileComposition.Sections[i]};choices.AddChild(box);checks.Add((ProfileComposition.Sections[i],box));}
            var name=new LineEdit{Name="ProfileName",Text=(baseline.Name.Length>30?baseline.Name[..30]:baseline.Name)+" 混搭",MaxLength=40};body.AddChild(name);
            var description=new TextEdit{Name="Description",PlaceholderText="方案描述",CustomMinimumSize=new Vector2(0,95),WrapMode=TextEdit.LineWrappingMode.Boundary};body.AddChild(description);
            var info=new Label{Name="Preview",AutowrapMode=TextServer.AutowrapMode.WordSmart};body.AddChild(info);
            CardConfiguration? result=null;string automatic="";
            void Preview(){
                result=null;
                try{
                    var id=source.GetItemMetadata(source.Selected).AsString();var from=library.Profiles.Single(p=>p.Id==id);
                    var fromConfig=id==library.SelectedId&&GodotObject.IsInstanceValid(_editor)?_editor!.CaptureProfileDraft():from.Configuration;
                    var selected=checks.Where(p=>p.Box.ButtonPressed).Select(p=>p.Section).ToHashSet();
                    result=ProfileComposition.Compose(baseline.Configuration,fromConfig,selected);
                    var labels=string.Join("、",checks.Where(p=>p.Box.ButtonPressed).Select(p=>p.Box.Text));
                    var next=$"底版：{baseline.Name}；{labels}来自「{from.Name}」。";
                    if(description.Text==automatic||description.Text.Length==0)description.Text=next;automatic=next;
                    info.Text=$"新方案共 {result.Cards.Count} 张牌；所选分类将整体替换为来源方案的内容（含删牌与自定义牌）。\n保存后需手动加载，不会改动底版、来源方案及当前对局。";
                }catch(Exception ex){info.Text=ex.Message;}
                dialog.GetOkButton().Disabled=result==null;
            }
            source.ItemSelected+=_=>Preview();foreach(var (_,box) in checks)box.Toggled+=_=>Preview();
            dialog.Confirmed+=()=>{
                Preview();if(result==null)return;
                try{var id=ModularRuntime.CreateProfile(name.Text,result,description.Text);Refresh(id);_status.Text="已保存拼接方案「"+name.Text+"」，请在方案列表中选中后手动加载。";dialog.QueueFree();}
                catch(Exception ex){info.Text="未保存："+ex.Message;}
            };
            AddChild(dialog);dialog.Canceled+=()=>dialog.QueueFree();Preview();dialog.PopupCenteredClamped(new Vector2I(880,560),.9f);
        }catch(Exception ex){_status.Text="无法拼接："+ex.Message;}
    }
}
