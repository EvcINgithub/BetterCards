using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Entities.Cards;

static class LegacyTextSmoke
{
    internal static async Task Run(Node root)
    {
        int checks=0;void Check(bool ok,string reason){if(!ok)throw new Exception("Legacy text: "+reason);checks++;}
        const string broken="[center][0.99] 计划妥当：每回合结束时，选择至多1张手牌保留。[/center]";
        bool reproduced=false;try{MegaLabelHelper.ParseBbcode(broken);}catch(InvalidOperationException ex){reproduced=ex.Message.Contains("expected 0.99");}
        Check(reproduced,"Reproduce exact supplied log error with native parser");
        var safe=ModularPresentation.SafeVersionLabels(broken);
        MegaLabelHelper.ParseBbcode(safe);Check(safe.Contains("【0.99】")&&safe.StartsWith("[center]")&&safe.EndsWith("[/center]"),"Keep markup and readable version");
        var original=ModularRuntime.Profiles.SelectedId;
        var sources=BuiltIn099Profiles.Read().Concat(HistoricalProfiles.Read()).ToArray();
        int cards=0;
        var untranslated=new Dictionary<string,string>();
        void CheckText(FoolPrototypeCard card)
        {
            var text=card.GetDescriptionForPile(PileType.None);
            MegaLabelHelper.ParseBbcode("[center]"+text+"[/center]");
            var plain=WordingExport.Plain(text);
            foreach(System.Text.RegularExpressions.Match match in System.Text.RegularExpressions.Regex.Matches(plain,@"[A-Za-z]{2,}|[{}]"))
                untranslated.TryAdd(match.Value,card.Title+"："+plain);
        }
        foreach(var (id,_) in sources){
            ModularRuntime.SelectProfile(id);
            foreach(var canonical in ModularRuntime.Cards){
                var card=(FoolPrototypeCard)canonical.ToMutable();
                // Exercise exactly the formatted text consumed by the native card widget.
                CheckText(card);cards++;
                if(card.IsUpgradable){card.UpgradeInternal(true);CheckText(card);}
            }
        }
        Check(cards>10000,"All bundled historical profile cards parsed");
        Check(untranslated.Count==0,"Untranslated text or unresolved variable: "+string.Join("\n",untranslated.Values.Distinct()));
        // Existing real-engine checks cover choosing zero/one/two cards, stacking and descriptions.
        await Silent099Smoke.Run(root);
        ModularRuntime.SelectProfile(original);
        GD.Print($"PASS: {checks} legacy text checks; {cards} historical card descriptions and available upgrades parsed by native BBCode parser.");
    }
}
