using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Entities.Cards;
using System.Text.Json;
using System.Text.RegularExpressions;
static class WordingExport
{
    internal static string Plain(string t)=>Regex.Replace(Regex.Replace(t,@"\[img\](.*?)\[/img\]",m=>m.Groups[1].Value.Contains("star_icon")?"星能":"能量"),@"\[/?[a-zA-Z]+(?:=[^\]]*)?\]","");
    internal static void Run()
    {
        var root=System.IO.Path.GetFullPath(System.IO.Path.Combine(ProjectSettings.GlobalizePath("res://"),".."));
        var legacy=ModularRuntime.ImportProfile(System.IO.File.ReadAllText(System.IO.Path.Combine(root,"reference/silent-0.99.profile.json")),"legacy");
        var results=new List<object>();
        foreach(var (id,profile) in new[]{("builtin-all-0114","0114"),("builtin-fool-0113","0113"),(legacy.Id,"099")}){
            ModularRuntime.SelectProfile(id);
            foreach(var canonical in ModularRuntime.Cards.Where(c=>profile!="099"||c.Definition.Effects.Any(e=>e.Template.StartsWith("Legacy099.")))){
                var card=(FoolPrototypeCard)canonical.ToMutable();
                for(var level=0;level<2;level++){
                    if(level>0&&card.IsUpgradable)card.UpgradeInternal(true);
                    var text=Plain(card.GetDescriptionForPile(PileType.None));
                    var effects=card.ActiveEffects.Select(e=>{
                        var raw=ModularPresentation.Description(card,[e]);var key="BETTER_CARDS_WORDING_EXPORT.description";
                        LocManager.Instance.GetTable("cards").MergeWith(new(){[key]=raw});var loc=new LocString("cards",key);card.DynamicVars.AddTo(loc);ResourcePresentation.AddArguments(card,loc);
                        // CardModel normally provides these contextual keys.
                        loc.Add("InCombat",false);loc.Add("IfUpgraded",card.IsUpgraded);loc.Add("GainsBlock",card.GainsBlock);loc.Add("TargetType",card.TargetType.ToString());loc.Add("OnTable",false);loc.Add("IsTargeting",false);loc.Add("IsOstyAlive",false);loc.Add("energyPrefix",card.Definition.VisualPool.ToLowerInvariant());loc.Add("singleStarIcon","星能");
                        return new{definition=e,raw,text=Plain(loc.GetFormattedText())};
                    }).ToArray();
                    results.Add(new{profile,id=card.DefinitionId,level,text,effects});
                }
            }
        }
        System.IO.File.WriteAllText(System.IO.Path.Combine(root,"reference/wording-actual.json"),JsonSerializer.Serialize(results,ConfigurationJson.Options));
        GD.Print("PASS: exported "+results.Count+" wording views.");
    }
}
