using System.Security.Cryptography;
using System.Text;
using BetterCards.Core;
namespace BetterCards.Modular;
internal static class DeltaProfileCode
{
    private sealed record Delta(string Format,int Version,string BaseId,string BaseHash,string Name,string Description,CardConfiguration Header,List<ModularCardDefinition> Changed,string[] Removed,string[]? Order);
    private static string Hash(CardConfiguration c)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ConfigurationJson.Write(c))));
    internal static string Encode(ConfigurationProfileDocument document)
    {
        string? best=null;
        foreach(var baseline in BundledProfileCatalog.Current()){
            var originals=baseline.Configuration.Cards.ToDictionary(c=>c.Id,c=>ConfigurationJson.Write(c));
            var changed=document.Configuration.Cards.Where(c=>!originals.TryGetValue(c.Id,out var original)||original!=ConfigurationJson.Write(c)).ToList();
            var currentIds=document.Configuration.Cards.Select(c=>c.Id).ToArray();var removed=originals.Keys.Except(currentIds).ToArray();
            var naturalOrder=originals.Keys.Except(removed).Concat(currentIds.Where(id=>!originals.ContainsKey(id)));
            var order=naturalOrder.SequenceEqual(currentIds)?null:currentIds;
            var delta=new Delta("BetterCards.Delta",1,baseline.Id,Hash(baseline.Configuration),document.Name,document.Description,document.Configuration with{Cards=[]},changed,removed,order);
            var code="BC2."+ProfileShareCode.Encode(ConfigurationJson.Write(delta))[4..];if(best==null||code.Length<best.Length)best=code;
        }
        return best??throw new InvalidOperationException("没有可用底版。");
    }
    internal static string Decode(string code)
    {
        var compact=string.Concat(code.Where(c=>!char.IsWhiteSpace(c)));
        if(!compact.StartsWith("BC2.",StringComparison.Ordinal))return ProfileShareCode.Decode(code);
        var delta=ConfigurationJson.Read<Delta>(ProfileShareCode.Decode("BC1."+compact[4..]));
        if(delta.Format!="BetterCards.Delta"||delta.Version!=1||delta.Header.Cards.Count!=0||delta.Removed.Distinct().Count()!=delta.Removed.Length||delta.Changed.Select(c=>c.Id).Distinct().Count()!=delta.Changed.Count)throw new InvalidDataException("增量方案结构无效。");
        var baseline=BundledProfileCatalog.Current().FirstOrDefault(p=>p.Id==delta.BaseId);
        if(baseline!=null && Hash(baseline.Configuration)!=delta.BaseHash){
            baseline=BundledProfileCatalog.Current(false).FirstOrDefault(p=>p.Id==delta.BaseId);
            if(baseline!=null && Hash(baseline.Configuration)!=delta.BaseHash)
                baseline=BundledProfileCatalog.PreviousSplits(baseline.Configuration)
                    .Where(config=>Hash(config)==delta.BaseHash).Select(config=>baseline with {Configuration=config}).FirstOrDefault();
        }
        if(baseline==null||Hash(baseline.Configuration)!=delta.BaseHash)throw new InvalidDataException("内置底版与分享者不一致。请使用相同 Mod 版本，或让分享者提供完整方案码／JSON。");
        var cards=baseline.Configuration.Cards.ToDictionary(c=>c.Id);
        foreach(var id in delta.Removed)if(!cards.Remove(id))throw new InvalidDataException("增量删除了不存在的牌。");
        var order=baseline.Configuration.Cards.Select(c=>c.Id).Except(delta.Removed).ToList();
        foreach(var c in delta.Changed){if(delta.Removed.Contains(c.Id))throw new InvalidDataException("增量对同一身份同时修改和删除。");if(!cards.ContainsKey(c.Id))order.Add(c.Id);cards[c.Id]=c;}
        if(delta.Order!=null){if(delta.Order.Length!=cards.Count||!delta.Order.ToHashSet().SetEquals(cards.Keys))throw new InvalidDataException("增量卡牌顺序无效。");order=delta.Order.ToList();}
        var configuration=delta.Header with{Cards=order.Select(id=>cards[id]).ToList()};
        ModularRuntime.ValidateComplete(configuration);
        return ConfigurationJson.Write(new ConfigurationProfileDocument("BetterCards.Profile",1,delta.Name,delta.Description,configuration));
    }
}
