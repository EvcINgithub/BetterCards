using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Text.Json;
static class Special099Export
{
 internal static void Run(){
  var ids=JsonSerializer.Deserialize<string[]>(System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://../reference/099-source/special-card-ids.json")))!;
  var items=new List<object>();
  foreach(var id in ids){var canonical=ModelDb.GetById<CardModel>(ModelId.Deserialize("CARD."+id));var levels=new List<object>();
   for(var level=0;level<=Math.Min(1,canonical.MaxUpgradeLevel);level++){var c=canonical.ToMutable();if(level>0)c.UpgradeInternal(true);levels.Add(new{level,cost=c.EnergyCost.GetWithModifiers(CostModifiers.None),stars=c.CurrentStarCost,keywords=c.Keywords.Select(k=>k.ToString()),vars=c.DynamicVars.ToDictionary(p=>p.Key,p=>p.Value.BaseValue),description=c.GetDescriptionForPile(PileType.None)});}
   items.Add(new{id,name=canonical.Title,pool=canonical.Pool.GetType().Name,type=canonical.Type.ToString(),rarity=canonical.Rarity.ToString(),maxUpgrade=canonical.MaxUpgradeLevel,levels});
  }
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../reference/099-source/special-native-0114.json"),JsonSerializer.Serialize(items,new JsonSerializerOptions{WriteIndented=true}));GD.Print("PASS: native special-card export "+items.Count);
 }
}
