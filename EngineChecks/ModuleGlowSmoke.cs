using System.Reflection;
using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

internal static class ModuleGlowSmoke
{
    internal static async Task Run()
    {
        var previous=ModularRuntime.Profiles.SelectedId;
        try
        {
            ModularRuntime.SelectProfile("builtin-history-114");
            var types=typeof(CardModel).Assembly.GetTypes().Where(t=>t.Namespace=="MegaCrit.Sts2.Core.Models.Cards"
                && t.GetProperties(BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.DeclaredOnly)
                    .Any(p=>p.Name is "ShouldGlowGoldInternal" or "ShouldGlowRedInternal")).ToArray();
            Check(types.Length==55,"Native glow inventory changed");
            using(var battle=new RoleMechanismSmoke.Battle("glow-parity"))
            {
                battle.Reset();
                var pairs=types.Select(t=>{
                    var native=RoleCatalog.Native(t.Name);
                    var replacement=ModularRuntime.Replace(native);
                    Check(replacement is FoolPrototypeCard,t.Name+" missing modular definition");
                    Check(!replacement.ShouldGlowGold && !replacement.ShouldGlowRed,t.Name+" glows outside combat");
                    var cards=new[]{native,replacement}.Select(model=>{
                        var card=model.ToMutable();
                        card.Owner=battle.Player;
                        card.UpgradePreviewType=CardUpgradePreviewType.Combat;
                        return card;
                    }).ToArray();
                    return (t.Name,Native:cards[0],Modular:cards[1]);
                }).ToArray();
                void Compare(string state)
                {
                    foreach(var pair in pairs)
                    {
                        Check(pair.Native.ShouldGlowGold==pair.Modular.ShouldGlowGold,pair.Name+" gold / "+state);
                        Check(pair.Native.ShouldGlowRed==pair.Modular.ShouldGlowRed,pair.Name+" red / "+state);
                    }
                }
                Compare("empty piles");
                await PowerCmd.Apply<PoisonPower>(battle.Context,battle.Enemy,1,battle.Player.Creature,null);
                await PowerCmd.Apply<VulnerablePower>(battle.Context,battle.Enemy,1,battle.Player.Creature,null);
                await OstyCmd.Summon(battle.Context,battle.Player,10,null);
                ArrowCmd.GainArrowSlot(battle.Player);
                battle.Player.PlayerCombatState!.Energy=8;
                battle.Add("StrikeIronclad");battle.Add("DefendIronclad");battle.Add("StrikeIronclad",PileType.Draw);
                for(int i=0;i<5;i++)battle.Add("StrikeIronclad",PileType.Exhaust);
                for(int i=0;i<3;i++)await battle.Play("StrikeIronclad");
                Compare("powers, summon, arrows, turn history and piles");
                battle.Reset();
                Compare("after removing enemy powers and clearing piles");
            }
            var config=ModularRuntime.Draft;
            var drill=config.Cards.Single(c=>c.Replaces=="CARD.HEAVENLY_DRILL");
            var strike=config.Cards.Single(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");
            var effect=drill.Effects.Single();
            EffectDefinition At(string id,int threshold,int from,int? through)=>effect with
            {
                InstanceId=id,FromLevel=from,ThroughLevel=through,
                Numbers=new(effect.Numbers){["Energy"]=new(threshold)}
            };
            var moved=strike with{Effects=[At("first",8,0,null),At("second",2,1,1)]};
            var removed=drill with{Effects=strike.Effects};
            var profile=ModularRuntime.CreateProfile("手牌高亮检查",config with{
                Cards=config.Cards.Select(c=>c.Id==strike.Id?moved:c.Id==drill.Id?removed:c).ToList()
            });
            try
            {
                ModularRuntime.SelectProfile(profile);
                using var battle=new RoleMechanismSmoke.Battle("moved-glow");
                var card=battle.Add("StrikeIronclad");
                var energy=battle.Player.PlayerCombatState!;
                energy.Energy=8;
                Check(card.ShouldGlowGold && !battle.Add("HeavenlyDrill").ShouldGlowGold,"Glow stayed with the original card");
                energy.Energy=2;
                Check(!card.ShouldGlowGold,"Inactive copy set the glow");
                card.UpgradeInternal(true);
                Check(card.ShouldGlowGold,"Second module ignored its own threshold");
                energy.Energy=1;
                Check(!card.ShouldGlowGold,"Glow stayed on below the edited threshold");
            }
            finally
            {
                ModularRuntime.SelectProfile("builtin-history-114");
                ModularRuntime.DeleteProfile(profile);
            }
            ModularRuntime.SelectProfile("builtin-history-113");
            using(var battle=new RoleMechanismSmoke.Battle("old-arrows-glow"))
            {
                var stab=battle.Add("ArrowStab");
                var rapidModel=ModularRuntime.Cards.Single(c=>c.Definition.Replaces=="CARD.RAPID_SHOT");
                var rapid=battle.State.CreateCard(rapidModel,battle.Player);
                PileType.Hand.GetPile(battle.Player).AddInternal(rapid,silent:true);
                var available=battle.Player.PlayerCombatState!.Arrows.Count(a=>a.IsAvailable);
                for(int i=0;i<available;i++)await ArrowCmd.TryShootArrow(battle.Player,battle.Context,rapid);
                Check(!stab.ShouldGlowGold && rapid.ShouldGlowRed,"0.113 after shooting the available arrows");
                ArrowCmd.GainArrowSlot(battle.Player);
                Check(stab.ShouldGlowGold && !rapid.ShouldGlowRed,"0.113 retrieved arrow");
            }
            ModularRuntime.SelectProfile("builtin-all-complete-0099");
            using(var battle=new RoleMechanismSmoke.Battle("old-exhaust-glow"))
            {
                var pact=battle.Add("PactsEnd");
                var needed=(int)pact.Value(pact.ActiveEffects.Single(),"count");
                for(int i=0;i<needed-1;i++)battle.Add("StrikeIronclad",PileType.Exhaust);
                Check(!pact.ShouldGlowGold,"0.99 exhaust threshold early");
                battle.Add("StrikeIronclad",PileType.Exhaust);
                Check(pact.ShouldGlowGold,"0.99 exhaust threshold met");
                var sacrifice=battle.Add("Sacrifice");
                Check(sacrifice.ShouldGlowRed,"0.99 missing Osty");
                await OstyCmd.Summon(battle.Context,battle.Player,10,null);
                Check(!sacrifice.ShouldGlowRed,"0.99 summoned Osty");
            }
        }
        finally { ModularRuntime.SelectProfile(previous); }
        GD.Print("PASS: gold and red parity for all 55 native glowing cards in three combat states, detached previews, moved effects, upgrade ranges, duplicate thresholds and historical 0.113/0.99 rules.");
    }

    private static void Check(bool ok,string message)
    {
        if(!ok)throw new Exception("Module glow: "+message);
    }
}
