using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Monsters.Mocks;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;
static class RoleMechanismSmoke
{
    internal sealed class Battle:IDisposable
    {
        internal readonly Player Player;
        internal readonly CombatState State;
        internal readonly Creature Enemy;
        internal readonly ThrowingPlayerChoiceContext Context=new();
        private readonly MegaCrit.Sts2.Core.TestSupport.TestCardSelector _selector=new();
        private readonly IDisposable _selection;
        internal Battle(string seed,string role="Necrobinder",GameMode mode=GameMode.Standard)
        {
            ((MegaCrit.Sts2.Core.Saves.Managers.PrefsSaveManager)AccessTools.Field(typeof(MegaCrit.Sts2.Core.Saves.SaveManager),"_prefsSaveManager").GetValue(MegaCrit.Sts2.Core.Saves.SaveManager.Instance)!).Prefs=new MegaCrit.Sts2.Core.Saves.PrefsSave();
            MegaCrit.Sts2.Core.Context.LocalContext.NetId=1;ModularRuntime.Start(seed);
            var character=typeof(CardModel).Assembly.GetType("MegaCrit.Sts2.Core.Models.Characters."+role)!;
            Player=Player.CreateForNewRun(ModelDb.GetById<CharacterModel>(ModelDb.GetId(character)),UnlockState.none,1);
            var run=RunState.CreateForTest([Player],seed:seed,gameMode:mode);RunManager.Instance.SetUpTest(run,new NetSingleplayerGameService());
            State=new CombatState(runState:run);State.AddPlayer(Player);
            Enemy=State.CreateCreature(ModelDb.Monster<MockAttackMonster>().ToMutable(),CombatSide.Enemy,null);State.AddCreature(Enemy);
            Enemy.SetMaxHpInternal(10000);Enemy.SetCurrentHpInternal(10000);Player.Creature.SetMaxHpInternal(10000);Player.Creature.SetCurrentHpInternal(10000);
            CombatManager.Instance.SetUpCombat(State);var turn=AccessTools.Field(typeof(CombatManager),"_turnState").GetValue(CombatManager.Instance)!;AccessTools.Property(turn.GetType(),"IsInProgress").SetValue(turn,true);
            _selection=MegaCrit.Sts2.Core.CardSelection.CardSelectorStack.SetTestSelector(_selector);
        }
        internal void Reset()
        {
            foreach(var creature in State.Creatures.ToArray()){foreach(var power in creature.Powers.ToArray())creature.RemovePowerInternal(power);creature.LoseBlockInternal(creature.Block);}
            Enemy.SetCurrentHpInternal(Enemy.MaxHp);Player.Creature.SetCurrentHpInternal(Player.Creature.MaxHp);
            foreach(var pile in new[]{PileType.Hand,PileType.Draw,PileType.Discard,PileType.Exhaust,PileType.Play})pile.GetPile(Player).Clear(true);
            _selector.Cleanup();for(var i=0;i<16;i++)_selector.PrepareToSelect([0]);
        }
        internal void Select(params int[] indices){_selector.Cleanup();_selector.PrepareToSelect(indices);}
        internal FoolPrototypeCard Add(string name,PileType pile=PileType.Hand)
        {var card=(FoolPrototypeCard)State.CreateCard(ModularRuntime.Replace(RoleCatalog.Native(name)),Player);pile.GetPile(Player).AddInternal(card,silent:true);return card;}
        internal async Task<FoolPrototypeCard> Play(string name)=>await Play(Add(name,PileType.Play));
        internal async Task<FoolPrototypeCard> Play(FoolPrototypeCard card)
        {await card.OnPlayWrapper(Context,card.TargetType==TargetType.AnyEnemy?Enemy:card.TargetType==TargetType.AnyAlly?Player.Creature:null,false,new ResourceInfo{EnergySpent=3,EnergyValue=3,StarsSpent=3,StarValue=3},true);return card;}
        public void Dispose(){_selection.Dispose();CombatManager.Instance.Reset(false);RunManager.Instance.CleanUp();ModularRuntime.End();}
    }
    internal static async Task Run()
    {
        var checks=0;void Check(bool value,string reason){if(!value)throw new Exception("Role mechanism: "+reason);checks++;}
        decimal Number(FoolPrototypeCard card,string key)=>card.DynamicVars.First(p=>p.Key.EndsWith("_"+key,StringComparison.Ordinal)).Value.BaseValue;
        ModularRuntime.SelectProfile("builtin-all-0114");
        using(var b=new Battle("role-mechanisms")){
            b.Reset();var anger=await b.Play("Anger");Check(b.Player.PlayerCombatState!.DiscardPile.Cards.Count(c=>c is BetterCardsRole_114_Anger && !ReferenceEquals(c,anger))==1,"Anger generated original identity");
            b.Reset();await CreatureCmd.GainBlock(b.Player.Creature,12,MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered,null);var hp=b.Enemy.CurrentHp;await b.Play("BodySlam");Check(hp-b.Enemy.CurrentHp==12,"Body Slam calculated block");
            b.Reset();var first=b.Add("Claw");var second=b.Add("Claw");await b.Play(first);Check(Number(first,"Damage")==5&&Number(second,"Damage")==5,"Claw did not grow modular peers");
            var loaded=(FoolPrototypeCard)CardModel.FromSerializable(first.ToSerializable());Check(Number(loaded,"Damage")==5,"Claw growth lost on save");
            b.Reset();var strike=b.Add("StrikeIronclad");var thrash=await b.Play("Thrash");Check(Number(thrash,"Damage")==10 && strike.Pile?.Type==PileType.Exhaust,"Thrash did not absorb modular damage");
            b.Reset();var deck=b.Add("GeneticAlgorithm",PileType.Deck);var gene=b.Add("GeneticAlgorithm",PileType.Play);gene.DeckVersion=deck;await b.Play(gene);
            Check(b.Player.Creature.Block==1&&Number(gene,"Block")==4&&Number(deck,"Block")==4,"Genetic growth did not reach deck");
            loaded=(FoolPrototypeCard)CardModel.FromSerializable(deck.ToSerializable());Check(Number(loaded,"Block")==4,"Permanent block growth lost on save");
            b.Reset();await OstyCmd.Summon(b.Context,b.Player,20,null);hp=b.Enemy.CurrentHp;await b.Play("Poke");Check(hp>b.Enemy.CurrentHp,"Osty attack did not resolve");
            b.Reset();await PowerCmd.Apply<HauntPower>(b.Context,b.Player.Creature,6,b.Player.Creature,null);await PowerCmd.Apply<DevourLifePower>(b.Context,b.Player.Creature,3,b.Player.Creature,null);var ostyBefore=b.Player.Osty?.CurrentHp??0;
            hp=b.Enemy.CurrentHp;await b.Play("Soul");Check(hp-b.Enemy.CurrentHp==6,"Haunt ignored modular Soul");Check(b.Player.Osty!.CurrentHp==ostyBefore+3,"Devour Life ignored modular Soul");
            b.Reset();await PowerCmd.Apply<SoulboundPower>(b.Context,b.Player.Creature,1,b.Player.Creature,null);await RoleTokens.SoulsInHand(b.Player,1,b.State);
            Check(b.Player.PlayerCombatState.Hand.Cards.Count(c=>c is BetterCardsRole_114_Soul)==1&&b.Player.PlayerCombatState.DrawPile.Cards.Count(c=>c is BetterCardsRole_114_Soul)==1,"Soulbound generation/recursion guard");
            b.Reset();await b.Play("LeadingStrike");Check(b.Player.PlayerCombatState.Hand.Cards.Count(c=>c is BetterCardsRole_114_Shiv)==2,"Shiv factory bridge");
            await PowerCmd.Apply<FanOfKnivesPower>(b.Context,b.Player.Creature,1,b.Player.Creature,null);var shiv=(FoolPrototypeCard)b.Player.PlayerCombatState.Hand.Cards.First(c=>c is BetterCardsRole_114_Shiv);hp=b.Enemy.CurrentHp;await b.Play(shiv);Check(hp-b.Enemy.CurrentHp==4,"Shiv AOE lost target");
            b.Reset();await RoleForge.Forge(5,b.Player,null);var blade=(FoolPrototypeCard)b.Player.PlayerCombatState.Hand.Cards.Single(c=>c is BetterCardsRole_114_SovereignBlade);Check(Number(blade,"Damage")==15,"Forge generated wrong identity/damage");
            await PowerCmd.Apply<SeekingEdgePower>(b.Context,b.Player.Creature,1,b.Player.Creature,null);await PowerCmd.Apply<ParryPower>(b.Context,b.Player.Creature,7,b.Player.Creature,null);await PowerCmd.Apply<ConquerorPower>(b.Context,b.Enemy,1,b.Player.Creature,null);
            hp=b.Enemy.CurrentHp;await b.Play(blade);Check(hp-b.Enemy.CurrentHp==30&&b.Player.Creature.Block==7,"Blade AOE, Conqueror or Parry");
            loaded=(FoolPrototypeCard)CardModel.FromSerializable(blade.ToSerializable());Check(Number(loaded,"Damage")==15,"Forge damage lost on save");
            await PowerCmd.Apply<SwordSagePower>(b.Context,b.Player.Creature,2,b.Player.Creature,null);Check(blade.BaseReplayCount==2,"Sword Sage ignored modular blade");
            b.Reset();await OrbCmd.AddSlots(b.Player,3);await b.Play("Zap");Check(b.Player.PlayerCombatState.OrbQueue.Orbs.First() is LightningOrb,"Channel did not generate lightning");
            hp=b.Enemy.CurrentHp;await b.Play("Dualcast");Check(hp-b.Enemy.CurrentHp==16&&b.Player.PlayerCombatState.OrbQueue.Orbs.Count==0,"Dualcast did not evoke twice/dequeue");
            b.Reset();var v=b.State.CreateCreature(ModelDb.Monster<MockAttackMonster>().ToMutable(),CombatSide.Enemy,null);b.State.AddCreature(v);v.SetMaxHpInternal(1);v.SetCurrentHpInternal(1);
            var feed=b.Add("Feed",PileType.Play);var max=b.Player.Creature.MaxHp;await feed.OnPlayWrapper(b.Context,v,false,new ResourceInfo{EnergySpent=1,EnergyValue=1,StarsSpent=0,StarValue=0},true);Check(v.IsDead&&b.Player.Creature.MaxHp==max+3,"Feed fatal reward");
        }
        var draft=ModularRuntime.Draft;var index=draft.Cards.FindIndex(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");var template=draft.Cards.Single(c=>c.Replaces=="CARD.GENETIC_ALGORITHM").Effects.Single();
        var a=template with{InstanceId="growthA",Numbers=new(template.Numbers){["Block"]=new(20),["Increase"]=new(3)}};
        var z=template with{InstanceId="growthB",Numbers=new(template.Numbers){["Block"]=new(40),["Increase"]=new(5)}};
        draft.Cards[index]=draft.Cards[index] with{Effects=[a,z]};
        var clawIndex=draft.Cards.FindIndex(c=>c.Replaces=="CARD.CLAW");var claw=draft.Cards[clawIndex].Effects.Single();
        draft.Cards[clawIndex]=draft.Cards[clawIndex] with{Effects=[claw with{InstanceId="clawA"},claw with{InstanceId="clawB"}]};
        var copyIndex=draft.Cards.FindIndex(c=>c.Replaces=="CARD.DEFEND_IRONCLAD");var copy=draft.Cards.Single(c=>c.Replaces=="CARD.ANGER").Effects.Single(e=>e.Template.StartsWith("Role.Anger."));
        draft.Cards[copyIndex]=draft.Cards[copyIndex] with{Effects=[copy]};
        var profile=ModularRuntime.CreateProfile("模块隔离测试",draft);ModularRuntime.SelectProfile(profile);
        using(var b=new Battle("moved-modules")){
            b.Reset();var deck=b.Add("StrikeIronclad",PileType.Deck);var card=b.Add("StrikeIronclad",PileType.Play);card.DeckVersion=deck;await b.Play(card);Check(b.Player.Creature.Block==60,"Moved modules did not use edited values");
            Check(card.DynamicVars["growthA_Block"].BaseValue==23&&card.DynamicVars["growthB_Block"].BaseValue==45,"Duplicate modules share growth state");
            Check(deck.DynamicVars["growthA_Block"].BaseValue==23&&deck.DynamicVars["growthB_Block"].BaseValue==45,"Duplicate deck growth used another instance");
            var loaded=(FoolPrototypeCard)CardModel.FromSerializable(card.ToSerializable());Check(loaded.DynamicVars["growthA_Block"].BaseValue==23&&loaded.DynamicVars["growthB_Block"].BaseValue==45,"Duplicate module growth restore");
            b.Reset();card=await b.Play("Claw");Check(card.DynamicVars["clawA_Damage"].BaseValue==7&&card.DynamicVars["clawB_Damage"].BaseValue==7,"Claw did not grow each independent peer module");
            b.Reset();card=b.Add("DefendIronclad",PileType.Play);Check(card.TargetType==TargetType.Self,"Copy-self module still requires an enemy target");await b.Play(card);
            Check(b.Player.PlayerCombatState!.DiscardPile.Cards.Count(c=>c is BetterCardsRole_114_DefendIronclad&&!ReferenceEquals(c,card))==1,"Moved copy-self module did not copy its new host");
        }
        ModularRuntime.SelectProfile("builtin-all-0114");ModularRuntime.DeleteProfile(profile);
        GD.Print($"PASS: {checks} targeted role mechanics, token bridges, persistent growth and moved/duplicated module assertions.");
    }
}
