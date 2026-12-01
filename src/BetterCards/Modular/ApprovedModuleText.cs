using System.Globalization;
using System.Text.RegularExpressions;
using BetterCards.Core;

namespace BetterCards.Modular;

// Presentation only: parameter references remain connected to the existing dynamic variables.
internal static partial class ApprovedModuleText
{
    internal sealed record Entry(string Text, Dictionary<string,decimal> HiddenDefaults);
    private static readonly Regex Tokens=new(@"\{(?<key>[A-Za-z][A-Za-z0-9_]*)(?::(?<format>[A-Za-z]+))?\}");
    internal static string? Describe(EffectDefinition effect, Func<string,string> number, Func<string,decimal> value, bool cardText)
    {
        if(!Entries.TryGetValue(effect.Template+"|"+effect.Target,out var entry))return null;
        // Wither's card face reports the current damage. Its growth rule belongs in the editor.
        bool showHiddenModes = !cardText || effect.Template != "History105.Wither";
        if(showHiddenModes && entry.HiddenDefaults.Any(p=>value(p.Key)!=p.Value))return null;
        if(effect.Numbers.ContainsKey("amount") && value("amount")<0 &&
            (effect.Template.StartsWith("RolePower.")||effect.Template.StartsWith("Apply.")))return null;
        return Tokens.Replace(entry.Text,match=>{
            var key=match.Groups["key"].Value;
            if(key=="energyIcon")return cardText?"{energyPrefix:energyIcons(1)}":"能量";
            if(key=="starIcon")return cardText?"[img]res://images/packed/sprite_fonts/star_icon.png[/img]":"星能";
            var n=number(key);var v=value(key);
            return match.Groups["format"].Value switch {
                ""=>n,
                "one"=>v==1?"一":n,
                "two"=>v==2?"两":n,
                "double"=>v==2?"双倍":n+"倍",
                "flip"=>v==2?"翻倍":"变为"+n+"倍",
                "percentDamage"=>v==100?"双倍伤害":n+"%额外伤害",
                "percentFlip"=>v==100?"翻倍":"增加"+n+"%",
                "repeat"=>v==1?"":n+"次",
                "times"=>v==1?"":"的"+n+"倍",
                "upgrade"=>v>0?"+":"",
                "upgraded"=>v>0?"已升级的":"",
                "topCards"=>v==1?"牌":n+"张牌",
                "baseDraw"=>v==0?"":"抽"+n+"张牌，然后",
                "baseDamage"=>v==0?"":n+"+",
                "extraDraw"=>v==0?"":"额外抽"+n+"张牌。",
                "extraHits"=>v==0?"":"额外命中"+n+"次。",
                "stacks"=>v==1?"":"叠加"+n+"层。",
                "turns"=>v==1?"在本回合":"在接下来"+n+"回合内",
                "nextTurns"=>v==1?"下一回合":"下"+n+"个回合",
                "firstCards"=>v==1?"第一张":"前"+n+"张",
                "firstTimes"=>v==1?"第一次":"前"+n+"次",
                "firstPlays"=>v==1?"首次":"前"+n+"次",
                "copies"=>v==1?"复制品":n+"张复制品",
                "these"=>v==1?"这张牌":"这些牌",
                "equal"=>v==1?"等量":n+"倍",
                "same"=>v==1?"相等":n+"倍",
                "twice"=>(v*2).ToString(CultureInfo.InvariantCulture),
                _=>throw new InvalidDataException("Unknown reviewed wording format: "+match.Value)
            };
        });
    }
}
