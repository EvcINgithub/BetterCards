using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;
using MegaCrit.Sts2.Core.ValueProps;

static class Gameplay099Smoke
{
    const string Profile="builtin-all-colorless-0099-gameplay";
    internal static async Task Run()
    {
        var count=0;void Check(bool ok,string reason){if(!ok)throw new Exception("Gameplay099: "+reason);count++;}
        ModularRuntime.SelectProfile(Profile);Check(ModularRuntime.Cards.Count==603,"Roster changed");
        var preserved=ModularRuntime.Draft;
        foreach(var key in new[]{"PALE_BLUE_DOT","ETERNAL_ARMOR","STAMPEDE"}){
            var before=BuiltIn099Profiles.Read().Single(x=>x.Id=="builtin-all-colorless-0099").Document.Configuration.Cards.Single(c=>c.Replaces=="CARD."+key);
            Check(ConfigurationJson.Write(before)==ConfigurationJson.Write(preserved.Cards.Single(c=>c.Replaces=="CARD."+key)),key+" changed despite reuse policy");
        }
        foreach(var card in ModularRuntime.Cards){foreach(var level in new[]{0,1}){var mutable=(FoolPrototypeCard)card.ToMutable();if(level>0&&mutable.IsUpgradable)mutable.UpgradeInternal(true);var text=mutable.GetDescriptionForPile(PileType.None);Check(!string.IsNullOrWhiteSpace(text)&&!text.Contains('{')&&!text.Contains("900000"),"Unformatted text: "+card.Id);_=mutable.HoverTips.ToArray();}}
        using(var b=new RoleMechanismSmoke.Battle("gameplay099","Defect")){
            var ally=Player.CreateForNewRun<Necrobinder>(UnlockState.none,2);((RunState)b.Player.RunState).AddPlayerDebug(ally,-1);b.State.AddPlayer(ally);ally.ResetCombatState();ally.Creature.SetMaxHpInternal(100);ally.Creature.SetCurrentHpInternal(100);
            CardModel AddAlly(string name,PileType pile=PileType.Hand){var card=b.State.CreateCard(ModularRuntime.Replace(RoleCatalog.Native(name)),ally);pile.GetPile(ally).AddInternal(card,silent:true);return card;}
            async Task PlayAlly(CardModel card){await card.OnPlayWrapper(b.Context,card.TargetType==TargetType.AnyEnemy?b.Enemy:null,false,new ResourceInfo{EnergySpent=0,EnergyValue=0,StarsSpent=0,StarValue=0},true);}
            b.Reset();await b.Play("Haunt");var hp=b.Enemy.CurrentHp;await PlayAlly(AddAlly("Soul"));Check(hp-b.Enemy.CurrentHp==6,"Teammate Soul did not trigger Haunt");
            b.Reset();await b.Play("Smokestack");await b.Play("TrashToTreasure");await OrbCmd.AddSlots(b.Player,3);hp=b.Enemy.CurrentHp;var orbs=b.Player.PlayerCombatState!.OrbQueue.Orbs.Count;
            await CardPileCmd.AddGeneratedCardToCombat(b.State.CreateCard(ModelDb.Card<Wound>(),ally),PileType.Hand,ally);
            Check(hp-b.Enemy.CurrentHp==5,"Teammate status did not trigger Smokestack");Check(b.Player.PlayerCombatState.OrbQueue.Orbs.Count==orbs+1,"Teammate status did not channel orb for owner");
            hp=b.Enemy.CurrentHp;orbs=b.Player.PlayerCombatState.OrbQueue.Orbs.Count;await CardPileCmd.AddGeneratedCardToCombat(b.State.CreateCard(ModelDb.Card<Wound>(),ally),PileType.Hand,null);
            Check(hp==b.Enemy.CurrentHp&&orbs==b.Player.PlayerCombatState.OrbQueue.Orbs.Count,"Enemy-generated status incorrectly triggered team powers");
            b.Reset();await b.Play("Tracking");await PowerCmd.Apply<WeakPower>(b.Context,b.Enemy,1,b.Player.Creature,null);hp=b.Enemy.CurrentHp;await PlayAlly(AddAlly("StrikeIronclad"));Check(hp-b.Enemy.CurrentHp==12,"Tracking did not boost ally attack");
            b.Reset();await b.Play("Flanking");hp=b.Enemy.CurrentHp;await CreatureCmd.Damage(b.Context,b.Enemy,5,ValueProp.Unpowered,ally.Creature);Check(hp-b.Enemy.CurrentHp==10,"Flanking did not boost ally non-attack");
            hp=b.Enemy.CurrentHp;await CreatureCmd.Damage(b.Context,b.Enemy,5,ValueProp.Unpowered,b.Player.Creature);Check(hp-b.Enemy.CurrentHp==5,"Flanking boosted applier");
            await b.Enemy.GetPower<BetterCardsRoles_099_TeamFlankingPower>()!.AfterSideTurnEnd(b.Context,MegaCrit.Sts2.Core.Combat.CombatSide.Player,[b.Player.Creature,ally.Creature]);Check(!b.Enemy.HasPower<BetterCardsRoles_099_TeamFlankingPower>(),"Flanking expiry");
            b.Reset();await b.Play("Strangle");hp=b.Enemy.CurrentHp;await PlayAlly(AddAlly("DefendIronclad"));Check(hp-b.Enemy.CurrentHp==2,"Ally play did not trigger Strangle");
            var allyStrangle=AddAlly("Strangle");await PlayAlly(allyStrangle);Check(b.Enemy.GetPowerInstances<BetterCardsRoles_099_TeamStranglePower>().Count()==1&&b.Enemy.GetPowerAmount<BetterCardsRoles_099_TeamStranglePower>()==4,"Strangle did not share stacks");
            hp=b.Enemy.CurrentHp;await b.Play("DefendIronclad");Check(hp-b.Enemy.CurrentHp==4,"Shared Strangle amount");
            b.Reset();await b.Play("PillarOfCreation");await CardPileCmd.AddGeneratedCardToCombat(b.State.CreateCard(ModelDb.Card<Wound>(),b.Player),PileType.Hand,ally);Check(b.Player.Creature.Block==3,"Ally-generated card for owner did not trigger Pillar");
            await CardPileCmd.AddGeneratedCardToCombat(b.State.CreateCard(ModelDb.Card<Wound>(),ally),PileType.Hand,b.Player);Check(b.Player.Creature.Block==3,"Pillar followed creator instead of recipient");
            b.Reset();await b.Play("Mayhem");var top=b.Add("StrikeIronclad",PileType.Draw);var next=b.Add("DefendIronclad",PileType.Draw);hp=b.Enemy.CurrentHp;
            await MegaCrit.Sts2.Core.Hooks.Hook.BeforeHandDraw(b.State,b.Player,b.Context);Check(hp-b.Enemy.CurrentHp==6&&top.Pile?.Type==PileType.Discard,"Mayhem failed before draw");await CardPileCmd.Draw(b.Context,1,b.Player);Check(next.Pile?.Type==PileType.Hand,"Mayhem changed wrong top card");
            b.Reset();await b.Play("TagTeam");var tag=b.Enemy.GetPower<BetterCardsRoles_099_SingleTargetTagTeamPower>()!;var aoe=AddAlly("Whirlwind");Check(tag.ModifyCardPlayCount(aoe,null,1)==1,"TagTeam amplified AOE");
            hp=b.Enemy.CurrentHp;await PlayAlly(AddAlly("StrikeIronclad"));Check(hp-b.Enemy.CurrentHp==12&&!b.Enemy.HasPower<BetterCardsRoles_099_SingleTargetTagTeamPower>(),"TagTeam did not replay/consume single-target attack");
            foreach(var type in new[]{typeof(BetterCardsRoles_099_TeamHauntPower),typeof(BetterCardsRoles_099_TeamSmokestackPower),typeof(BetterCardsRoles_099_EarlyMayhemPower)}){var power=(PowerModel)ModelDb.GetById<PowerModel>(ModelDb.GetId(type)).ToMutable();Check(Roles099Gameplay.TryText(power.Id.Entry+".title",out var title)&&title.Contains("0.99"),"Power title missing");Check(ResourceLoader.Exists("res://images/atlases/power_atlas.sprites/"+Roles099Gameplay.Icon(power)+".tres"),"Power icon missing");}
        }
        using(var b=new RoleMechanismSmoke.Battle("lethality099")){b.Reset();await b.Play("Lethality");var hp=b.Enemy.CurrentHp;await b.Play("StrikeIronclad");Check(hp-b.Enemy.CurrentHp==9,"Lethality first attack");hp=b.Enemy.CurrentHp;await b.Play("StrikeIronclad");Check(hp-b.Enemy.CurrentHp==6,"Lethality applied to later attack");}
        // Guarantee a nonzero energy/star-cost generated card to exercise cost expiration after a real play.
        var isolated=ModularRuntime.Draft;
        for(var i=0;i<isolated.Cards.Count;i++)if(isolated.Cards[i].RewardPool=="Defect")isolated.Cards[i]=isolated.Cards[i] with {Cost=new LevelNumber(3),StarCost=new LevelNumber(2),XCost=false,StarXCost=false,Effects=[new(){InstanceId="test",Template="GainEnergy",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(0)}}]};
        var id=ModularRuntime.CreateProfile("Discovery expiry "+Guid.NewGuid().ToString("N")[..8],isolated);ModularRuntime.SelectProfile(id);
        using(var b=new RoleMechanismSmoke.Battle("discovery-once099","Defect")){b.Reset();await b.Play("Discovery");var chosen=(FoolPrototypeCard)b.Player.PlayerCombatState!.Hand.Cards.Single();Check(chosen.EnergyCost.GetWithModifiers(CostModifiers.All)==0&&chosen.CurrentStarCost==2,"Discovery initial energy/star costs");await b.Play(chosen);await CardPileCmd.Add(chosen,PileType.Hand);Check(chosen.EnergyCost.GetWithModifiers(CostModifiers.All)==3,"Discovery remained free after play/return");}
        ModularRuntime.SelectProfile(Profile);ModularRuntime.DeleteProfile(id);Check(ConfigurationJson.Write(preserved)==ConfigurationJson.Write(ModularRuntime.Draft),"Test changed bundled profile");
        var exported=ModularRuntime.ExportProfile(Profile);var imported=ModularRuntime.ImportProfile(exported,"gameplay099");Check(ModularRuntime.Profiles.SelectedId==Profile&&ConfigurationJson.Write(imported.Configuration)==ConfigurationJson.Write(preserved),"Revised profile transfer");ModularRuntime.DeleteProfile(imported.Id);
        GD.Print($"PASS: {count} gameplay 0.99 revision checks including ally triggers, costs, pre-draw autoplay and preserved modern rules.");
    }
}
