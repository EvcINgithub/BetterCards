using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;
internal sealed partial class ModularEditorOverlay
{
    private void RestoreFromBase()
    {
        if(_selected==null||!Capture())return;
        var card=_draft.Cards.Single(c=>c.Id==_selected);var bases=BundledProfileCatalog.Current();
        var dialog=new ConfirmationDialog{Title="从内置底版恢复单张卡牌",OkButtonText="恢复此牌",CancelButtonText="取消",DialogHideOnOk=false};AddChild(dialog);
        var body=new VBoxContainer();dialog.AddChild(body);var picker=new OptionButton();body.AddChild(picker);
        foreach(var profile in bases)picker.AddItem(profile.Name);
        var compare=new HBoxContainer();body.AddChild(compare);compare.AddChild(new Label{Text="当前草稿 · "+card.Name+"\n费用："+card.Cost.At(0)+"\n"+ModularPresentation.LocalizeDescription(FoolPrototypeCatalog.Modules.Registry.Describe(card,0)),AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new(300,240),SizeFlagsHorizontal=SizeFlags.ExpandFill});var preview=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new(300,240),SizeFlagsHorizontal=SizeFlags.ExpandFill};compare.AddChild(preview);
        ModularCardDefinition? original=null;
        void Refresh(){
            original=bases[picker.Selected].Configuration.Cards.FirstOrDefault(c=>c.Id==card.Id)
                ??bases[picker.Selected].Configuration.Cards.FirstOrDefault(c=>c.Replaces!=null&&c.Replaces==(card.Replaces??card.SourceCard));
            dialog.GetOkButton().Disabled=original==null;
            preview.Text=original==null?"所选内置底版不包含这张卡牌，不会自动回退到其他版本。":$"将把「{original.Name}」的属性、数值、关键词与效果恢复为所选内置底版（保留当前卡牌身份与卡图）。\n基础能量：{original.Cost.At(0)}\n"+ModularPresentation.LocalizeDescription(FoolPrototypeCatalog.Modules.Registry.Describe(original,0));
        }
        picker.ItemSelected+=_=>Refresh();dialog.Canceled+=dialog.QueueFree;
        dialog.Confirmed+=()=>{if(original==null)return;var replacement=ConfigurationJson.Read<ModularCardDefinition>(ConfigurationJson.Write(original)) with {Id=card.Id,Replaces=card.Replaces,SourceCard=card.SourceCard,Artwork=card.Artwork,StartingCopies=card.Replaces==null?card.StartingCopies:original.StartingCopies};_draft.Cards[_draft.Cards.FindIndex(c=>c.Id==card.Id)]=replacement;Render();_status.Text="已从内置底版「"+bases[picker.Selected].Name+"」恢复此牌至当前草稿，保存方案后生效。";dialog.QueueFree();};
        Refresh();dialog.PopupCenteredClamped(new Vector2I(850,500),.9f);
    }
    private void ShowBatchEdit()
    {
        if(!Capture())return;
        var ids=_cards.GetSelectedItems().Where(i=>i>=0&&i<_visible.Count).Select(i=>_visible[i].Id).ToHashSet();
        if(ids.Count==0){_status.Text="请先选择要批量修改的卡牌。";return;}
        var dialog=new ConfirmationDialog{Title="批量修改选中卡牌",OkButtonText="应用到草稿",CancelButtonText="取消",DialogHideOnOk=false};AddChild(dialog);
        var body=new VBoxContainer();dialog.AddChild(body);
        var reward=Options(["keep","on","off"],"keep",["奖励池设置保持不变","全部开启「加入奖励池」","全部关闭「加入奖励池」"]);body.AddChild(reward);
        var category=Options(["none","damage","block","cost"],"none",["不缩放数值","伤害基值与每级变化","格挡基值与每级变化","能量费用基值与每级变化"]);body.AddChild(category);
        var factor=Number(100,0,1000);factor.Suffix="%";body.AddChild(factor);var shortcuts=new HBoxContainer();body.AddChild(shortcuts);foreach(var v in new[]{80,100,120,150})Button(shortcuts,v+"%",()=>factor.Value=v);
        body.AddChild(new Label{Text="缩放结果四舍五入为整数，并保留原有上下限。仅调整可明确识别的伤害/格挡/能量参数，不会改动次数、倍率、状态层数或开关。",AutowrapMode=TextServer.AutowrapMode.WordSmart});
        var preview=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart};body.AddChild(preview);CardConfiguration? result=null;
        void Refresh(){
            result=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(_draft));int changed=0;var examples=new List<string>();
            LevelNumber Scale(LevelNumber n)=>n with {Base=decimal.Round(n.Base*(decimal)factor.Value/100,0,MidpointRounding.AwayFromZero),PerLevel=decimal.Round(n.PerLevel*(decimal)factor.Value/100,0,MidpointRounding.AwayFromZero)};
            foreach(var card in result.Cards.Where(c=>ids.Contains(c.Id)).ToArray()){
                var edited=card with {RewardEligible=Selected(reward) switch{"on"=>null,"off"=>false,_=>card.RewardEligible}};
                if(Selected(category)=="cost"){edited=edited with{Cost=Scale(card.Cost)};changed++;examples.Add(card.Name+"：能量 "+card.Cost.Base+" → "+edited.Cost.Base);}
                foreach(var e in edited.Effects)foreach(var p in e.Numbers.Keys.ToArray()){
                    bool match=Selected(category) switch{
                        "damage"=>p is "Damage" or "OstyDamage" || p=="amount"&&(e.Template.StartsWith("Damage")||e.Template.StartsWith("Shoot")),
                        "block"=>p=="Block" || p=="amount"&&e.Template=="GainBlock",_=>false};
                    if(!match)continue;var old=e.Numbers[p];e.Numbers[p]=Scale(old);changed++;examples.Add(card.Name+"："+p+" "+old.Base+" → "+e.Numbers[p].Base);
                }
                result.Cards[result.Cards.FindIndex(c=>c.Id==edited.Id)]=UseUnlimitedBounds(edited);
            }
            preview.Text=$"已选 {ids.Count} 张牌，预计调整 {changed} 个数值参数。\n"+string.Join("\n",examples.Take(6));
            var errors=FoolPrototypeCatalog.Modules.Registry.Validate(result);dialog.GetOkButton().Disabled=errors.Count>0;
            if(errors.Count>0)preview.Text+="\n无法应用："+errors[0];
        }
        reward.ItemSelected+=_=>Refresh();category.ItemSelected+=_=>Refresh();factor.ValueChanged+=_=>Refresh();
        dialog.Confirmed+=()=>{if(result==null)return;_draft=result;_cardIndex.Clear();RefreshCards();Render();_status.Text="批量修改已写入当前草稿，点击「保存方案」后生效。";dialog.QueueFree();};dialog.Canceled+=dialog.QueueFree;Refresh();dialog.PopupCenteredClamped(new Vector2I(850,580),.9f);
    }
}
