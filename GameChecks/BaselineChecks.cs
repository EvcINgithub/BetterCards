using System.Text.Json;
using BetterCards.Modular;
using MegaCrit.Sts2.Core.Entities.Cards;
static class BaselineChecks
{
    public static void Run()
    {
        using var document=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"fool-0.113-live-metadata.json")));
        var checks=0;void Check(bool value,string name){if(!value)throw new Exception("0.113 baseline: "+name);checks++;}
        foreach(var row in document.RootElement.EnumerateArray()){
            var name=row.GetProperty("name").GetString()!;
            var card=ModularRuntime.Cards.Single(c=>c.GetType().Name=="BetterCardsFool_113_"+name);
            Check(card.EnergyCost.Canonical==row.GetProperty("cost").GetInt32(),name+" cost");
            Check(card.Type.ToString()==row.GetProperty("type").GetString(),name+" type");
            Check(card.Rarity.ToString()==row.GetProperty("rarity").GetString(),name+" rarity");
            Check(card.Tags.Select(x=>x.ToString()).ToHashSet().SetEquals(row.GetProperty("tags").EnumerateArray().Select(x=>x.GetString()!)),name+" tags");
            Check(card.Keywords.Select(x=>x.ToString()).ToHashSet().SetEquals(row.GetProperty("keywords").EnumerateArray().Select(x=>x.GetString()!)),name+" keywords");
            Check(card.MultiplayerConstraint.ToString()==row.GetProperty("multiplayer").GetString(),name+" multiplayer");
            Check(card.CanBeGeneratedInCombat==row.GetProperty("canGenerate").GetBoolean(),name+" random generation");
            var upgraded=card.ToMutable();if(upgraded.IsUpgradable)upgraded.UpgradeInternal(true);
            Check(upgraded.Keywords.Select(x=>x.ToString()).ToHashSet().SetEquals(row.GetProperty("keywordsUpgraded").EnumerateArray().Select(x=>x.GetString()!)),name+" upgraded keywords");
            // Numeric inventory comparison complements the explicit finite-template behavior tests.
            // Growth's two zero values are synthetic counters; its real parameter is per-sadness stretch.
            foreach(var variable in row.GetProperty("before").EnumerateObject()){
                if(name=="Growth" && variable.Name is "CalculationBase" or "CalculatedStretch")continue;
                var before=variable.Value.GetDecimal();var after=row.GetProperty("after").GetProperty(variable.Name).GetDecimal();
                Check(card.Definition.Effects.SelectMany(e=>e.Numbers.Values).Any(n=>n.At(0)==before && n.At(1)==after),name+" numeric pair "+variable.Name+" "+before+" -> "+after);
            }
        }
        Console.WriteLine($"PASS: {checks} baseline metadata/numeric inventory checks against the original 0.113 DLL export.");
    }
}
