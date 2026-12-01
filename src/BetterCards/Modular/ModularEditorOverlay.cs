using System.Globalization;
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Models;
namespace BetterCards.Modular;

internal sealed partial class ModularEditorOverlay:Control
{
    public override void _Process(double delta)=>UpdateWorkshop(delta);
    private Button? _deleteButton;
    private readonly SpinBox _previewLevel=new(){MinValue=0,MaxValue=int.MaxValue,Step=1,Rounded=true,CustomMinimumSize=new(140,0)};
    private CardConfiguration _draft=ModularRuntime.Draft;
    private readonly ItemList _cards=new();
    private readonly LineEdit _search=new(){PlaceholderText="搜索牌名、效果、拼音或首字母",ClearButtonEnabled=true};
    private readonly Label _cardCount=new();
    private readonly Dictionary<string,(ModularCardDefinition Card,string Title,string Search)> _cardIndex=new();
    private string _moduleQuery="";
    private readonly Label _scope=new();
    private readonly Label _status=new(){AutowrapMode=TextServer.AutowrapMode.WordSmart};

    private readonly VBoxContainer _details=new();
    private readonly List<ModularCardDefinition> _visible=[];
    private readonly List<EffectRow> _rows=[];
    private readonly Dictionary<string,CheckBox> _keywords=new(),_tags=new();
    private string? _selected;
    private LineEdit _name=null!,_costMin=null!,_costMax=null!;
    private OptionButton _type=null!,_rarity=null!,_visual=null!,_reward=null!;
    private SpinBox _cost=null!,_costGrowth=null!,_cap=null!;
    private CheckBox _x=null!,_unlimited=null!;
    private CheckBox _rewardEligible=null!;
    private LineEdit _startingCopies=null!;
    private List<(int Index,ModularCardDefinition Card)> _deleted=[];
    private readonly CheckBox _batchMode=new(){Text="批量选择"};
    private OptionButton _poolFilter=null!;
    private SpinBox _stars=null!,_starGrowth=null!;
    private CheckBox _hasStars=null!,_starX=null!;
    private LineEdit _starMin=null!,_starMax=null!;
    private static readonly Dictionary<string,string> ModuleSamples=new();
    private readonly Tree _modulePicker=new(){SizeFlagsHorizontal=SizeFlags.ExpandFill,HideRoot=true,HideFolding=true,ScrollHorizontalEnabled=false};
    private readonly List<(SpinBox Level,OptionButton Keyword,CheckBox Add)> _keywordChanges=[];
    private sealed record NumberRow(SpinBox Base,SpinBox Growth,LineEdit Minimum,LineEdit Maximum,Label Comparison);
    private sealed record EffectRow(EffectDefinition Original,SpinBox From,LineEdit Through,OptionButton Target,Dictionary<string,NumberRow> Numbers,Label Caption);
    private static readonly string[] Keywords=["Exhaust","Retain","Ethereal","Innate","Unplayable","Sly","Eternal"];
    private static readonly string[] KeywordLabels=["消耗","保留","虚无","固有","不能打出","狡黠","永恒"];
    private static readonly string[] Pools=["Fool","Ironclad","Silent","Regent","Necrobinder","Defect","Colorless","Curse","Status","Token","Event"];
    private static readonly string[] PoolLabels=["愚者","铁甲战士","静默猎手","储君","亡灵契约师","故障机器人","无色","诅咒","状态","衍生","事件"];

    internal static void Open(Control parent)
    {
        var existing=parent.GetNodeOrNull<Control>("BetterCardsModuleEditor");if(existing is ModularEditorOverlay open){open.RequestClose();return;}
        if(!ModularRuntime.Ready)return;
        var editor=new ModularEditorOverlay{Name="BetterCardsModuleEditor"};
        parent.AddChild(editor);editor.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }
    internal ModularEditorOverlay(){BuildUi();}
    private void BuildUi()=>BuildWorkbench();
    private static Button Button(Container parent,string text,Action action)
    {var b=new Button{Text=text};b.Pressed+=action;parent.AddChild(b);return b;}
    private static SpinBox Number(decimal value,decimal min=-999999,decimal max=999999)
    {
        var field=new SpinBox{MinValue=(double)min,MaxValue=(double)max,Step=1,Rounded=true,Value=(double)value,CustomMinimumSize=new Vector2(86,0)};
        return field;
    }
    private static decimal ReadNumber(SpinBox field)=>(decimal)field.Value/(field.HasMeta("display_scale")?(decimal)field.GetMeta("display_scale").AsDouble():1);
    private static Control ModeControl(SpinBox field,bool growth)
    {
        var values=growth?new[]{"-1","0","1"}:new[]{"0","1"};
        var labels=growth?new[]{"每级 -1","不变","每级 +1"}:new[]{"关闭","启用"};
        var raw=((int)field.Value).ToString(CultureInfo.InvariantCulture);
        if(!values.Contains(raw)){values=[..values,raw];labels=[..labels,"已设置的升级变化 "+raw];}
        var picker=Options(values,raw,labels);field.Visible=false;picker.AddChild(field);
        picker.ItemSelected+=_=>field.Value=double.Parse(Selected(picker),CultureInfo.InvariantCulture);return picker;
    }
    private static OptionButton Options(string[] values,string selected,string[]? labels=null)
    {
        var picker=new OptionButton();for(var i=0;i<values.Length;i++){picker.AddItem(labels?[i]??values[i]);picker.SetItemMetadata(i,values[i]);}
        picker.Select(Math.Max(0,Array.IndexOf(values,selected)));return picker;
    }
    private static string Selected(OptionButton picker)=>picker.GetItemMetadata(picker.Selected).AsString();
    private void Row(string label,params Control[] controls)
    {
        var row=new HFlowContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};row.AddChild(new Label{Text=label,CustomMinimumSize=new Vector2(128,0)});foreach(var c in controls)row.AddChild(c);
        var parent=_section??_details;
        if(label.Contains("下限")){
            row.Visible=controls.OfType<LineEdit>().Any(l=>l.Text.Length>0);
            var toggle=new Button{Text="高级限制 · "+label,ToggleMode=true,ButtonPressed=row.Visible,Alignment=HorizontalAlignment.Left};parent.AddChild(toggle);toggle.Toggled+=v=>row.Visible=v;
        }
        parent.AddChild(row);
    }
    private void RefreshCards(IReadOnlySet<string>? selectedIds=null)
    {
        if(selectedIds==null && _batchMode.ButtonPressed)selectedIds=SelectedCardIds();
        _visible.Clear();_cards.Clear();
        var terms=SearchTerms(_search.Text);
        var pool=Selected(_poolFilter);
        var results=new List<(ModularCardDefinition Card,string Title)>();
        foreach(var card in _draft.Cards){
            if(pool!="Any" && pool!=card.RewardPool)continue;
            if(_typeFilter!="Any" && card.CardType!=_typeFilter)continue;
            if(!_cardIndex.TryGetValue(card.Id,out var entry)||!ReferenceEquals(entry.Card,card)){
                var title=Title(card);
                var description=ModularPresentation.LocalizeDescription(FoolPrototypeCatalog.Modules.Registry.Describe(card,0));
                var role=Array.IndexOf(Pools,card.RewardPool);
                var keywords=card.Keywords.Select(k=>{int i=Array.IndexOf(Keywords,k);return i>=0?KeywordLabels[i]:k;});
                var type=card.CardType switch{"Attack"=>"攻击","Skill"=>"技能","Power"=>"能力",_=>card.CardType};
                var search=$"{title} {card.Name} {card.Id} {card.Replaces} {card.SourceCard} {card.RewardPool} {(role>=0?PoolLabels[role]:"")} {type} {string.Join(" ",keywords)} {description}";
                entry=(card,title,WorkshopSearch.Index(search));_cardIndex[card.Id]=entry;
            }
            if(Matches(entry.Search,terms))results.Add((card,entry.Title));
        }
        var duplicateNames=results.GroupBy(entry=>entry.Title).Where(group=>group.Count()>1).Select(group=>group.Key).ToHashSet();
        bool firstSelection=true;
        foreach(var (card,title) in results.OrderByDescending(x=>x.Title.Equals(_search.Text.Trim(),StringComparison.OrdinalIgnoreCase)).ThenBy(x=>x.Title,StringComparer.CurrentCulture)){
            var poolIndex=Array.IndexOf(Pools,card.RewardPool);
            var role=poolIndex>=0?PoolLabels[poolIndex]:card.RewardPool;
            var label=duplicateNames.Contains(title)?title+" · "+role:title;
            _visible.Add(card);int i=_cards.AddItem("["+TypeBadge(card.CardType)+"] "+label,TypeIcon(card.CardType));_cards.SetItemTooltip(i,title+" · "+role+"\n"+card.Id);_cards.SetItemCustomFgColor(i,new Color("#E8D8B6"));
            if(selectedIds?.Contains(card.Id) ?? card.Id==_selected){
                _cards.Select(i,firstSelection);
                firstSelection=false;
            }
        }
        _cardCount.Text=_visible.Count==0?"没有匹配的卡牌":$"{_visible.Count} 张卡牌";
        UpdateSelectionCount();
    }
    internal static string[] SearchTerms(string query)=>query.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries);
    internal static bool Matches(string text,string[] terms)=>terms.All(term=>text.Contains(term,StringComparison.OrdinalIgnoreCase));
    private static string Title(ModularCardDefinition definition)
    {
        var canonical=ModelDb.GetByIdOrNull<CardModel>(ModelId.Deserialize(definition.Id));
        if(canonical==null)return definition.Name;
        return ModularRuntime.IsDefaultName(definition)?canonical.Title:definition.Name;
    }
    private bool Capture()
    {
        if(_selected==null)return true;
        if(!_building&&!ValidateEditorInputs())return false;
        try{
            decimal? Optional(LineEdit field,decimal? old=null)=>string.IsNullOrWhiteSpace(field.Text)?null:long.TryParse(field.Text,System.Globalization.NumberStyles.Integer,CultureInfo.InvariantCulture,out var whole)?whole:throw new FormatException("上下限和截止升级次数必须填写整数。");
            decimal? ParameterLimit(LineEdit field,SpinBox number)=>Optional(field)/(number.HasMeta("display_scale")?(decimal)number.GetMeta("display_scale").AsDouble():1);
            var index=_draft.Cards.FindIndex(c=>c.Id==_selected);var previous=_draft.Cards[index];
            var card=previous with{
                Name=_name.Text.Trim(),CardType=Selected(_type),Rarity=Selected(_rarity),VisualPool=Selected(_visual),RewardPool=Selected(_reward),
                StartingCopies=string.IsNullOrWhiteSpace(_startingCopies.Text)?null:int.Parse(_startingCopies.Text,CultureInfo.InvariantCulture),RewardEligible=_rewardEligible.ButtonPressed?null:false,
                Cost=new(ReadNumber(_cost),ReadNumber(_costGrowth),Optional(_costMin,previous.Cost.Minimum),Optional(_costMax,previous.Cost.Maximum)),XCost=_x.ButtonPressed,
                StarCost=_hasStars.ButtonPressed?new(ReadNumber(_stars),ReadNumber(_starGrowth),Optional(_starMin,previous.StarCost?.Minimum),Optional(_starMax,previous.StarCost?.Maximum)):null,StarXCost=_starX.ButtonPressed,
                MaximumUpgradeLevel=_unlimited.ButtonPressed?null:(int)_cap.Value,
                Keywords=previous.Keywords.Where(k=>_keywords[k].ButtonPressed).Concat(_keywords.Where(x=>x.Value.ButtonPressed&&!previous.Keywords.Contains(x.Key)).Select(x=>x.Key)).ToList(),Tags=previous.Tags.Where(k=>_tags[k].ButtonPressed).Concat(_tags.Where(x=>x.Value.ButtonPressed&&!x.Value.Disabled&&!previous.Tags.Contains(x.Key)).Select(x=>x.Key)).ToList(),
                KeywordChanges=_keywordChanges.Select(x=>new KeywordChange((int)x.Level.Value,Selected(x.Keyword),x.Add.ButtonPressed)).ToList(),
                Effects=_rows.Select(r=>r.Original with{FromLevel=(int)r.From.Value,ThroughLevel=Optional(r.Through) is decimal end?checked((int)end):null,
                    Target=Enum.Parse<EffectTarget>(Selected(r.Target)),Numbers=r.Numbers.ToDictionary(x=>x.Key,x=>new LevelNumber(ReadNumber(x.Value.Base),ReadNumber(x.Value.Growth),ParameterLimit(x.Value.Minimum,x.Value.Base),ParameterLimit(x.Value.Maximum,x.Value.Base)))}).ToList()};
            if (card.Tags.Contains("Sadness") && !previous.Tags.Contains("Sadness"))
                foreach (var other in _draft.Cards.Where(c => c.Id != card.Id))
                    other.Tags.Remove("Sadness");
            _draft.Cards[index]=UseUnlimitedBounds(card);return true;
        }catch(Exception ex){_status.Text="当前输入有误，未写入草稿："+ex.Message;return false;}
    }
    private static ModularCardDefinition UseUnlimitedBounds(ModularCardDefinition card)
    {
        if(card.MaximumUpgradeLevel.HasValue)return card;
        // Serialize the effective clamp so previews, combat and exported profiles evaluate
        // the same LevelNumber. Preserve the fingerprint of already-valid configurations.
        static LevelNumber Bound(LevelNumber number,decimal min,decimal max,int from=0)
        {
            if(from<0 || number.PerLevel==0)return number;
            var initial=number.At(from);
            if(initial<min || initial>max)return number;
            var last=number.At(int.MaxValue);
            if(number.Maximum==null && number.PerLevel>0 && last>max)return number with { Maximum=max };
            if(number.Minimum==null && number.PerLevel<0 && last<min)return number with { Minimum=min };
            return number;
        }
        foreach(var effect in card.Effects.Where(e=>!e.ThroughLevel.HasValue)){
            var spec=FoolPrototypeCatalog.Modules.Registry.Get(effect.Template);
            foreach(var parameter in spec.Parameters)
                effect.Numbers[parameter.Name]=Bound(effect.Numbers[parameter.Name],parameter.Minimum,parameter.Maximum,effect.FromLevel);
        }
        return card with {
            Cost=Bound(card.Cost,card.Keywords.Contains("Unplayable")?-1:0,99),
            StarCost=card.StarCost is {} stars?Bound(stars,-1,999):null
        };
    }
    private void Select(long index)
    {
        if(index<0||index>=_visible.Count||!Capture())return;
        _selected=_visible[(int)index].Id;Render();
    }
    private void Render()
    {

        _building=true;_section=null;_sections.Clear();UpdateSectionNavigation();
        foreach(var node in _details.GetChildren()){_details.RemoveChild(node);node.QueueFree();}
        _rows.Clear();_keywords.Clear();_tags.Clear();_keywordChanges.Clear();
        if(_selected==null){
            _details.AddChild(new Label{Text=_draft.Cards.Count==0?"当前方案还没有卡牌。":"请选择或新增一张卡牌。"});
            Button(_details,"+ 新增卡牌",AddCard);
            if(_deleteButton!=null)_deleteButton.Disabled=true;
            _building=false;QueuePreview();return;
        }
        var card=_draft.Cards.Single(c=>c.Id==_selected);
        _cardIndex.Remove(card.Id);
        var editing=new Label{Text="正在编辑： "+Title(card),AutowrapMode=TextServer.AutowrapMode.WordSmart};
        editing.AddThemeFontSizeOverride("font_size",22);_details.AddChild(editing);
        StartSection(EditorSection.Basic);
        _name=new(){Text=card.Name,SizeFlagsHorizontal=SizeFlags.ExpandFill};Row("名称",_name);
        _type=Options(["Attack","Skill","Power","Status","Curse","Quest"],card.CardType,["攻击","技能","能力","状态","诅咒","任务"]);
        _rarity=Options(["Basic","Common","Uncommon","Rare","Ancient","Event","Token","Status","Curse","Quest"],card.Rarity,["基础","普通","罕见","稀有","先古","事件","衍生","状态","诅咒","任务"]);Row("类型 / 稀有度",_type,_rarity);
        _visual=Options(Pools,card.VisualPool,PoolLabels);_reward=Options(Pools,card.RewardPool,PoolLabels);Row("卡面颜色 / 牌池",_visual,_reward);
        _rewardEligible=new(){Text="加入奖励池",ButtonPressed=card.RewardEligible!=false};
        _startingCopies=new(){Text=card.StartingCopies?.ToString(CultureInfo.InvariantCulture)??"",PlaceholderText="留空沿用原牌，新牌默认 0 张"};Row("奖励池 / 初始牌组张数",_rewardEligible,_startingCopies);
        StartSection(EditorSection.Cost);
        _cost=Number(card.Cost.Base,-1,99);_costGrowth=Number(card.Cost.PerLevel,-99,99);_x=new(){Text="X 费用",ButtonPressed=card.XCost};Row("能量费用 / 每级变化",_cost,_costGrowth,_x);
        _costMin=new(){Text=card.Cost.Minimum?.ToString(CultureInfo.InvariantCulture)??"",PlaceholderText="可留空"};_costMax=new(){Text=card.Cost.Maximum?.ToString(CultureInfo.InvariantCulture)??"",PlaceholderText="可留空"};Row("能量费用下限 / 上限",_costMin,_costMax);
        _hasStars=new(){Text="启用星能消耗",ButtonPressed=card.StarCost!=null};_stars=Number(card.StarCost?.Base??0,0,999);_starGrowth=Number(card.StarCost?.PerLevel??0,-999,999);_starX=new(){Text="X 星能",ButtonPressed=card.StarXCost};Row("星能 / 每级变化",_hasStars,_stars,_starGrowth,_starX);
        _starMin=new(){Text=card.StarCost?.Minimum?.ToString(CultureInfo.InvariantCulture)??"",PlaceholderText="可留空"};_starMax=new(){Text=card.StarCost?.Maximum?.ToString(CultureInfo.InvariantCulture)??"",PlaceholderText="可留空"};Row("星能下限 / 上限",_starMin,_starMax);
        _cap=Number(card.MaximumUpgradeLevel??1,0,int.MaxValue);_unlimited=new(){Text="不限升级次数",TooltipText="上下限留空时，升级至该效果允许的极限值后自动停止变化。",ButtonPressed=card.MaximumUpgradeLevel==null};Row("升级上限",_cap,_unlimited);
        StartSection(EditorSection.Keywords);
        var keywordRow=new HFlowContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};for(var i=0;i<Keywords.Length;i++){var box=new CheckBox{Text=KeywordLabels[i],ButtonPressed=card.Keywords.Contains(Keywords[i])};_keywords[Keywords[i]]=box;keywordRow.AddChild(box);}Row("关键词",keywordRow);
        var tagRow = new HFlowContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        foreach (var tag in new[]{"Wah","Cho","Ki","Shoot","Strike","Defend","Minion","OstyAttack","Shiv","Hang","Soul","SovereignBlade","Sadness"})
        {
            int level = (int)_previewLevel.Value;
            bool inherited = tag switch {
                "Hang" => ModularCardTags.InheritedHang(card, level),
                "Soul" => ModularCardTags.InheritedSoul(card),
                "Sadness" => card.Replaces == "CARD.SADNESS" && !_draft.Cards.Any(c => c.Tags.Contains("Sadness")),
                "SovereignBlade" => ModularCardTags.InheritedBlade(card, level),
                _ => false
            };
            var box = new CheckBox {
                Text = tag switch { "Wah"=>"哇","Cho"=>"啾","Ki"=>"叽","Shoot"=>"射击","Strike"=>"打击","Defend"=>"防御","Minion"=>"仆从","OstyAttack"=>"奥斯提攻击","Shiv"=>"小刀","Hang"=>"吊杀","Soul"=>"灵魂","SovereignBlade"=>"君王之剑","Sadness"=>"悲伤",_=>tag },
                ButtonPressed = inherited || card.Tags.Contains(tag), Disabled = inherited,
                TooltipText = tag switch {
                    "SovereignBlade" => "征召上前、剑圣和征服者会识别此牌。铸造只增加牌上君王之剑动作的伤害。君王之剑及带有生效君王之剑动作的牌自带此标签。",
                    "Hang" => "带此标签的牌享受敌人身上的吊杀增伤。吊杀动作生效时自带此标签；其它牌可手动勾选。",
                    "Sadness" => "指定本方案中生成和识别的悲伤牌。勾选会把标签移到此牌；取消指定后使用方案中的默认悲伤。",
                    "Soul" => "带此标签的牌参与灵魂风暴、萦魂、吞噬生命和灵魂绑定等灵魂联动。原版灵魂的模块化替换牌及其副本自带此标签；其它牌可手动勾选。",
                    _ => ""
                }
            };
            _tags[tag] = box;
            tagRow.AddChild(box);
        }
        Row("旋律 / 卡牌标签", tagRow);
        foreach(var change in card.KeywordChanges){var level=Number(change.FromLevel,0);var keyword=Options(Keywords,change.Keyword,KeywordLabels);var add=new CheckBox{Text="勾选＝添加，取消＝移除",ButtonPressed=change.Add};_keywordChanges.Add((level,keyword,add));Row("从此升级次数起",level,keyword,add);var changeIndex=_keywordChanges.Count-1;Button(_section!,"删除此条变化",()=>{if(Capture()){_draft.Cards.Single(c=>c.Id==_selected).KeywordChanges.RemoveAt(changeIndex);Render();}});}
        Button(_section!,"+ 添加升级关键词变化",()=>{if(Capture()){var c=_draft.Cards.Single(c=>c.Id==_selected);c.KeywordChanges.Add(new(1,"Exhaust",true));Render();}});
        StartSection(EditorSection.Effects);
        Button(_section!,"+ 添加效果",ShowModuleChooser);
        for(var i=0;i<card.Effects.Count;i++)RenderEffect(card.Effects[i],i);
        _previewLevel.MaxValue=card.MaximumUpgradeLevel??int.MaxValue;
        if(_deleteButton!=null){var reason=CardDependencies.DeletionReason(_draft,card);_deleteButton.Disabled=reason!=null;_deleteButton.TooltipText=reason??"删除当前卡牌";}
        UpdateSectionSummaries(card);UpdateEffectComparisons(card);_section=null;BindEditingSignals(_details);_building=false;QueuePreview();
    }
    private void RenderEffect(EffectDefinition effect,int index)
    {
        var spec=FoolPrototypeCatalog.Modules.Registry.Get(effect.Template);
        var panel=new PanelContainer();(_section??_details).AddChild(panel);var box=new VBoxContainer();panel.AddChild(box);
        var title=new Label{Text=$"{index+1}. "+ModularPresentation.LocalizeDescription(spec.Describe(effect,0)),AutowrapMode=TextServer.AutowrapMode.WordSmart};title.AddThemeColorOverride("font_color",SemanticColor(effect.Template.Contains("Damage")||effect.Template.Contains("Shoot")?"Attack":effect.Template.Contains("Block")?"Skill":"Power"));box.AddChild(title);
        var actions=new HBoxContainer();box.AddChild(actions);
        void Move(int direction){if(!Capture())return;var c=_draft.Cards.Single(c=>c.Id==_selected);var next=index+direction;if(next<0||next>=c.Effects.Count)return;(c.Effects[index],c.Effects[next])=(c.Effects[next],c.Effects[index]);Render();}
        Button(actions,"上移",()=>Move(-1));Button(actions,"下移",()=>Move(1));Button(actions,"移除",()=>{if(Capture()){_draft.Cards.Single(c=>c.Id==_selected).Effects.RemoveAt(index);Render();}});
        var from=Number(effect.FromLevel,0);var through=new LineEdit{Text=effect.ThroughLevel?.ToString()??"",PlaceholderText="不限截止（一直生效）"};
        var targets=spec.Targets.OrderBy(x=>(int)x).Select(x=>x.ToString()).ToArray();
        var target=Options(targets,effect.Target.ToString(),targets.Select(t=>TargetLabel(Enum.Parse<EffectTarget>(t))).ToArray());
        var options=new HFlowContainer();box.AddChild(options);options.AddChild(new Label{Text=TimingLabel(spec)+" · 生效等级"});options.AddChild(from);options.AddChild(through);options.AddChild(target);
        var numbers=new Dictionary<string,NumberRow>();
        _rows.Add(new(effect,from,through,target,numbers,title));
        if(spec.Parameters.Count==0)return;
        var table=new GridContainer{Name="EffectParameters",Columns=4};var limits=new GridContainer{Columns=3};
        table.AddThemeConstantOverride("h_separation",14);box.AddChild(table);
        foreach(var heading in new[]{"参数","基础值","每次升级","+0 → +1"})table.AddChild(new Label{Text=heading});
        var toggle=new Button{Text="高级设置 · 参数上下限",ToggleMode=true,Alignment=HorizontalAlignment.Left};
        box.AddChild(toggle);box.AddChild(limits);
        limits.Visible=effect.Numbers.Values.Any(n=>n.Minimum!=null||n.Maximum!=null);
        toggle.SetPressedNoSignal(limits.Visible);toggle.Toggled+=v=>limits.Visible=v;
        limits.VisibilityChanged+=()=>toggle.SetPressedNoSignal(limits.Visible);
        foreach(var heading in new[]{"参数","下限","上限"})limits.AddChild(new Label{Text=heading});
        foreach(var param in spec.Parameters){
            var n=effect.Numbers[param.Name];var scale=param.DisplayScale;
            var label=EffectParameterLabel(spec,param);
            table.AddChild(new Label{Text=label});
            var b=Number(n.Base*scale,param.Minimum*scale,param.Maximum*scale);var g=Number(n.PerLevel*scale,-param.Maximum*scale,param.Maximum*scale);
            b.AccessibilityName=label+"基础值";g.AccessibilityName=label+"每次升级";
            b.SetMeta("display_scale",(double)scale);g.SetMeta("display_scale",(double)scale);
            var min=new LineEdit{Text=(n.Minimum*scale)?.ToString(CultureInfo.InvariantCulture)??"",PlaceholderText="不限",CustomMinimumSize=new(100,0)};
            var max=new LineEdit{Text=(n.Maximum*scale)?.ToString(CultureInfo.InvariantCulture)??"",PlaceholderText="不限",CustomMinimumSize=new(100,0)};
            bool mode=param.Name is "upgradeMode" or "legacy099";
            table.AddChild(mode?ModeControl(b,false):b);table.AddChild(mode?ModeControl(g,true):g);
            var comparison=new Label();table.AddChild(comparison);
            limits.AddChild(new Label{Text=label});limits.AddChild(min);limits.AddChild(max);
            numbers[param.Name]=new(b,g,min,max,comparison);
        }
    }
    private static string EffectParameterLabel(TemplateSpec spec,NumberParameter p)
    {
        var label=p.Name switch{
            "hits"=>"次数",
            "amount" when spec.Id=="History105.Wither"=>"回合结束时受到的伤害",
            "increase" when spec.Id=="History105.Wither"=>"怪物每次强化增加的伤害",
            "amount" when ModularPresentation.IsDamage(spec.Id)||spec.Id=="RolePower.GodByrdPower"=>"伤害",
            "amount" when ModularPresentation.IsBlock(spec.Id)=>"格挡",
            "amount" when spec.Id=="RolePower.ReboundPower"=>"回置张数",
            "amount" when spec.Id=="RolePower.HelloWorldPower"=>"生成张数",
            "amount" when FoolPowerTemplates.PowerTypes.ContainsKey(spec.Id)=>"状态数值",
            _=>ParameterLabel(p.Name)};
        return p.DisplayScale==100?label+"（%）":label;
    }
    private void UpdateEffectComparisons(ModularCardDefinition card)
    {
        for(var i=0;i<_rows.Count;i++){
            var row=_rows[i];var effect=card.Effects[i];var spec=FoolPrototypeCatalog.Modules.Registry.Get(effect.Template);
            row.Caption.Text=$"{i+1}. "+PlainWorkshopText(ModularPresentation.LocalizeDescription(spec.Describe(effect,0)));
            foreach(var p in spec.Parameters){
                string Display(int level){
                    if(level>card.MaximumUpgradeLevel||!effect.ActiveAt(level))return "—";
                    var amount=effect.Numbers[p.Name].At(level)*p.DisplayScale;
                    if(p.Name is "legacy099" or "upgradeMode")return amount>0?"启用":"关闭";
                    return amount.ToString("0.############################",CultureInfo.InvariantCulture)+(p.DisplayScale==100?"%":"");
                }
                row.Numbers[p.Name].Comparison.Text=Display(0)+" → "+Display(1);
            }
        }
    }
    private static string ParameterLabel(string name)=>name switch{"legacy099"=>"启用 0.99 旧版规则","Combats"=>"移除前战斗数","ChokingDamage"=>"紧勒伤害","ViolenceHits"=>"暴力攻击次数","EnergizedEnergy"=>"活力能量","WisdomCards"=>"智慧抽牌数","SappingWeak"=>"虚弱层数","SappingVulnerable"=>"易伤层数","ExpertiseStrength"=>"力量","ExpertiseDexterity"=>"敏捷","CuriousReduction"=>"能力牌减费","amount"=>"数值","hits" or "HitCount" or "Repeat"=>"次数","count" or "Cards"=>"张数 / 数量","power" or "Power"=>"状态层数","fatalAmount"=>"击杀后伤害","perCard"=>"每张牌加成","perMelody"=>"每种旋律加成","energy" or "Energy"=>"能量","growth" or "Increase"=>"成长量","sadness"=>"悲伤数量","multiplier"=>"倍率","upgrade" or "upgraded"=>"升级数量","upgradeMode"=>"升级效果","Damage"=>"伤害","Block"=>"格挡","OstyDamage"=>"奥斯提伤害","Summon"=>"召唤量","Forge"=>"铸剑量","Stars"=>"星能","HpLoss"=>"失去生命","Heal"=>"治疗","CalculationBase"=>"计算基数","CalculationExtra"=>"每单位计算量","Discard"=>"丢弃张数","PutBack"=>"放回张数","StrengthPerVulnerable"=>"每层易伤获得力量",_=>ModularPresentation.PowerNames.GetValueOrDefault(name,name)};
    private void Preview()=>RefreshLivePreview();
    private HashSet<string> SelectedCardIds() =>
        _cards.GetSelectedItems().Where(i=>i>=0 && i<_visible.Count).Select(i=>_visible[i].Id).ToHashSet();
    private HashSet<string> CardsToCopy()=>_batchMode.ButtonPressed?SelectedCardIds():_selected==null?[]:[_selected];

    private void FocusCard(string? id)=>FocusCards(id==null?[]:[id]);

    private void FocusCards(IReadOnlyList<string> ids)
    {
        _selected=ids.FirstOrDefault();
        RefreshCards(ids.ToHashSet());
        var selectedRows=_cards.GetSelectedItems();
        if(selectedRows.Length>0){
            var first=selectedRows[0];
            _selected=_visible[first].Id;
            _cards.EnsureCurrentIsVisible();
        }
        Render();RefreshScope();
    }
    private void AddCard()
    {
        if(!Capture())return;var pool=Selected(_poolFilter);if(pool=="Any")pool=_draft.Cards.FirstOrDefault(c=>c.Id==_selected)?.RewardPool??"Colorless";
        var card=CustomCards.New(pool);
        if(_typeFilter!="Any")card=card with{CardType=_typeFilter};
        _draft.Cards.Add(card);FocusCard(card.Id);
        _status.Text=_cards.GetSelectedItems().Length==0?"已新增卡牌，可在右侧编辑。当前筛选未匹配这张牌。":"已新增独立卡牌，可在右侧编辑。";
    }
    private void CopyCard()
    {
        if(!Capture())return;
        var ids=CardsToCopy();
        if(ids.Count==0){CardOperation("请先选中要复制的卡牌。");return;}
        var selected=_draft.Cards.Where(card=>ids.Contains(card.Id)).ToList();
        if(selected.Count==0){CardOperation("所选卡牌已变化，请重新选择。");return;}
        var copies=selected.Where(CardDependencies.CanCopy).Select(CustomCards.Copy).ToList();
        if(copies.Count==0){CardOperation(CardDependencies.CopyReason(selected[0]));return;}
        _draft.Cards.AddRange(copies);
        FocusCards(copies.Select(card=>card.Id).ToArray());
        var hidden=copies.Count-_cards.GetSelectedItems().Length;
        var skipped=selected.Count-copies.Count;
        CardOperation($"已复制 {copies.Count} 张到「{ModularRuntime.SelectedProfileName}」草稿。",(skipped>0?$"已跳过 {skipped} 张受保护的唯一牌。":"")+"副本的初始牌组张数为 0。"+(hidden>0?$"有 {hidden} 张副本未匹配当前筛选。":""));
    }
    private void DeleteCard()
    {
        if(_selected==null||!Capture())return;DeleteCards(new HashSet<string>{_selected});
    }
    private void UndoDelete()
    {if(_deleted.Count==0||!Capture())return;var deleted=_deleted;_deleted=[];foreach(var (index,card) in deleted)if(!_draft.Cards.Any(c=>c.Id==card.Id))_draft.Cards.Insert(Math.Min(index,_draft.Cards.Count),card);FocusCard(deleted[0].Card.Id);CardOperation($"已撤销删除，恢复 {deleted.Count} 张卡牌。");}
    private void SelectVisibleCards()
    {if(!Capture())return;_batchMode.ButtonPressed=true;for(int i=0;i<_cards.ItemCount;i++)_cards.Select(i,false);UpdateSelectionCount();_status.Text=$"已全选当前筛选结果（共 {_cards.ItemCount} 张卡牌）。";}
    private void ConfirmBatchDelete()
    {
        if(!Capture())return;var ids=SelectedCardIds();
        if(ids.Count==0){_status.Text="请先勾选「批量选择」并选中卡牌，或点击「全选结果」。";return;}
        var protectedCards=_draft.Cards.Where(c=>ids.Contains(c.Id)&&CardDependencies.DeletionReason(_draft,c)!=null).ToArray();
        ids.ExceptWith(protectedCards.Select(c=>c.Id));
        if(ids.Count==0){_status.Text="所选卡牌均被游戏机制固定引用，无法删除："+string.Join("、",protectedCards.Select(c=>c.Name));return;}
        var names=_draft.Cards.Where(c=>ids.Contains(c.Id)).Select(Title).Take(8);
        var dialog=new ConfirmationDialog{Name="BatchDeleteCards",Title="批量删除卡牌",DialogText=$"确认从当前草稿移除 {ids.Count} 张卡牌？\n"+string.Join("、",names)+(ids.Count>8?"……":"")+"\n可通过「撤销上次删除」恢复本批卡牌；保存方案时仍会检查必需的衍生牌引用。",OkButtonText="从草稿移除",CancelButtonText="取消"};
        dialog.DialogText+=$"\n将自动保留 {protectedCards.Length} 张受机制引用的卡牌："+string.Join("、",protectedCards.Select(c=>c.Name));
        AddChild(dialog);dialog.Canceled+=()=>dialog.QueueFree();dialog.Confirmed+=()=>{DeleteCards(ids);dialog.QueueFree();};dialog.PopupCenteredClamped(new Vector2I(760,420),.9f);
    }
    internal void DeleteCards(IReadOnlySet<string> ids)
    {
        var deleted=_draft.Cards.Select((c,i)=>(Index:i,Card:c)).Where(p=>ids.Contains(p.Card.Id)&&CardDependencies.DeletionReason(_draft,p.Card)==null).ToList();
        if(deleted.Count==0)return;_deleted=deleted;var allowed=_deleted.Select(p=>p.Card.Id).ToHashSet();_draft.Cards.RemoveAll(c=>allowed.Contains(c.Id));_cardIndex.Clear();
        var row=Math.Max(0,_visible.FindIndex(card=>card.Id==_selected));
        var next=_visible.Skip(row).FirstOrDefault(card=>!allowed.Contains(card.Id))
            ??_visible.Take(row).LastOrDefault(card=>!allowed.Contains(card.Id));
        FocusCard(next?.Id);CardOperation($"已从草稿删除 {_deleted.Count} 张牌。","点击「保存方案」后生效。");
    }
    private void RestoreCard()
    {
        if(_selected==null)return;var original=ModularRuntime.Draft.Cards.FirstOrDefault(c=>c.Id==_selected);
        if(original==null){_status.Text="这张新牌尚未保存过，无法撤销到旧版本。";return;}
        _draft.Cards[_draft.Cards.FindIndex(c=>c.Id==_selected)]=ConfigurationJson.Read<ModularCardDefinition>(ConfigurationJson.Write(original));Render();
    }
    private void Save()
    {
        if(!ValidateEditorInputs()||!Capture()){FocusIssue();return;}
        try{ModularRuntime.ValidateComplete(_draft);var report=PoolCompatibility.Report(_draft);ModularRuntime.SaveDraft(_draft);_status.Text=(ModularRuntime.Active==null?"方案已保存，后续新局将使用此方案。":"方案已保存（仅对后续新局生效）；当前对局将继续使用开局时的配置。")+(report.Contains("缺")?"牌池存在缺口，游戏将在必要处自动补位；可前往「配置方案 → 检查牌池」查看详情。":"商店与极速开局牌池检查通过。");RefreshCards();MarkSaved();}
        catch(Exception ex){_status.Text="保存失败："+ex.Message;ShowIssue(ex.Message);FocusIssue();}
    }
}






