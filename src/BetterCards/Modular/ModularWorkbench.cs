using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;

internal sealed partial class ModularEditorOverlay
{
    private readonly HBoxContainer _workColumns=new(){SizeFlagsVertical=SizeFlags.ExpandFill};
    private readonly PanelContainer _previewPanel=new(){CustomMinimumSize=new(320,0)};
    private readonly WorkshopCardPreview _liveCard=new();
    private readonly Label _previewInfo=new(){AutowrapMode=TextServer.AutowrapMode.WordSmart};
    private readonly Label _dirtyLabel=new();
    private readonly Label _toast=new(){MouseFilter=MouseFilterEnum.Ignore,Visible=false};
    private readonly Button _issue=new(){Visible=false,Alignment=HorizontalAlignment.Left,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis};
    private readonly Button _drawerButton=new(){Text="看卡面"};
    private readonly Label _compactDescription=new(){TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,MouseFilter=MouseFilterEnum.Pass};
    private readonly HFlowContainer _batchBar=new(){Visible=false};
    private readonly Label _selectionCount=new();
    private readonly HBoxContainer _listFeedback=new(){Visible=false,CustomMinimumSize=new(0,42)};
    private readonly Label _operationMessage=new(){SizeFlagsHorizontal=SizeFlags.ExpandFill,AutowrapMode=TextServer.AutowrapMode.WordSmart,MaxLinesVisible=2,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,MouseFilter=MouseFilterEnum.Pass};
    private Button _undoDelete=null!;
    private readonly Dictionary<string,Button> _typeButtons=new();
    private readonly Label _compactSummary=new(){AutowrapMode=TextServer.AutowrapMode.WordSmart};
    private readonly ScrollContainer _editScroll=new(){SizeFlagsVertical=SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};
    private string _savedJson="",_typeFilter="Any",_lastStatus="";
    private bool _building,_pendingPreview,_drawerOpen,_wide, _inputChanged, _draftDirty;
    private double _debounce,_toastTime;
    private Control? _issueControl;
    private Button? _previewCollapse;
    internal bool HasUnsavedChanges=>_inputChanged||_draftDirty;
    private static readonly Dictionary<string,Texture2D> TypeIcons=new();
    private static Texture2D TypeIcon(string type){if(TypeIcons.TryGetValue(type,out var cached))return cached;using var image=Image.CreateEmpty(10,18,false,Image.Format.Rgba8);image.Fill(SemanticColor(type));return TypeIcons[type]=ImageTexture.CreateFromImage(image);}
    private static string TypeBadge(string type)=>type switch{"Attack"=>"攻","Skill"=>"技","Power"=>"能","Curse"=>"咒","Status"=>"态",_=>"任"};
    private void BuildWorkbench()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);ZIndex=200;Theme=CardEditorOverlay.CreateTheme();
        var bg=new ColorRect{Color=new("#181C24"),Material=StoneMaterial()};AddChild(bg);bg.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var margin=new MarginContainer();AddChild(margin);margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        foreach(var side in new[]{"left","right","top","bottom"})margin.AddThemeConstantOverride("margin_"+side,20);
        var layout=new VBoxContainer();margin.AddChild(layout);
        var header=new HBoxContainer();layout.AddChild(header);
        var title=new Label{Text="BetterCards · 卡牌工坊",SizeFlagsHorizontal=SizeFlags.ExpandFill};title.AddThemeFontOverride("font",WorkshopUi.Font(true));title.AddThemeFontSizeOverride("font_size",28);title.Modulate=new("#F2C94C");header.AddChild(title);
        header.AddChild(_dirtyLabel);
        Button(header,"配置方案",()=>ModularProfilesOverlay.Open(GetParent<Control>()));
        var files=new MenuButton{Text="导入 / 导出 ▾"};header.AddChild(files);files.GetPopup().AddItem("导入为新方案");files.GetPopup().AddItem("导出当前草稿");files.GetPopup().IdPressed+=id=>ChooseConfigurationFile(id==0);
        WorkshopUi.AddScale(header);
        var save=Button(header,"保存方案",Save);save.Modulate=new("#F2C94C");Button(header,"关闭",RequestClose);
        var scopeRow=new HBoxContainer();layout.AddChild(scopeRow);_scope.SizeFlagsHorizontal=SizeFlags.ExpandFill;scopeRow.AddChild(_scope);RefreshScope();
        Button(scopeRow,"? 兼容说明",()=>{var d=new AcceptDialog{Title="兼容说明",DialogText=WorkshopUi.Notice};AddChild(d);d.Confirmed+=d.QueueFree;d.Canceled+=d.QueueFree;d.PopupCenteredClamped(new(660,220),.9f);}).TooltipText=WorkshopUi.Notice;
        layout.AddChild(_workColumns);_workColumns.AddThemeConstantOverride("separation",14);
        var left=new VBoxContainer{CustomMinimumSize=new(240,0)};_workColumns.AddChild(left);
        left.AddChild(_search);_poolFilter=Options(["Any",..Pools],"Any",["全部牌池",..PoolLabels]);left.AddChild(_poolFilter);
        var types=new HFlowContainer();left.AddChild(types);
        foreach(var (key,label) in new[]{("Any","全部"),("Attack","攻"),("Skill","技"),("Power","能")}){
            var button=new Button{Text=label,ToggleMode=true,ButtonPressed=key==_typeFilter};
            _typeButtons.Add(key,button);
            types.AddChild(button);
            button.Pressed+=()=>{
                if(!Capture()){button.SetPressedNoSignal(key==_typeFilter);return;}
                SetTypeFilter(key);
                RefreshCards();
            };
        }
        var tools=new HFlowContainer();left.AddChild(tools);Button(tools,"+ 新增",AddCard);_deleteButton=Button(tools,"删除",DeleteCard);tools.AddChild(_batchMode);
        var copies=new HBoxContainer();left.AddChild(copies);
        Button(copies,"复制到本方案",CopyCard).TooltipText="在本方案草稿中创建独立副本";
        Button(copies,"复制到其他方案",ShowSelectedCardTransfer).TooltipText="选择目标底版，合并后保存为新方案";
        left.AddChild(_batchBar);
        Button(_batchBar,"全选结果",SelectVisibleCards);Button(_batchBar,"取消选择",()=>{_cards.DeselectAll();UpdateSelectionCount();});
        Button(_batchBar,"批量修改",ShowBatchEdit);Button(_batchBar,"删除选中",ConfirmBatchDelete);
        var counts=new HBoxContainer();left.AddChild(counts);_cardCount.SizeFlagsHorizontal=SizeFlags.ExpandFill;counts.AddChild(_cardCount);counts.AddChild(_selectionCount);
        left.AddChild(_cards);_cards.SizeFlagsVertical=SizeFlags.ExpandFill;_cards.CustomMinimumSize=new(240,0);
        left.AddChild(_listFeedback);_listFeedback.AddChild(_operationMessage);_undoDelete=Button(_listFeedback,"撤销删除",UndoDelete);
        _batchMode.Toggled+=v=>{
            _cards.SelectMode=v?ItemList.SelectModeEnum.Multi:ItemList.SelectModeEnum.Single;
            _cards.DeselectAll();
            var row=_visible.FindIndex(c=>c.Id==_selected);
            if(!v&&row>=0)_cards.Select(row);
            _batchBar.Visible=v;_deleteButton.Visible=!v;UpdateSelectionCount();
        };
        _cards.ItemSelected+=Select;_cards.MultiSelected+=(index,selected)=>{if(selected)Select(index);UpdateSelectionCount();};
        _search.TextChanged+=_=>{if(!_building&&Capture())RefreshCards();};_search.TextSubmitted+=_=>{if(_visible.Count>0){_cards.Select(0);Select(0);_cards.GrabFocus();}};
        _poolFilter.ItemSelected+=_=>{if(Capture())RefreshCards();};
        var middle=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};_workColumns.AddChild(middle);
        var summary=new HBoxContainer();middle.AddChild(summary);_compactSummary.SizeFlagsHorizontal=SizeFlags.ExpandFill;summary.AddChild(_compactSummary);summary.AddChild(_drawerButton);_drawerButton.Pressed+=()=>{_drawerOpen=!_drawerOpen;LayoutPreview();};
        middle.AddChild(_compactDescription);
        var navigation=new HFlowContainer();middle.AddChild(navigation);
        BuildSectionNavigation(navigation);
        Button(navigation,"+ 添加效果",ShowModuleChooser);
        middle.AddChild(_issue);_issue.Modulate=new("#E85A5C");_issue.Pressed+=FocusIssue;
        middle.AddChild(_editScroll);_editScroll.AddChild(_details);_details.SizeFlagsHorizontal=SizeFlags.ExpandFill;
        _details.AddThemeConstantOverride("separation",16);
        BuildLivePreview();_workColumns.AddChild(_previewPanel);
        _status.MaxLinesVisible=2;_status.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;layout.AddChild(_status);
        AddChild(_toast);_toast.AddThemeStyleboxOverride("normal",new StyleBoxFlat{BgColor=new("#182E18"),ContentMarginLeft=10,ContentMarginRight=10,ContentMarginTop=6,ContentMarginBottom=6});_toast.ZIndex=11;_toast.AddThemeColorOverride("font_color",new("#52C44B"));
        AddChild(_modulePicker);_modulePicker.Hide();
        _savedJson=ConfigurationJson.Write(_draft);RefreshCards();if(_visible.Count>0){_cards.Select(0);Select(0);}else Render();
    }
    private void BuildLivePreview()
    {
        var box=new VBoxContainer();_previewPanel.AddChild(box);
        var heading=new HBoxContainer();box.AddChild(heading);heading.AddChild(new Label{Text="实时卡面预览",SizeFlagsHorizontal=SizeFlags.ExpandFill});_previewCollapse=Button(heading,"收起",()=>{_drawerOpen=false;LayoutPreview();});
        var levels=new HBoxContainer();box.AddChild(levels);levels.AddChild(new Label{Text="升级"});_previewLevel.CustomMinimumSize=new(85,0);levels.AddChild(_previewLevel);_previewLevel.ValueChanged+=_=>QueuePreview();
        Button(levels,"+0",()=>_previewLevel.Value=0);Button(levels,"+1",()=>_previewLevel.Value=Math.Min(1,_previewLevel.MaxValue));
        box.AddChild(_liveCard);_liveCard.GuiInput+=e=>{if(e is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true,DoubleClick:true})ShowCardArt();};
        _previewInfo.AddThemeFontSizeOverride("font_size",14);box.AddChild(_previewInfo);Button(box,"更换 / 绘制卡图",ShowCardArt);
        var note=new Label{Text="非战斗预览 · 动态值以战斗为准",TooltipText="工坊不模拟手牌、敌人血量等实际战斗条件。"};note.AddThemeFontSizeOverride("font_size",13);box.AddChild(note);
        var restore=new HBoxContainer();box.AddChild(restore);Button(restore,"撤销此牌修改",RestoreCard);Button(restore,"从底版恢复",RestoreFromBase);
    }
    private void BindEditingSignals(Node parent)
    {
        foreach(var node in parent.GetChildren()){
            if(node is SpinBox number){number.ValueChanged+=_=>Edited();number.GetLineEdit().TextChanged+=_=>Edited();}
            else if(node is LineEdit text)text.TextChanged+=_=>Edited();
            else if(node is OptionButton option)option.ItemSelected+=_=>Edited();
            else if(node is CheckBox check)check.Toggled+=_=>Edited();
            BindEditingSignals(node);
        }
    }
    private void Edited(){if(_building)return;_inputChanged=true;QueuePreview();}
    private void QueuePreview(){_pendingPreview=true;_debounce=.15;}
    private void UpdateSelectionCount(){_selectionCount.Text=_batchMode.ButtonPressed?$"已选 {_cards.GetSelectedItems().Length} 张":"";}
    private void CardOperation(string message,string detail="")
    {
        _operationMessage.Text=message;_operationMessage.TooltipText=message+detail;
        _undoDelete.Visible=_deleted.Count>0;_listFeedback.Visible=true;
        _toast.Hide();_status.Text=message+detail;
    }
    private void SetTypeFilter(string key)
    {
        _typeButtons[_typeFilter].SetPressedNoSignal(false);
        _typeFilter=key;
        _typeButtons[key].SetPressedNoSignal(true);
    }
    private void UpdateWorkshop(double delta)
    {
        WorkshopUi.Fit(this);LayoutPreview();
        if(_pendingPreview && (_debounce-=delta)<=0){_pendingPreview=false;RefreshLivePreview();}
        _dirtyLabel.Text=HasUnsavedChanges?"● 未保存":"已保存";_dirtyLabel.Modulate=new(HasUnsavedChanges?"#E6A23C":"#AAA18F");
        if(_lastStatus!=_status.Text){_lastStatus=_status.Text;_status.TooltipText=_status.Text;if(_lastStatus!=_operationMessage.TooltipText&&(_lastStatus.StartsWith("已")||_lastStatus.StartsWith("方案已"))){_toast.Text=_lastStatus.Split('\n')[0];if(_toast.Text.Length>42)_toast.Text=_toast.Text[..42]+"…";_toast.Visible=true;_toastTime=3;}}
        if(_toast.Visible){_toastTime-=delta;_toast.Position=new(Math.Max(20,Size.X-Math.Min(_toast.GetMinimumSize().X,Size.X-40)-24),Size.Y-62);if(_toastTime<=0)_toast.Hide();}
    }
    private void LayoutPreview()
    {
        _wide=Size.X>=1500;_drawerButton.Visible=!_wide;_compactDescription.Visible=!_wide&&_selected!=null;
        _drawerButton.Text=_drawerOpen?"收起卡面":"看卡面";
        if(_previewCollapse!=null)_previewCollapse.Visible=!_wide;
        _previewPanel.CustomMinimumSize=new(_wide?340:300,0);_previewPanel.Visible=_wide||_drawerOpen;
    }
    public override void _UnhandledKeyInput(InputEvent e)
    {
        if(GetParent()?.GetNodeOrNull<Control>("BetterCardsProfiles")?.Visible==true || FindChildren("*","Window",true,false).OfType<Window>().Any(w=>w.Visible))return;
        if(e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){if(_drawerOpen){_drawerOpen=false;LayoutPreview();}else RequestClose();GetViewport().SetInputAsHandled();}
    }
    private bool ValidateEditorInputs()
    {
        _issueControl=null;if(_selected==null)return true;
        foreach(var number in _details.FindChildren("*","SpinBox",true,false).OfType<SpinBox>()){
            if(!decimal.TryParse(number.GetLineEdit().Text,System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.CurrentCulture,out var value)||decimal.Truncate(value)!=value){ShowIssue("数值须填写整数。",number);return false;}
            if(value<(decimal)number.MinValue||value>(decimal)number.MaxValue){ShowIssue($"数值须在 {number.MinValue:0}～{number.MaxValue:0} 之间。",number);return false;}
            if(number.Value!=(double)value)number.Value=(double)value;
        }
        foreach(var field in new[]{_startingCopies,_costMin,_costMax,_starMin,_starMax}.Concat(_rows.SelectMany(r=>r.Numbers.Values.SelectMany(n=>new[]{n.Minimum,n.Maximum}).Prepend(r.Through)))){
            if(!string.IsNullOrWhiteSpace(field.Text)&&!long.TryParse(field.Text,out _)){ShowIssue("上下限、数量和截止升级次数必须填写整数。",field);return false;}
        }
        if(!string.IsNullOrWhiteSpace(_startingCopies.Text)&&(!int.TryParse(_startingCopies.Text,out var copies)||copies<0||copies>999)){ShowIssue("初始牌组张数须在 0～999 之间。",_startingCopies);return false;}
        if(string.IsNullOrWhiteSpace(_name.Text)){ShowIssue("请输入卡牌名称。",_name);return false;}
        return true;
    }
    private void ShowIssue(string message,Control? field=null)
    {
        _status.Text="参数需要调整："+message;
        _issue.Text="! "+message.Split('\n')[0]+"  · 点击定位";_issue.TooltipText=message;_issue.Show();_issueControl=field??FindIssueField(message);
        if(field!=null)field.Modulate=new("#E85A5C");
    }
    private Control? FindIssueField(string message)
    {
        var match=System.Text.RegularExpressions.Regex.Match(message,@"第 (\d+) 个动作");
        if(match.Success && int.TryParse(match.Groups[1].Value,out int n)&&n>0&&n<=_rows.Count){
            var row=_rows[n-1];
            foreach(var (key,number) in row.Numbers)if(message.Contains("「"+ParameterLabel(key)+"」")||message.Contains("「"+key+"」"))
                return message.Contains("下限")?number.Minimum:message.Contains("上限")?number.Maximum:number.Base;
            return row.From;
        }
        if(message.Contains("星能"))return message.Contains("下限")?_starMin:message.Contains("上限")?_starMax:_stars;
        if(message.Contains("费用"))return message.Contains("下限")?_costMin:message.Contains("上限")?_costMax:_cost;
        if(message.Contains("初始牌")||message.Contains("starting"))return _startingCopies;
        return _name;
    }
    private void FocusIssue()
    {
        if(_issueControl==null||!GodotObject.IsInstanceValid(_issueControl))return;
        foreach(var section in _sections.Values)if(section.Body.IsAncestorOf(_issueControl))section.Header.ButtonPressed=true;
        for(Node? p=_issueControl.GetParent();p!=null&&p!=_details;p=p.GetParent())if(p is Control c)c.Show();
        _issueControl.GrabFocus();RevealAfterLayout(_issueControl);
    }
    private void RefreshLivePreview()
    {
        if(_building)return;
        _draftDirty=ConfigurationJson.Write(_draft)!=_savedJson;
        if(_selected==null){_liveCard.Hide();_compactDescription.Text="";_compactSummary.Text="请选择或新增一张卡牌";_issue.Hide();return;}
        if(!ValidateEditorInputs()||!Capture()){if(!_issue.Visible)ShowIssue(_status.Text);_previewInfo.Text="当前输入有误，显示上次有效预览。";return;}
        try{
            var card=_draft.Cards.Single(c=>c.Id==_selected);UpdateSectionSummaries(card);var errors=FoolPrototypeCatalog.Modules.Registry.Validate(new(){Cards=[card]});
            if(errors.Count>0)throw new InvalidDataException(string.Join("\n",errors));
            int level=(int)Math.Min(_previewLevel.Value,card.MaximumUpgradeLevel??int.MaxValue);_liveCard.ShowCard(card,level,showSignature:true);_liveCard.Show();
            if(_tags.TryGetValue("Hang",out var hangTag)){
                hangTag.Disabled=ModularCardTags.InheritedHang(card,level);
                hangTag.SetPressedNoSignal(hangTag.Disabled||card.Tags.Contains("Hang"));
            }
            if (_tags.TryGetValue("SovereignBlade", out var bladeTag)) {
                bladeTag.Disabled = ModularCardTags.InheritedBlade(card, level);
                bladeTag.SetPressedNoSignal(bladeTag.Disabled || card.Tags.Contains("SovereignBlade"));
            }
            var rules=PlainWorkshopText(_liveCard.CardView!.Model!.GetDescriptionForPile(MegaCrit.Sts2.Core.Entities.Cards.PileType.None));
            _compactDescription.Text=rules.ReplaceLineEndings(" ");_compactDescription.TooltipText=rules;
            UpdateEffectComparisons(card);
            var art=card.Artwork?.Asset is {} asset?CardArtStore.Texture(asset)==null?"缺图，使用默认图":"自定义卡图":card.Artwork?.NativeCard!=null?"复用卡图":"默认卡图";
            _previewInfo.Text=art+"\n费用 "+(card.XCost?"X":card.Cost.At(level).ToString())+" · 星能 "+(card.StarXCost?"X":card.StarCost?.At(level).ToString()??"无")+"\n奖励池 "+(card.RewardEligible!=false?"开启":"关闭")+" · 初始 "+(card.StartingCopies?.ToString()??"沿用原牌");
            _compactSummary.Text=card.Name+$" · 预览 +{level} · "+(card.KeywordsAt(level).Contains("Unplayable")?"不能打出":"费用 "+(card.XCost?"X":card.Cost.At(level).ToString()));
            _issue.Hide();if(_status.Text.StartsWith("参数需要调整：")||_status.Text.StartsWith("当前输入有误"))_status.Text="";_inputChanged=false;_draftDirty=ConfigurationJson.Write(_draft)!=_savedJson;ClearFieldTint(_details);
        }catch(Exception ex){ShowIssue(ex.Message);_previewInfo.Text="当前输入有误，显示上次有效预览。";}
    }
    private static void ClearFieldTint(Node parent){foreach(var n in parent.GetChildren()){if(n is LineEdit or SpinBox)((Control)n).Modulate=Colors.White;ClearFieldTint(n);}}
    private void MarkSaved(){_savedJson=ConfigurationJson.Write(_draft);_inputChanged=false;_draftDirty=false;_issue.Hide();RefreshScope();QueuePreview();}
    private void RequestClose()
    {
        _draftDirty=ConfigurationJson.Write(_draft)!=_savedJson;
        if(!HasUnsavedChanges){QueueFree();return;}
        if(GetNodeOrNull<ConfirmationDialog>("UnsavedWorkshop")!=null)return;
        var d=new ConfirmationDialog{Name="UnsavedWorkshop",Title="草稿尚未保存",DialogText="卡牌修改尚未保存到方案。",OkButtonText="保存方案并关闭",CancelButtonText="继续编辑",DialogHideOnOk=false};AddChild(d);
        d.AddButton("放弃草稿并关闭",true,"discard");d.CustomAction+=_=>QueueFree();d.Canceled+=d.QueueFree;
        d.Confirmed+=()=>{Save();if(!HasUnsavedChanges)QueueFree();else d.DialogText="保存未完成，请继续编辑并检查错误。";};d.PopupCenteredClamped(new(620,240),.9f);
    }
}
