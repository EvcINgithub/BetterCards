using BetterCards.Core;
namespace BetterCards.Modular;

internal sealed record SelectedCardTransferResult(CardConfiguration Configuration,int Replaced,int Added,string[] ReplacedNames);
internal static class SelectedCardTransfer
{
    internal static SelectedCardTransferResult Build(CardConfiguration target,CardConfiguration source,IReadOnlySet<string> ids,bool independent)
    {
        if(ids.Count==0)throw new InvalidDataException("请先选择要复制的卡牌。");
        var selected=source.Cards.Where(c=>ids.Contains(c.Id)).ToArray();
        if(selected.Length!=ids.Count)throw new InvalidDataException("选中的卡牌已变化，请重新选择。");
        var result=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(target));
        int replaced=0,added=0;var names=new List<string>();
        foreach(var original in selected){
            var card=independent?CustomCards.Copy(original):ConfigurationJson.Read<ModularCardDefinition>(ConfigurationJson.Write(original));
            var matches=independent?[]:result.Cards.Select((c,i)=>(Card:c,Index:i)).Where(p=>p.Card.Id==card.Id||(card.Replaces!=null&&p.Card.Replaces==card.Replaces)).ToArray();
            if(matches.Length>1)throw new InvalidDataException("「"+card.Name+"」对应目标中的多张卡牌，无法安全替换。请先调整冲突，或复制为独立新牌。");
            if(matches.Length==1){var match=matches[0];names.Add(match.Card.Name);result.Cards[match.Index]=card;replaced++;}
            else{result.Cards.Add(card);added++;}
        }
        // Only selected definitions change: scope, run rules and unselected tokens stay with target.
        result=CardDependencies.PinSpecials(result);
        ModularRuntime.ValidateComplete(result);
        return new(result,replaced,added,names.ToArray());
    }
}
