using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;

internal sealed partial class ModularEditorOverlay
{
    private void ShowSelectedCardTransfer()
    {
        if(!Capture())return;
        var ids=CardsToCopy();
        if(ids.Count==0){CardOperation("请先选中要复制的卡牌。");return;}
        var source=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(_draft));
        var library=ModularRuntime.Profiles;var sourceName=ModularRuntime.SelectedProfileName;
        var dialog=new ConfirmationDialog{Name="SelectedCardTransfer",Title="复制选中卡牌到新方案",OkButtonText="确认复制并保存为新方案",CancelButtonText="取消",DialogHideOnOk=false};
        var scroll=new ScrollContainer{Name="TransferForm",HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled,FollowFocus=true};
        dialog.AddChild(scroll);
        WorkshopUi.StyleScrollBar(scroll.GetVScrollBar());
        var body=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};
        scroll.AddChild(body);
        body.AddChild(new Label{Text=$"来源方案：{sourceName} · 已选 {ids.Count} 张（包含当前未保存草稿）\n"+string.Join("、",source.Cards.Where(c=>ids.Contains(c.Id)).Select(Title).Take(6))+(ids.Count>6?"……":""),AutowrapMode=TextServer.AutowrapMode.WordSmart});
        body.AddChild(new Label{Text="目标基准方案"});var target=new OptionButton{Name="Target",FitToLongestItem=false,ClipText=true};body.AddChild(target);
        foreach(var profile in library.Profiles){target.AddItem(profile.Name);target.SetItemMetadata(target.ItemCount-1,profile.Id);}
        target.Select(Math.Max(0,library.Profiles.FindIndex(p=>p.Id!=library.SelectedId)));
        var mode=new OptionButton{Name="Mode"};mode.AddItem("覆盖同身份卡牌（目标缺少则新增）");mode.AddItem("另存为独立新牌（保留目标原有卡牌）");body.AddChild(mode);
        var name=new LineEdit{Name="ProfileName",MaxLength=40,PlaceholderText="新方案名称"};body.AddChild(name);
        var description=new TextEdit{Name="Description",PlaceholderText="方案描述",CustomMinimumSize=new Vector2(0,85),WrapMode=TextEdit.LineWrappingMode.Boundary};body.AddChild(description);
        body.AddChild(new Label{Text="仅复制明确选中的卡牌，未选牌与配套衍生牌沿用目标方案；如需一并替换小刀、悲伤等衍生牌，请同时勾选。历史版本效果会随模块保留。",AutowrapMode=TextServer.AutowrapMode.WordSmart});
        var preview=new Label{Name="Preview",AutowrapMode=TextServer.AutowrapMode.WordSmart};body.AddChild(preview);
        SelectedCardTransferResult? transfer=null;string autoName="",autoDescription="";
        void Preview(){
            transfer=null;
            try{
                var id=target.GetItemMetadata(target.Selected).AsString();var profile=library.Profiles.Single(p=>p.Id==id);
                transfer=SelectedCardTransfer.Build(id==library.SelectedId?source:profile.Configuration,source,ids,mode.Selected==1);
                var nextName=(profile.Name.Length>28?profile.Name[..28]:profile.Name)+" 选牌合并";
                var nextDescription=$"底版：{profile.Name}；从「{sourceName}」复制 {ids.Count} 张选中卡牌。";
                if(name.Text==autoName||name.Text.Length==0)name.Text=nextName;autoName=nextName;
                if(description.Text==autoDescription||description.Text.Length==0)description.Text=nextDescription;autoDescription=nextDescription;
                preview.Text=$"预计覆盖 {transfer.Replaced} 张、新增 {transfer.Added} 张；生成的新方案共 {transfer.Configuration.Cards.Count} 张牌。"+
                    (transfer.Replaced>0?"\n对应卡牌："+string.Join("、",transfer.ReplacedNames.Take(8))+(transfer.Replaced>8?"……":""):"")+
                    (mode.Selected==1?"\n另存的独立新牌不会自动加入初始牌组。":"\n按卡牌内部身份匹配，同名但独立的自定义卡牌不会被误覆盖。")+"\n保存后需手动加载，来源方案与目标方案均不受影响。";
            }catch(Exception ex){preview.Text="无法合并："+ex.Message;}
            dialog.GetOkButton().Disabled=transfer==null;
        }
        target.ItemSelected+=_=>Preview();mode.ItemSelected+=_=>Preview();
        dialog.Confirmed+=()=>{
            if(transfer==null)return;
            try{ModularRuntime.CreateProfile(name.Text,transfer.Configuration,description.Text);CardOperation($"已复制 {ids.Count} 张到新方案「{name.Text.Trim()}」。","可在「配置方案」中加载。");dialog.QueueFree();}
            catch(Exception ex){preview.Text="未保存："+ex.Message;}
        };
        AddChild(dialog);dialog.Canceled+=()=>dialog.QueueFree();Preview();dialog.PopupCenteredClamped(new Vector2I(900,620),.9f);
    }
}
