using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;
internal sealed partial class ModularEditorOverlay
{
    internal static string ModuleLabel(TemplateSpec spec)
    {
        if(ModuleSamples.TryGetValue(spec.Id,out var text))return text;
        var sample=new EffectDefinition{InstanceId="preview",Template=spec.Id,Target=spec.Targets.First(),Timing=spec.Timing,Numbers=spec.Parameters.ToDictionary(p=>p.Name,p=>new LevelNumber(Math.Clamp(1m,p.Minimum,p.Maximum)))};
        text=ModularPresentation.LocalizeDescription(spec.Describe(sample,0));
        if(spec.Id.StartsWith("Legacy099.")&&!text.StartsWith("[0.99]"))text="[0.99] "+text;
        if(spec.Id.StartsWith("History"))text="[0."+spec.Id.Split('.')[0][7..]+"] "+text;
        if(BetterCards.Extensions.ActionExtensions.Get(spec.Id) is {} ext)text="【"+ext.Owner.Name+" "+ext.Owner.Version+"】"+text;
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
        _modulePicker.Show();_modulePicker.SizeFlagsVertical=SizeFlags.ExpandFill;_modulePicker.CustomMinimumSize=new(0,280);_modulePicker.MaxTextLines=2;
        var description=new RichTextLabel{BbcodeEnabled=false,FitContent=false,ScrollActive=true,CustomMinimumSize=new(0,80)};body.AddChild(description);
        var specs=FoolPrototypeCatalog.Modules.Registry.All.Where(s=>!SpecialBridge.EmptyActions.Contains(s.Id)).OrderBy(s=>s.Id).ToArray();
        void Filter(){
            _moduleQuery=search.Text;_modulePicker.Clear();var terms=SearchTerms(search.Text);
            foreach(var spec in specs){
                var text=ModuleLabel(spec);var tags=ModuleCategories(spec);
                if(Selected(category)!="全部"&&!tags.Contains(Selected(category)))continue;
                if(!ModuleSearchText.TryGetValue(spec.Id,out var index))ModuleSearchText[spec.Id]=index=WorkshopSearch.Index(spec.Id+" "+text);
                if(!Matches(index,terms))continue;
                int i=_modulePicker.AddItem((spec.Timing==EffectTiming.OnPlay?"[打出] ":"[被动] ")+text);
                _modulePicker.SetItemMetadata(i,spec.Id);_modulePicker.SetItemTooltip(i,text+"\n分类："+string.Join("、",tags)+"\n"+spec.Id);
            }
            count.Text=$"找到 {_modulePicker.ItemCount} 个匹配效果（分类可重叠）";dialog.GetOkButton().Disabled=_modulePicker.ItemCount==0;
            if(_modulePicker.ItemCount>0){_modulePicker.Select(0);description.Text=ModuleLabel(FoolPrototypeCatalog.Modules.Registry.Get(_modulePicker.GetItemMetadata(0).AsString()));}else description.Text="未找到匹配的效果。可切换到「全部」或缩短搜索词。";
        }
        void SelectedItem(long i)=>description.Text=ModuleLabel(FoolPrototypeCatalog.Modules.Registry.Get(_modulePicker.GetItemMetadata((int)i).AsString()));
        _modulePicker.ItemSelected+=SelectedItem;
        void Close(){_modulePicker.ItemSelected-=SelectedItem;_modulePicker.Reparent(this);_modulePicker.Hide();dialog.QueueFree();}
        dialog.Canceled+=Close;
        dialog.Confirmed+=()=>{
            var indices=_modulePicker.GetSelectedItems();if(indices.Length!=1||!Capture())return;
            var spec=FoolPrototypeCatalog.Modules.Registry.Get(_modulePicker.GetItemMetadata(indices[0]).AsString());
            _draft.Cards.Single(c=>c.Id==_selected).Effects.Add(new(){InstanceId="m"+Guid.NewGuid().ToString("N")[..10],Template=spec.Id,Extension=spec.Extension,Timing=spec.Timing,Target=spec.Targets.OrderBy(x=>(int)x).First(),Numbers=spec.Parameters.ToDictionary(p=>p.Name,p=>new LevelNumber(Math.Clamp(1m,p.Minimum,p.Maximum)))});
            Render();_status.Text="已添加效果到草稿。";Close();
        };
        category.ItemSelected+=_=>Filter();search.TextChanged+=_=>Filter();Filter();dialog.PopupCenteredClamped(new(920,580),.9f);search.GrabFocus();
    }
}
