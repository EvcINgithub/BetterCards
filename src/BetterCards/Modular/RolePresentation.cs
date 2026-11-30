using System.Text.RegularExpressions;
using BetterCards.Core;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
namespace BetterCards.Modular;
internal static class RolePresentation
{
    internal static string Describe(RoleAction action,EffectDefinition effect,int level)
    {
        if(action.Name=="MadScience")return SpecialPresentation.Science(effect,k=>effect.Numbers[k].At(level).ToString());
        var native=RoleCatalog.Native(action.Name);var title=RoleText.Titles.GetValueOrDefault(native.Id.Entry,action.Name);
        var raw=RoleText.Descriptions.GetValueOrDefault(RoleCatalog.Key(action),title);
        var upgraded=effect.Numbers.TryGetValue("upgradeMode",out var mode)?mode.At(level)>0:level>0;
        raw=ReviewedModuleText.NormalizeRole(ResolveUpgrade(raw,upgraded),RoleCatalog.Key(action));
        if(LocManager.Instance==null)return title+"："+string.Join("，",effect.Numbers.Select(p=>p.Key+" "+p.Value.At(level)));
        var key="BETTER_CARDS_EFFECT_"+action.Name+"_"+action.Step;
        LocManager.Instance.GetTable("cards").MergeWith(new(){[key]=raw});var text=new LocString("cards",key);
        text.Add("InCombat",false);text.Add("IfUpgraded",upgraded);text.Add("GainsBlock",action.GrantsBlock);text.Add("TargetType",effect.Target switch{EffectTarget.AllEnemies=>"AllEnemies",EffectTarget.SelectedEnemy=>"AnyEnemy",_=>"Self"});
        text.Add("OnTable",false);text.Add("IsTargeting",false);text.Add("IsOstyAlive",false);text.Add("energyPrefix",action.Pool.ToLowerInvariant());text.Add("singleStarIcon","星能");
        foreach(var pair in effect.Numbers){var variable=native.DynamicVars.TryGetValue(pair.Key,out var source)?source.Clone():new DynamicVar(pair.Key,0);variable.BaseValue=pair.Value.At(level);text.Add(variable);}
        foreach(var v in native.DynamicVars.Values.Where(v=>v is CalculatedVar))text.Add(new DynamicVar(v.Name,effect.Numbers.GetValueOrDefault("CalculationBase")?.At(level)??0));
        var formatted=Regex.Replace(text.GetFormattedText(),@"\[img\](.*?)\[/img\]",m=>m.Groups[1].Value.Contains("star_icon")?"星能":"能量");
        return title+"："+Regex.Replace(formatted,@"\[/?(?:gold|red|blue|green|purple|b|i)\]","");
    }
    internal static string Description(FoolPrototypeCard card,EffectDefinition effect)
    {
        if(effect.Template.StartsWith("Role.MadScience."))return SpecialPresentation.Science(effect,k=>"{"+effect.InstanceId+"_"+k+":diff()}",card.Type,(MegaCrit.Sts2.Core.Models.Events.TinkerTime.RiderEffect)card.SpecialScienceRiderChoice);
        var text=RoleText.Descriptions[effect.Template];
        if(effect.Template=="Role.MyShinies.0" && card.Value(effect,"CalculationBase")==0)text="你每拥有{Gold:diff()}[gold]金币[/gold]，造成{Damage:diff()}点伤害。{InCombat:\n（命中{CalculatedHits:diff()}次）|}";
        var upgrade=effect.Numbers.TryGetValue("upgradeMode",out var mode)?mode.At(card.CurrentUpgradeLevel)>0:card.IsUpgraded;
        text=ReviewedModuleText.NormalizeRole(ResolveUpgrade(text,upgrade),effect.Template);
        foreach(var variable in card.DynamicVars.Keys.Where(k=>k.StartsWith(effect.InstanceId+"_",StringComparison.Ordinal))){
            var name=variable[(effect.InstanceId.Length+1)..];text=text.Replace("{"+name+":","{"+variable+":").Replace("{"+name+"}","{"+variable+"}");
        }
        return text;
    }
    private static string ResolveUpgrade(string text,bool upgraded)
    {
        const string marker="{IfUpgraded:show:";
        while(text.IndexOf(marker,StringComparison.Ordinal) is var start && start>=0){
            var level=0;var split=-1;var end=start+marker.Length;
            for(;end<text.Length;end++){
                if(text[end]=='{')level++;
                else if(text[end]=='}'){if(level==0)break;level--;}
                else if(text[end]=='|' && level==0)split=end;
            }
            if(end>=text.Length)break;
            text=text[..start]+(upgraded?text[(start+marker.Length)..(split<0?end:split)]:split<0?"":text[(split+1)..end])+text[(end+1)..];
        }
        return text;
    }
}
