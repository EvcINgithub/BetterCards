using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Models;
using System.Text.RegularExpressions;
namespace BetterCards.Modular;
internal sealed partial class ModularEditorOverlay
{
    private static string PlainWorkshopText(string text)
    {
        var icons=Regex.Replace(text,@"\[img\](.*?)\[/img\]",m=>m.Groups[1].Value.Contains("star_icon")?"星能":"能量");
        return Regex.Replace(icons,@"\[/?[a-zA-Z]+(?:=[^\]]*)?\]","");
    }
    internal static string TargetLabel(EffectTarget target)=>target switch{
        EffectTarget.Self=>"自身",EffectTarget.SelectedEnemy=>"指定敌人",EffectTarget.RandomEnemy=>"随机敌人",
        EffectTarget.AllEnemies=>"所有敌人",EffectTarget.SelectedAlly=>"指定队友",EffectTarget.AllAllies=>"所有玩家",_=>target.ToString()};
    private static string TimingLabel(TemplateSpec spec)=>spec.Id=="History105.Wither"?"回合结束时在手牌中":spec.Timing switch{
        EffectTiming.OnPlay=>"打出",EffectTiming.OnDraw=>"抽到时",EffectTiming.OnDiscard=>"丢弃时",EffectTiming.OnExhaust=>"消耗时",
        EffectTiming.OnRetain=>"保留时",EffectTiming.Persistent=>"持续效果",EffectTiming.CardRule=>"被动规则",_=>spec.Timing.ToString()};
    private static readonly Lazy<Dictionary<string,string>> EffectNames=new(BuildEffectNames);
    private static Dictionary<string,string> BuildEffectNames()
    {
        var names=new Dictionary<string,string>{
            ["Damage"]="造成伤害",["GainBlock"]="获得格挡",["Draw"]="抽牌",["GainEnergy"]="获得能量",["GainStars"]="获得星能",
            [SplitCardActions.SoulDraw]="生成灵魂至抽牌堆",[SplitCardActions.SoulDiscard]="生成灵魂至弃牌堆",[SplitCardActions.SoulHand]="生成灵魂至手牌",
            ["ShootArrow"]="发射箭矢",["Forge"]="铸造",["SummonOsty"]="召唤奥斯提",["EvokeFront"]="激发充能球",
            ["GenerateModularSadness"]="生成悲伤",["Channel.LightningOrb"]="生成闪电充能球",["Channel.FrostOrb"]="生成冰霜充能球",
            ["Channel.DarkOrb"]="生成黑暗充能球",["Channel.GlassOrb"]="生成玻璃充能球",["Channel.PlasmaOrb"]="生成等离子充能球",
            ["History100.NoEnergyGain"]="禁止获得能量",["History100.Discard"]="丢弃手牌",["History113.ScalingDagger"]="黯淡匕首",
            ["History113.DiscountColorless"]="无色牌减费",["History113.SootDiscard"]="加入煤灰",["History111.BlockPerStrength"]="按力量获得格挡",
            ["History109.DrawRetain"]="抽牌并保留",["History109.ChoosePower"]="选择能力牌",["History109.FirstCreationBlock"]="首次生成牌时获得格挡",
            ["History100.RocketPunchCost"]="火箭飞拳减费",["History101.ScienceRider"]="疯狂科学附加效果",["History101.SwordSageHits"]="君王之剑追加次数",
            ["History101.RecipientArsenal"]="武器库",["History100.RecipientSupermassive"]="超质量体",["History103.FollowThrough"]="跟进",
            ["Legacy099.DiscoveryOnce"]="发现角色牌",["Legacy099.DrawAfterHpLoss"]="失去生命后抽牌",["Legacy099.EvokeAll"]="激发所有充能球",
            ["Legacy099.ExhaustDrawTop"]="消耗抽牌堆顶牌",["Legacy099.ExhaustPlayAtTurnStart"]="从消耗堆打出",
            ["Legacy099.FollowThrough"]="跟进",["Legacy099.LoseFocus"]="失去集中",["Legacy099.RocketPunchCost"]="火箭飞拳减费",
            ["Legacy099.SoulToDraw"]="生成灵魂"
        };
        foreach(var card in ModularRuntime.Defaults.Cards.Concat(ModularRuntime.DefaultsFor("0.113").Cards)){
            var title=card.Replaces is {} original && RoleText.Titles.TryGetValue(original.Split('.')[^1],out var chinese)?chinese:card.Name;
            foreach(var effect in card.Effects)names.TryAdd(effect.Template,title);
        }
        return names;
    }
    internal static string ModuleTitle(TemplateSpec spec)
    {
        if(BetterCards.Extensions.ActionExtensions.Get(spec.Id) is {} extension)return extension.Module.Name;
        if(spec.Id.StartsWith("Hit.",StringComparison.Ordinal))return RoleText.Titles.GetValueOrDefault(RoleCatalog.Native(spec.Id[4..]).Id.Entry,spec.Id[4..])+"·攻击";
        var currentName=spec.Id switch {
            "BlockRepeatedPerMelody"=>"和声之盾·重复格挡",
            "LoseAllMelodies"=>"平稳韵律·失去所有旋律",
            "GiveHandEthereal"=>"雕琢打击·赋予虚无",
            "GrowingAimOnShotKill"=>"炫技·射击击杀成长",
            "ApplySelf.Tune115"=>"调音",
            "ApplySelf.KiVerse115"=>"叽 诗句",
            "ApplySelf.ViolentChord115"=>"暴力和弦",
            "ApplySelf.Yah115"=>"呀！",
            _=>null
        };
        if(currentName!=null)return currentName+"（0.115）";
        if(ApprovedModuleText.Names.TryGetValue(spec.Id,out var approvedName))return approvedName;
        if(FoolPowerTemplates.PowerTypes.TryGetValue(spec.Id,out var type)){
            var model=ModelDb.GetById<PowerModel>(ModelDb.GetId(type));
            if(RoleText.PowerTitles.TryGetValue(model.Id.Entry,out var power))return power;
            if(model.Title.Exists())return PlainWorkshopText(model.Title.GetFormattedText());
        }
        if(EffectNames.Value.TryGetValue(spec.Id,out var name))return name;
        var parts=spec.Id.Split('.');
        var origin=parts[0]=="Role"?parts[1]:parts[^1];
        if(RoleText.Titles.TryGetValue(origin.ToSnakeCase().ToUpperInvariant(),out var source))return source;
        return ModuleLabel(spec).Split(new[]{'。','；','\n'},2)[0];
    }
    internal static string ModuleLabel(TemplateSpec spec)
    {
        if(ModuleSamples.TryGetValue(spec.Id,out var text))return text;
        var sample=new EffectDefinition{InstanceId="preview",Template=spec.Id,Target=spec.Targets.Min(),Timing=spec.Timing,Numbers=spec.Parameters.ToDictionary(p=>p.Name,p=>new LevelNumber(Math.Clamp(1m,p.Minimum,p.Maximum)))};
        text=PlainWorkshopText(ModularPresentation.LocalizeDescription(spec.Describe(sample,0)));
        return ModuleSamples[spec.Id]=text;
    }
    internal static HashSet<string> ModuleCategories(TemplateSpec spec)
    {
        var tags=new HashSet<string>();var text=ModuleLabel(spec);
        if(text.Contains("伤害")||ModularPresentation.IsDamage(spec.Id))tags.Add("伤害");
        if(text.Contains("格挡")||ModularPresentation.IsBlock(spec.Id))tags.Add("格挡");
        if(text.Contains("抽")||text.Contains("能量")||text.Contains("星能"))tags.Add("抽牌与能量");
        if(spec.Id.StartsWith("Apply")||spec.Id.StartsWith("RolePower.")||spec.Parameters.Any(p=>p.Name is "power" or "Power")||text.Contains("施加"))tags.Add("状态");
        if(tags.Count==0)tags.Add("其它");
        if(spec.Timing==EffectTiming.CardRule)tags.Add("被动");
        if(spec.Id.StartsWith("History")||spec.Id.StartsWith("Legacy099."))tags.Add("历史版本");
        if(spec.Extension!=null)tags.Add("扩展模块");
        return tags;
    }
    private void ShowModuleChooser()
    {
        if(_selected==null||!Capture())return;
        var dialog=new ConfirmationDialog{Name="ModuleChooser",Title="添加效果 · 动作目录",OkButtonText="添加所选效果",CancelButtonText="返回工坊",DialogHideOnOk=false};AddChild(dialog);
        var body=new VBoxContainer();dialog.AddChild(body);
        var filters=new HFlowContainer();body.AddChild(filters);
        var category=Options(["全部","伤害","格挡","状态","抽牌与能量","被动","历史版本","扩展模块","其它"],"全部");filters.AddChild(category);
        var search=new LineEdit{Text=_moduleQuery,PlaceholderText="搜索效果、拼音、首字母或版本号",ClearButtonEnabled=true,CustomMinimumSize=new(400,0)};filters.AddChild(search);
        var count=new Label();body.AddChild(count);
        if(_modulePicker.GetParent()!=null)_modulePicker.Reparent(body);else body.AddChild(_modulePicker);
        _modulePicker.Show();_modulePicker.SizeFlagsVertical=SizeFlags.ExpandFill;_modulePicker.CustomMinimumSize=new(0,250);
        _modulePicker.AddThemeConstantOverride("v_separation",7);
        _modulePicker.AddThemeStyleboxOverride("panel",_cards.GetThemeStylebox("panel","ItemList"));
        foreach(var state in new[]{"selected","selected_focus"})_modulePicker.AddThemeStyleboxOverride(state,_cards.GetThemeStylebox("selected","ItemList"));
        _modulePicker.AddThemeColorOverride("font_color",_cards.GetThemeColor("font_color","ItemList"));
        _modulePicker.AddThemeColorOverride("font_selected_color",_cards.GetThemeColor("font_selected_color","ItemList"));
        var description=new Label{Name="EffectDetails",CustomMinimumSize=new(0,62),AutowrapMode=TextServer.AutowrapMode.WordSmart,MaxLinesVisible=3,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,MouseFilter=MouseFilterEnum.Pass};
        body.AddChild(description);
        var available=FoolPrototypeCatalog.Modules.Registry.All.Where(s=>s.Id!="CastWeak" && !SpecialBridge.EmptyActions.Contains(s.Id))
            .Select(s=>(Spec:s,Parts:CardActionReview.WorkshopParts(s))).ToArray();
        var formerNames=available.SelectMany(entry=>entry.Parts.Where(id=>id!=entry.Spec.Id)
            .Select(id=>(Id:id,Name:ModuleTitle(entry.Spec)+" "+entry.Spec.Id))).ToLookup(entry=>entry.Id,entry=>entry.Name);
        var specs=available.Where(entry=>entry.Parts.Length!=1 || entry.Spec.Id==entry.Parts[0]).Select(entry=>entry.Spec).OrderBy(s=>s.Id,StringComparer.Ordinal).Select(spec=>{
            var title=ModuleTitle(spec);var text=ModuleLabel(spec);
            var version=spec.Id.StartsWith("History")?"[0."+spec.Id.Split('.')[0][7..]+"] ":spec.Id.StartsWith("Legacy099.")?"[0.99] ":"";
            var owner=BetterCards.Extensions.ActionExtensions.Get(spec.Id)?.Owner;
            var heading=$"{version}{title} · {TimingLabel(spec)}"+(owner==null?"":" · "+owner.Name+" "+owner.Version);
            var summary=text.StartsWith("[0.99]")?text[6..].TrimStart():text;
            if(summary.StartsWith(title+"：",StringComparison.Ordinal))summary=summary[(title.Length+1)..];
            return (spec.Id,Title:title,Heading:heading,Summary:summary,Tags:ModuleCategories(spec),Index:WorkshopSearch.Index(heading+" "+spec.Id+" "+text+" "+string.Join(" ",formerNames[spec.Id])+" "+string.Join(" ",spec.Parameters.Select(p=>EffectParameterLabel(spec,p)))));
        }).ToArray();
        void SelectedItem(){
            var item=_modulePicker.GetSelected();dialog.GetOkButton().Disabled=item==null;
            if(item==null){description.Text="未找到匹配的效果。";description.TooltipText="";return;}
            var spec=FoolPrototypeCatalog.Modules.Registry.Get(item.GetMetadata(0).AsString());
            var targets=string.Join("、",spec.Targets.Order().Select(TargetLabel));
            var parameters=string.Join("、",spec.Parameters.Select(p=>EffectParameterLabel(spec,p)));
            description.Text=$"作用目标　{targets}\n可编辑参数　"+(parameters.Length>0?parameters:"无");
            description.TooltipText=description.Text;
        }
        void Filter(){
            var previous=_modulePicker.GetSelected()?.GetMetadata(0).AsString();
            _moduleQuery=search.Text;_modulePicker.Clear();var list=_modulePicker.CreateItem();var terms=SearchTerms(search.Text);var filter=Selected(category);
            TreeItem? select=null;int matches=0;var query=search.Text.Trim();
            foreach(var entry in specs.Where(e=>(filter=="全部"||e.Tags.Contains(filter))&&Matches(e.Index,terms)).OrderByDescending(e=>e.Title==query).ThenByDescending(e=>e.Id==previous)){
                var row=_modulePicker.CreateItem(list);
                row.SetText(0,entry.Heading+"\n"+entry.Summary.ReplaceLineEndings(" "));
                row.SetTextOverrunBehavior(0,TextServer.OverrunBehavior.TrimEllipsis);
                row.SetMetadata(0,entry.Id);row.SetTooltipText(0,entry.Heading+"\n"+entry.Summary);
                matches++;select??=row;
            }
            count.Text=$"找到 {matches} 个效果";select?.Select(0);if(select!=null)_modulePicker.ScrollToItem(select);SelectedItem();
        }
        _modulePicker.ItemSelected+=SelectedItem;
        void Close(){_modulePicker.ItemSelected-=SelectedItem;_modulePicker.Reparent(this);_modulePicker.Hide();dialog.QueueFree();}
        dialog.Canceled+=Close;
        dialog.Confirmed+=()=>{
            var item=_modulePicker.GetSelected();if(item==null||!Capture())return;
            var spec=FoolPrototypeCatalog.Modules.Registry.Get(item.GetMetadata(0).AsString());
            _draft.Cards.Single(c=>c.Id==_selected).Effects.Add(new(){InstanceId="m"+Guid.NewGuid().ToString("N")[..10],Template=spec.Id,Extension=spec.Extension,Timing=spec.Timing,Target=spec.Targets.OrderBy(x=>(int)x).First(),Numbers=spec.Parameters.ToDictionary(p=>p.Name,p=>new LevelNumber(Math.Clamp(1m,p.Minimum,p.Maximum)))});
            Render();_status.Text="已添加效果到草稿。";Close();NavigateToSection(EditorSection.Effects);
        };
        category.ItemSelected+=_=>Filter();search.TextChanged+=_=>Filter();Filter();dialog.PopupCenteredClamped(new(920,580),.9f);search.GrabFocus();
    }
}
