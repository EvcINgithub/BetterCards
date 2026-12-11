using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;

/// <summary>Profile metadata and loading live separately from the card editor.</summary>
internal sealed partial class ModularProfilesOverlay:Control
{
    public override void _Process(double delta){WorkshopUi.Fit(this);UpdateLoadButton();}
    private readonly ItemList _profiles=new(){SizeFlagsVertical=SizeFlags.ExpandFill};
    private readonly LineEdit _name=new(){MaxLength=40,SizeFlagsHorizontal=SizeFlags.ExpandFill};
    private readonly TextEdit _description=new(){PlaceholderText="记录方案的玩法、修改内容或适用场景……",SizeFlagsVertical=SizeFlags.ExpandFill,WrapMode=TextEdit.LineWrappingMode.Boundary};
    private readonly Label _info=new(),_current=new(),_status=new(){AutowrapMode=TextServer.AutowrapMode.WordSmart};
    private readonly LineEdit _search=new(){PlaceholderText="搜索名称、版本或描述",ClearButtonEnabled=true};
    private readonly Label _matches=new();
    private readonly List<(string Id,string Name,string Description)> _entries=[];
    private string _activeId="";
    private readonly Button _load=new(){Text="加载此方案"};
    private string? _selected;
    private readonly ModularEditorOverlay? _editor;
    internal static void Open(Control parent)
    {
        if(!ModularRuntime.Ready||parent.GetNodeOrNull<Control>("BetterCardsProfiles")!=null)return;
        var editor=parent.GetNodeOrNull<ModularEditorOverlay>("BetterCardsModuleEditor");
        var screen=new ModularProfilesOverlay(editor){Name="BetterCardsProfiles"};parent.AddChild(screen);screen.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }
    internal ModularProfilesOverlay(ModularEditorOverlay? editor=null){_editor=editor;Build();Refresh(ModularRuntime.Profiles.SelectedId);}
    public override void _UnhandledKeyInput(InputEvent e){if(e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape} && !FindChildren("*","Window",true,false).OfType<Window>().Any(w=>w.Visible)){Close();GetViewport().SetInputAsHandled();}}
    private void Build()
    {
        ZIndex=220;Theme=CardEditorOverlay.CreateTheme();
        var background=new ColorRect{Color=new Color("#181C24"),MouseFilter=MouseFilterEnum.Stop,Material=ModularEditorOverlay.StoneMaterial()};AddChild(background);background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var margin=new MarginContainer();AddChild(margin);margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);foreach(var side in new[]{"left","right","top","bottom"})margin.AddThemeConstantOverride("margin_"+side,24);
        var layout=new VBoxContainer();margin.AddChild(layout);layout.AddThemeConstantOverride("separation",8);
        var header=new HBoxContainer();layout.AddChild(header);
        var title=new Label{Text="配置方案 · 管理与加载",SizeFlagsHorizontal=SizeFlags.ExpandFill};title.AddThemeFontSizeOverride("font_size",28);
        title.AddThemeFontOverride("font",WorkshopUi.Font(true));title.AddThemeColorOverride("font_color",new Color("#F2C94C"));header.AddChild(title);
        Button(header,"导入方案",()=>ChooseProfileFile(true));Button(header,"粘贴方案码",ShowCodeImport);Button(header,"返回",Close);
        layout.AddChild(_current);
        _current.TooltipText=WorkshopUi.Notice;
        var sharing=new HFlowContainer();layout.AddChild(sharing);
        sharing.AddChild(new Label{Text="分享"});Button(sharing,"复制完整码",CopyProfileCode);Button(sharing,"复制精简码",CopyDeltaCode);Button(sharing,"导出 JSON",()=>ChooseProfileFile(false));
        sharing.AddChild(new VSeparator());sharing.AddChild(new Label{Text="工具"});
        Button(sharing,"按角色拼接",ShowComposition);
        Button(sharing,"检查牌池",CheckPoolCompatibility);
        Button(sharing,"联机说明",()=>{var info=new AcceptDialog{Title="联机与历史效果说明",DialogText=WorkshopUi.MultiplayerWarning};AddChild(info);info.Confirmed+=info.QueueFree;info.Canceled+=info.QueueFree;info.PopupCenteredClamped(new Vector2I(740,260),.9f);});
        var backup=new MenuButton{Text="备份与卡图 ▾"};sharing.AddChild(backup);
        var menu=backup.GetPopup();foreach(var text in new[]{"导出全库备份 ZIP","导入全库备份 ZIP","导入旧目录方案库","导入卡图包","导出所选卡图包","打开方案文件夹","整理闲置卡图"})menu.AddItem(text);
        menu.IdPressed+=id=>{switch(id){case 0:BackupFile(false);break;case 1:BackupFile(true);break;case 2:BackupFile(true,true);break;case 3:ChooseArtPack(true);break;case 4:ChooseArtPack(false);break;case 5:WorkshopStorage.OpenFolder(System.IO.Path.GetDirectoryName(ModularRuntime.ProfilesPath)!,message=>_status.Text=message);break;case 6:ReviewUnusedArt();break;}};
        WorkshopUi.AddScale(sharing);
        layout.AddChild(new Label{Text="说明：导入均会创建新方案（不覆盖现有方案）；联机自动同步房主规则，自定义卡图仅在本地加载，缺图时显示默认图。",AutowrapMode=TextServer.AutowrapMode.WordSmart});
        var columns=new HSplitContainer{SplitOffset=350,SizeFlagsVertical=SizeFlags.ExpandFill};layout.AddChild(columns);
        var left=new VBoxContainer{CustomMinimumSize=new Vector2(300,0)};columns.AddChild(left);
        left.AddChild(_search);left.AddChild(_matches);left.AddChild(_profiles);
        _search.TextChanged+=_=>FilterProfiles();
        _search.TextSubmitted+=_=>{if(_profiles.ItemCount>0){_profiles.Select(0);Choose(0);_profiles.GrabFocus();}};
        var management=new HBoxContainer();left.AddChild(management);Button(management,"复制所选",Duplicate);Button(management,"删除所选",Delete);
        var right=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};columns.AddChild(right);right.AddThemeConstantOverride("separation",6);
        right.AddChild(new Label{Text="方案名称"});right.AddChild(_name);right.AddChild(_info);
        right.AddChild(new Label{Text="方案描述"});right.AddChild(_description);
        _description.CustomMinimumSize=new Vector2(0,90);_description.TooltipText="名称与描述仅属于方案说明（不影响存档匹配），切换条目或返回时自动保存。";
        var metadata=new HBoxContainer();right.AddChild(metadata);Button(metadata,"保存名称与描述",()=>SaveDetails());Button(metadata,"撤销说明修改",ShowSelected);
        var actions=new HBoxContainer{CustomMinimumSize=new(0,50)};layout.AddChild(actions);actions.AddChild(_load);_load.Modulate=new("#F2C94C");_load.Pressed+=LoadSelected;
        _load.Disabled=ModularRuntime.Active!=null;
        if(_editor!=null)_load.Text="保存当前草稿并加载";
        actions.AddChild(new Label{Text=ModularRuntime.Active!=null?"对局进行中已锁定当前配置，请返回主菜单后再切换方案。":"加载后用于后续新局；继续旧存档时将自动检查方案是否匹配。",SizeFlagsHorizontal=SizeFlags.ExpandFill,AutowrapMode=TextServer.AutowrapMode.WordSmart});
        layout.AddChild(_status);_profiles.ItemSelected+=Choose;
    }
    private static void Button(Container parent,string text,Action action){var button=new Button{Text=text};button.Pressed+=action;parent.AddChild(button);}
    private void Refresh(string? selected=null)
    {
        var library=ModularRuntime.Profiles;_entries.Clear();_activeId=library.SelectedId;
        foreach(var profile in library.Profiles)_entries.Add((profile.Id,profile.Name,profile.Description));
        _selected=selected??library.SelectedId;
        _search.Text="";FilterProfiles();
        _current.Text="当前已加载："+ModularRuntime.SelectedProfileName+" · 适用游戏 "+BetterCards.Core.CardConfiguration.CurrentRuntime;
        ShowSelected();
        if(ModularRuntime.StartupProfileNotice is {} notice)_status.Text=notice;
    }
    private void FilterProfiles()
    {
        _profiles.Clear();
        var terms=ModularEditorOverlay.SearchTerms(_search.Text);
        foreach(var entry in _entries){
            if(!ModularEditorOverlay.Matches(WorkshopSearch.Index(entry.Name+" "+entry.Description),terms))continue;
            int i=_profiles.AddItem((entry.Id==_activeId?"◆ 已加载 · ":"")+entry.Name);
            _profiles.SetItemTooltip(i,entry.Name+"\n"+entry.Description);_profiles.SetItemMetadata(i,entry.Id);if(entry.Id==_selected)_profiles.Select(i);
        }
        _matches.Text=_profiles.ItemCount==0?"没有匹配的方案":$"{_profiles.ItemCount} 个方案";
    }
    private void ShowSelected()
    {
        if(_selected==null)return;
        var profile=ModularRuntime.Profiles.Profiles.Single(p=>p.Id==_selected);
        _name.Text=profile.Name;_description.Text=profile.Description;
        _info.Text=$"适用游戏 {BetterCards.Core.CardConfiguration.CurrentRuntime} · 共 {profile.Configuration.Cards.Count} 张牌 · 全部解锁";
        var blocked=ModularRuntime.ProfileBlockReason(profile.Configuration);
        _load.Disabled=ModularRuntime.Active!=null||blocked!=null;
        _load.TooltipText=blocked??"";
        _info.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        var dependencies=profile.Configuration.Cards.SelectMany(c=>c.Effects).Where(e=>e.Extension!=null).Select(e=>e.Extension!).Distinct().Select(e=>e.Id+" "+e.Version);
        if(dependencies.Any())_info.Text+="\n扩展依赖："+string.Join("、",dependencies);
        if(blocked!=null)_info.Text+="\n不可加载："+blocked;
    }
    private bool SaveDetails()
    {
        if(_selected==null)return true;
        try{
            var profile=ModularRuntime.Profiles.Profiles.Single(p=>p.Id==_selected);
            if(profile.Name!=_name.Text.Trim()||profile.Description!=_description.Text)ModularRuntime.UpdateProfileDetails(_selected,_name.Text,_description.Text);
            int entry=_entries.FindIndex(p=>p.Id==_selected);
            if(entry>=0)_entries[entry]=(_selected,_name.Text.Trim(),_description.Text);
            FilterProfiles();
            _current.Text="当前已加载："+ModularRuntime.SelectedProfileName+" · 适用游戏 "+BetterCards.Core.CardConfiguration.CurrentRuntime;
            if(GodotObject.IsInstanceValid(_editor))_editor!.RefreshScope();
            _status.Text="方案名称与描述已保存（不会影响旧存档匹配）。";return true;
        }catch(Exception ex){_status.Text="说明未保存："+ex.Message;return false;}
    }
    private void Choose(long index)
    {
        if(index<0||index>=_profiles.ItemCount)return;
        var chosen=_profiles.GetItemMetadata((int)index).AsString();
        if(!SaveDetails()){
            for(var i=0;i<_profiles.ItemCount;i++)if(_profiles.GetItemMetadata(i).AsString()==_selected)_profiles.Select(i);return;
        }
        _selected=chosen;FilterProfiles();ShowSelected();
    }
    private void UpdateLoadButton()
    {
        if(_selected==null)return;
        bool same=_selected==ModularRuntime.Profiles.SelectedId;
        bool dirty=GodotObject.IsInstanceValid(_editor)&&_editor!.HasUnsavedChanges;
        _load.Text=same?(dirty?"保存当前草稿":"此方案已加载"):GodotObject.IsInstanceValid(_editor)?"保存当前草稿并加载":"加载此方案";
        _load.Disabled=ModularRuntime.Active!=null||_load.TooltipText.Length>0||(same&&!dirty);
    }
    private void LoadSelected()
    {
        try{
            if(ModularRuntime.Active!=null)throw new InvalidOperationException("对局进行中无法切换方案，请先保存并退回主菜单后再加载。");
            if(!SaveDetails()||_selected==null)return;
            if(GodotObject.IsInstanceValid(_editor))ModularRuntime.SaveDraft(_editor!.CaptureProfileDraft());
            ModularRuntime.SelectProfile(_selected);
            if(GodotObject.IsInstanceValid(_editor))_editor!.ReloadProfile();
            Refresh(_selected);_status.Text="已加载「"+ModularRuntime.SelectedProfileName+"」。返回卡牌工坊即可直接编辑，无需重启游戏。";
        }catch(Exception ex){_status.Text="加载失败："+ex.Message;}
    }
    private void Duplicate()
    {
        if(!SaveDetails()||_selected==null)return;
        try{
            var library=ModularRuntime.Profiles;var source=library.Profiles.Single(p=>p.Id==_selected);
            var stem=source.Name.Length>30?source.Name[..30]:source.Name;var name=stem+" 副本";var n=2;
            while(library.Profiles.Any(p=>p.Name.Equals(name,StringComparison.OrdinalIgnoreCase)))name=stem+" 副本 "+n++;
            var config=source.Id==library.SelectedId&&GodotObject.IsInstanceValid(_editor)?_editor!.CaptureProfileDraft():source.Configuration;
            var id=ModularRuntime.CreateProfile(name,config,source.Description);Refresh(id);
            _status.Text="已复制为新方案（含描述），当前已加载方案保持不变。";
        }catch(Exception ex){_status.Text="复制失败："+ex.Message;}
    }
    private void Delete()
    {
        if(_selected==null||!SaveDetails())return;
        var id=_selected;if(id==ModularRuntime.Profiles.SelectedId){_status.Text="无法删除当前已加载方案，请先切换加载其他方案。";return;}
        var dialog=new ConfirmationDialog{Title="删除方案",DialogText="删除「"+_name.Text+"」及其说明？不会删除已有的游戏存档。",OkButtonText="删除",CancelButtonText="取消"};
        AddChild(dialog);dialog.Confirmed+=()=>{try{ModularRuntime.DeleteProfile(id);Refresh();_status.Text="方案已删除。";}catch(Exception ex){_status.Text=ex.Message;}dialog.QueueFree();};dialog.Canceled+=()=>dialog.QueueFree();dialog.PopupCentered();
    }
    private void Close(){if(SaveDetails())QueueFree();}
    private void CheckPoolCompatibility()
    {
        try{
            var document=ConfigurationJson.Read<ConfigurationProfileDocument>(ExportSelectedProfile());
            var dialog=new AcceptDialog{Name="PoolCompatibilityReport",Title="牌池兼容检查"};
            dialog.AddChild(new RichTextLabel{Text=PoolCompatibility.Report(document.Configuration),CustomMinimumSize=new Vector2(740,430)});
            AddChild(dialog);dialog.Confirmed+=()=>dialog.QueueFree();dialog.Canceled+=()=>dialog.QueueFree();dialog.PopupCenteredClamped(new Vector2I(850,540),.9f);
        }catch(Exception ex){_status.Text="检查失败："+ex.Message;}
    }
}
