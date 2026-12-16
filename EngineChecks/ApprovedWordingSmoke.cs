using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using System.Text.Json;
using System.Text.RegularExpressions;

internal static class ApprovedWordingSmoke
{
    internal static void Run()
    {
        int checks=0;
        void Check(bool ok,string why){if(!ok)throw new Exception("Approved wording: "+why);checks++;}
        var root=System.IO.Path.GetFullPath(System.IO.Path.Combine(ProjectSettings.GlobalizePath("res://"),".."));
        var review=System.IO.Path.Combine(root,"动作效果名称与显示文案审核表.md");
        var original=System.IO.File.ReadAllBytes(review);
        var samples=JsonDocument.Parse(System.IO.File.ReadAllText(System.IO.Path.Combine(root,"reference/checks/approved-wording.json")));
        var registry=FoolPrototypeCatalog.Modules.Registry;
        var fingerprint=RunConfiguration.Start("approved-wording",ModularRuntime.AllDefaults,registry).Fingerprint;
        var differences=new List<object>();
        string Visible(string text)=>WordingExport.Plain(Regex.Replace(text,@"\[img\](.*?)\[/img\]",m=>m.Groups[1].Value.Contains("star_icon")?"★":"⚡"));
        string Comparable(string text){
            text=Regex.Replace(text,@"\s+","");
            text=Regex.Replace(text,@"⚡{5,}|★{5,}",m=>m.Length+m.Value[..1]);
            return text;
        }
        FoolPrototypeCard Preview(string template,EffectTarget target,Dictionary<string,LevelNumber> values)=>CustomCards.ArtPreview(CustomCards.Placeholder with{
            Cost=new(0),XCost=false,StarCost=null,StarXCost=false,Keywords=[],KeywordChanges=[],RewardPool="Regent",VisualPool="Regent",MaximumUpgradeLevel=1,
            Effects=[new(){InstanceId="review",Template=template,Target=target,Timing=registry.Get(template).Timing,Numbers=values}]
        },"APPROVED_WORDING");
        foreach(var row in samples.RootElement.EnumerateArray()){
            var id=row.GetProperty("id").GetString()!;var target=Enum.Parse<EffectTarget>(row.GetProperty("target").GetString()!);
            var values=row.GetProperty("parameters").EnumerateObject().ToDictionary(p=>p.Name,p=>new LevelNumber(p.Value.GetDecimal()));
            var card=Preview(id,target,values);var actual=Visible(card.GetDescriptionForPile(PileType.None));
            Check(!string.IsNullOrWhiteSpace(actual)&&!Regex.IsMatch(actual,@"\{[^}]*\}"),id+" unresolved card text: "+actual);
            Check(!actual.Contains("卡面改为")&&!actual.Contains("数值>")&&!actual.Contains("与原版一致"),id+" review notes leaked");
            var expected=id=="ApplySelf.CompostPower"
                ?Visible(RoleCatalog.Native("Compost").ToMutable().GetDescriptionForPile(PileType.None))
                :row.GetProperty("expected").GetString()!;
            if(Comparable(actual)!=Comparable(expected)){
                differences.Add(new{id,target=target.ToString(),expected,actual});
                // The Claw note explicitly permits preserving the modular explanation.
                Check(id=="Role.Claw.0","Review sample differs: "+id+" "+target+" / "+actual+" / expected "+expected);
            }
            // Exercise every editable parameter separately. This catches missing aliases,
            // forgotten dynamic variables and format errors beyond the review's fixed sample.
            foreach(var parameter in registry.Get(id).Parameters){
                var next=Math.Min(parameter.Maximum,values[parameter.Name].Base+1);
                var changed=new Dictionary<string,LevelNumber>(values){[parameter.Name]=new(values[parameter.Name].Base,next-values[parameter.Name].Base)};
                var upgraded=Preview(id,target,changed);upgraded.SetWorkshopPreviewLevel(1);
                var text=upgraded.GetDescriptionForPile(PileType.None);
                Check(!string.IsNullOrWhiteSpace(text)&&!Regex.IsMatch(text,@"\{[^}]*\}"),id+" changed "+parameter.Name+": "+text);
            }
        }
        string Text(string id,params (string key,decimal value)[] values)=>Visible(Preview(id,registry.Get(id).Targets.First(),values.ToDictionary(p=>p.key,p=>new LevelNumber(p.value))).GetDescriptionForPile(PileType.None));
        Check(Text("Legacy099.Discovery",("count",4)).Contains("从4张随机牌中选择1张"),"Discovery selection count was bound to option count");
        Check(Text("Role.RocketPunch.0",("Damage",13),("Cards",3)).Contains("抽3张牌。\n每当你生成状态牌时，此牌的耗能将在下一次打出前减少1⚡"),"Rocket Punch cost reduction tied to draw count");
        Check(Text("RolePower.RollingBoulderPower",("amount",8)).Contains("造成8点伤害，然后将该伤害增加5点"),"Rolling Boulder fixed growth changed");
        foreach(int amount in new[]{1,2,4,5,8}){
            var text=Text("GainStars",("amount",amount));
            Check(text=="获得"+(amount<5?new string('★',amount):amount+"★")+"。","Native star icons: "+text);
        }
        Check(ModularEditorOverlay.ModuleTitle(registry.Get("ApplySelf.LegacyKiVerse"))=="叽 诗句（0.113）","Legacy Ki name");
        Check(ModularEditorOverlay.ModuleTitle(registry.Get("History101.RecipientArsenal"))=="武器库（0.101）","Arsenal name");
        Check(ModularEditorOverlay.ModuleTitle(registry.Get("RolePower.StarNextTurnPower"))=="下回合星能","Next turn stars name");
        Check(RunConfiguration.Start("approved-wording",ModularRuntime.AllDefaults,registry).Fingerprint==fingerprint,"Wording changed gameplay configuration");
        Check(System.IO.File.ReadAllBytes(review).SequenceEqual(original),"Annotated user document changed");
        System.IO.File.WriteAllText(System.IO.Path.Combine(root,"reference/checks/approved-wording-differences.json"),JsonSerializer.Serialize(differences,new JsonSerializerOptions{WriteIndented=true,Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping}));
        GD.Print($"PASS: {checks} approved wording checks; {differences.Count} rendered/sample differences recorded for inspection.");
    }
}
