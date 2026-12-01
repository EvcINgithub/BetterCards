using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

static class Silent099Smoke
{
    private static FoolPrototypeCard Follow(RoleMechanismSmoke.Battle b) {var c=(FoolPrototypeCard)b.State.CreateCard(ModelDb.GetById<CardModel>(ModelId.Deserialize("CARD.BETTER_CARDS_CUSTOM_SILENT_099_FOLLOW_THROUGH")),b.Player);PileType.Play.GetPile(b.Player).AddInternal(c,silent:true);return c;}
    internal static async Task Run(Node parent)
    {
        var checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Silent 0.99: "+why);checks++;}
        var path=System.IO.Path.GetFullPath(System.IO.Path.Combine(ProjectSettings.GlobalizePath("res://"),"../reference/silent-0.99.profile.json"));
        var json=System.IO.File.ReadAllText(path);var selected=ModularRuntime.Profiles.SelectedId;
        var profile=ModularRuntime.ImportProfile(json,"ignored");
        Check(ModularRuntime.Profiles.SelectedId==selected,"Import activated profile");
        Check(profile.Description.Contains("0.9.0"),"Profile metadata missing");
        ModularRuntime.SelectProfile(profile.Id);
        foreach(var name in new[]{"BladeOfInk","Expertise","MementoMori","Outbreak","WellLaidPlans","FollowThrough"}){
            var card=(FoolPrototypeCard)(name=="FollowThrough"?ModelDb.GetById<CardModel>(ModelId.Deserialize("CARD.BETTER_CARDS_CUSTOM_SILENT_099_FOLLOW_THROUGH")):ModularRuntime.Replace(RoleCatalog.Native(name))).ToMutable();
            for(var level=0;level<2;level++){
                if(level>0)card.UpgradeInternal(true);
                var text=card.GetDescriptionForPile(PileType.None);
                Check(!string.IsNullOrWhiteSpace(text)&&!text.Contains("0.99")&&!text.Contains("{legacy099"),"Description/upgrade without historical debug prefix "+name);
                _=card.HoverTips.ToArray();Check(ResourceLoader.Exists(card.PortraitPath),"Art "+name);
            }
        }
        using(var b=new RoleMechanismSmoke.Battle("ink099")){
            b.Reset();await PowerCmd.Apply<StrengthPower>(b.Context,b.Player.Creature,4,b.Player.Creature,null);
            await b.Play("BladeOfInk");var hp=b.Enemy.CurrentHp;await b.Play("StrikeSilent");
            Check(hp-b.Enemy.CurrentHp==10 && b.Player.Creature.GetPowerAmount<StrengthPower>()==6,"Ink trigger order");
            await b.Play("DefendSilent");Check(b.Player.Creature.GetPowerAmount<StrengthPower>()==6,"Skill triggered Ink");
            var ink=b.Add("BladeOfInk",PileType.Play);ink.UpgradeInternal(true);await b.Play(ink);
            hp=b.Enemy.CurrentHp;await b.Play("StrikeSilent");Check(hp-b.Enemy.CurrentHp==12 && b.Player.Creature.GetPowerAmount<StrengthPower>()==11,"Ink stacks/repeats");
            var power=b.Player.Creature.GetPower<BetterCardsSilent_099_BladeOfInkPower>()!;
            await power.AfterSideTurnEnd(b.Context,CombatSide.Player,[b.Player.Creature]);
            Check(b.Player.Creature.GetPowerAmount<StrengthPower>()==4&&!b.Player.Creature.HasPower<BetterCardsSilent_099_BladeOfInkPower>(),"Ink expiry lost permanent strength");
        }
        using(var b=new RoleMechanismSmoke.Battle("expertise099")){
            b.Reset();for(var i=0;i<10;i++)b.Add("StrikeSilent",PileType.Draw);
            b.Add("DefendSilent");b.Add("DefendSilent");await b.Play("Expertise");
            Check(b.Player.PlayerCombatState!.Hand.Cards.Count==6 && b.Player.PlayerCombatState.DrawPile.Cards.Count==6,"Expertise must draw only shortage");
            Check(!b.Player.Creature.HasPower<RetainHandPower>(),"Expertise retained new effect");
            var upgraded=b.Add("Expertise",PileType.Play);upgraded.UpgradeInternal(true);await b.Play(upgraded);Check(b.Player.PlayerCombatState.Hand.Cards.Count==7,"Expertise upgrade");
            await b.Play("Expertise");Check(b.Player.PlayerCombatState.Hand.Cards.Count==7,"Expertise overfull drew more");
            b.Reset();await PowerCmd.Apply<NoDrawPower>(b.Context,b.Player.Creature,1,b.Player.Creature,null);b.Add("StrikeSilent",PileType.Draw);await b.Play("Expertise");Check(b.Player.PlayerCombatState.Hand.Cards.Count==0,"Expertise bypassed No Draw");
            b.Reset();await b.Play("Expertise");Check(b.Player.PlayerCombatState.Hand.Cards.Count==0,"Empty draw pile");
        }
        using(var b=new RoleMechanismSmoke.Battle("memento099")){
            b.Reset();await CardCmd.Discard(b.Context,b.Add("StrikeSilent"));await CardCmd.Discard(b.Context,b.Add("DefendSilent"));
            var card=b.Add("MementoMori",PileType.Play);card.UpgradeInternal(true);
            Check(Silent099Templates.Discards(card)==2,"Memento discard history");
            Check(ModularPresentation.Calculate(card,card.ActiveEffects.Single())==20,"Memento preview");
            await PowerCmd.Apply<StrengthPower>(b.Context,b.Player.Creature,3,b.Player.Creature,null);
            var hp=b.Enemy.CurrentHp;await b.Play(card);Check(hp-b.Enemy.CurrentHp==23,"Memento dynamic damage/strength");
        }
        using(var b=new RoleMechanismSmoke.Battle("follow099")){
            b.Reset();await b.Play(Follow(b));Check(b.Enemy.GetPowerAmount<WeakPower>()==0,"Follow triggered without previous card");
            await b.Play("DefendSilent");var card=Follow(b);card.UpgradeInternal(true);var hp=b.Enemy.CurrentHp;await b.Play(card);
            Check(hp-b.Enemy.CurrentHp==8 && b.Enemy.GetPowerAmount<WeakPower>()==2,"Follow skill condition/upgrade");
            await b.Play(Follow(b));Check(b.Enemy.GetPowerAmount<WeakPower>()==2,"Follow attack condition");
            CombatManager.Instance.History.Clear();await b.Play(Follow(b));Check(b.Enemy.GetPowerAmount<WeakPower>()==2,"Follow stale history");
        }
        using(var b=new RoleMechanismSmoke.Battle("outbreak099")){
            b.Reset();await b.Play("Outbreak");var hp=b.Enemy.CurrentHp;
            for(var i=0;i<2;i++)await PowerCmd.Apply<PoisonPower>(b.Context,b.Enemy,8,b.Player.Creature,null);
            Check(b.Enemy.CurrentHp==hp,"Outbreak counted layers");
            await PowerCmd.Apply<PoisonPower>(b.Context,b.Enemy,1,b.Enemy,null);Check(b.Enemy.CurrentHp==hp,"Outbreak counted another applier");
            await PowerCmd.Apply<PoisonPower>(b.Context,b.Enemy,-1,b.Player.Creature,null);Check(b.Enemy.CurrentHp==hp,"Outbreak counted decrement");
            var power=b.Player.Creature.GetPower<BetterCardsSilent_099_OutbreakPower>()!;
            _=power.HoverTips.ToArray();Check(ResourceLoader.Exists(power.PackedIconPath),"Outbreak status art");
            await power.AfterSideTurnEnd(b.Context,CombatSide.Player,[b.Player.Creature]);
            await PowerCmd.Apply<PoisonPower>(b.Context,b.Enemy,1,b.Player.Creature,null);Check(hp-b.Enemy.CurrentHp==11 && power.DisplayAmount==3,"Outbreak cross-turn threshold");
            var card=b.Add("Outbreak",PileType.Play);card.UpgradeInternal(true);await b.Play(card);hp=b.Enemy.CurrentHp;
            for(var i=0;i<3;i++)await PowerCmd.Apply<PoisonPower>(b.Context,b.Enemy,1,b.Player.Creature,null);
            Check(hp-b.Enemy.CurrentHp==26,"Outbreak stacked damage");
        }
        using(var b=new RoleMechanismSmoke.Battle("plans099")){
            b.Reset();var first=b.Add("StrikeSilent");var second=b.Add("DefendSilent");var card=b.Add("WellLaidPlans",PileType.Play);card.UpgradeInternal(true);await b.Play(card);
            var power=b.Player.Creature.GetPower<BetterCardsSilent_099_WellLaidPlansPower>()!;
            _=power.HoverTips.ToArray();Check(ResourceLoader.Exists(power.PackedIconPath),"Plans status art");
            b.Select(0);await power.BeforeFlush(b.Context,b.Player);
            Check(first.ShouldRetainThisTurn&&!second.ShouldRetainThisTurn,"Plans must select up to N, not whole hand");
            Check(power.ShouldFlush(b.Player),"Plans disabled discard entirely");
            b.Select();await power.BeforeFlush(b.Context,b.Player);Check(!second.ShouldRetainThisTurn,"Plans cannot choose zero");
            first.EndOfTurnCleanup();Check(!first.ShouldRetainThisTurn,"Plans granted permanent Retain");
            b.Select(0,1);await power.BeforeFlush(b.Context,b.Player);Check(first.ShouldRetainThisTurn&&second.ShouldRetainThisTurn,"Plans upgrade cannot retain two");
        }
        // Move the actions away from their native hosts and verify duplicate parameters stay separate.
        var draft=ModularRuntime.Draft;var source=draft.Cards.Single(c=>c.Replaces=="CARD.MEMENTO_MORI").Effects.Single();
        var index=draft.Cards.FindIndex(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");
        draft.Cards[index]=draft.Cards[index] with{Effects=[source with{InstanceId="one"},source with{InstanceId="two",Numbers=new(){["amount"]=new(3),["perCard"]=new(2)}}]};
        var moved=ModularRuntime.CreateProfile("0.99 module move check",draft);ModularRuntime.SelectProfile(moved);
        using(var b=new RoleMechanismSmoke.Battle("moved099")){
            b.Reset();await CardCmd.Discard(b.Context,b.Add("DefendSilent"));var hp=b.Enemy.CurrentHp;await b.Play("StrikeIronclad");Check(hp-b.Enemy.CurrentHp==17,"Moved/duplicate modules share parameters");
        }
        ModularRuntime.SelectProfile(profile.Id);ModularRuntime.DeleteProfile(moved);
        var host=new Control();parent.AddChild(host);ModularEditorOverlay.Open(host);
        await parent.ToSignal(parent.GetTree(),SceneTree.SignalName.ProcessFrame);
        Check(host.GetNodeOrNull<Control>("BetterCardsModuleEditor")!=null,"Editor failed");
        Check(new[]{"BladeOfInk","Expertise","MementoMori","Outbreak","WellLaidPlans","FollowThrough"}.All(name=>FoolPrototypeCatalog.Modules.Registry.All.Any(s=>s.Id=="Legacy099."+name)),"Missing action menu modules");
        host.QueueFree();ModularRuntime.SelectProfile(selected);ModularRuntime.DeleteProfile(profile.Id);
        GD.Print($"PASS: {checks} real Godot checks for Silent 0.99 modules, import, descriptions, native command effects and moved modules.");
    }
}

