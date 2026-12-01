using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;

static class HistoryExtraSmoke
{
 internal static async Task Run()
 {
  int n=0;void Check(bool ok,string why){if(!ok)throw new Exception("History extras: "+why);n++;}
  void CheckWitherText(FoolPrototypeCard card,int damage)
  {
   var text=WordingExport.Plain(card.GetDescriptionForPile(PileType.Hand));
   Check(text.Contains($"在你的回合结束时，如果这张牌在你的手牌中，你受到{damage}点伤害。") && !text.Contains("沙漏怪"),"Wither description: "+text);
  }
  foreach(var version in new[]{105,109,113,114}){
   ModularRuntime.SelectProfile("builtin-history-"+version);
   using(var b=new RoleMechanismSmoke.Battle("extras"+version)){
    var monster=ModelDb.Monster<Aeonglass>().ToMutable();var creature=b.State.CreateCreature(monster,CombatSide.Enemy,null);b.State.AddCreature(creature);
    var wither=b.Add("Wither");
    CheckWitherText(wither,version==105?2:3);
    await (Task)AccessTools.Method(typeof(Aeonglass),"IncreasingIntensityMove").Invoke(monster,[new Creature[]{b.Player.Creature}])!;
    Check(wither.Value(wither.ActiveEffects.Single(),"amount")== (version==105?2:6),"Wither existing escalation "+version);
    var generated=b.Player.PlayerCombatState!.AllCards.OfType<FoolPrototypeCard>().Where(c=>c.Definition.Replaces=="CARD.WITHER").ToArray();
    Check(generated.Length>1&&generated.All(c=>c.Value(c.ActiveEffects.Single(),"amount")== (version==105?2:6)),"Wither generated escalation "+version);
    foreach(var card in generated)CheckWitherText(card,version==105?2:6);
    var loaded=(FoolPrototypeCard)CardModel.FromSerializable(wither.ToSerializable());Check(loaded.Value(loaded.ActiveEffects.Single(),"amount")==wither.Value(wither.ActiveEffects.Single(),"amount"),"Wither save growth");
    b.Reset();PileType.Hand.GetPile(b.Player).AddInternal(wither,silent:true);var hp=b.Player.Creature.CurrentHp;await wither.OnTurnEndInHandWrapper(b.Context);Check(hp-b.Player.Creature.CurrentHp==(version==105?2:6),"Wither end-turn damage");
    if(version==105)continue;
    b.Reset();var ally=Player.CreateForNewRun<Ironclad>(UnlockState.none,2);((RunState)b.Player.RunState).AddPlayerDebug(ally,-1);b.State.AddPlayer(ally);ally.ResetCombatState();ally.Creature.SetMaxHpInternal(100);ally.Creature.SetCurrentHpInternal(100);
    var ball=b.Add("TheBall");hp=b.Enemy.CurrentHp;await b.Play(ball);Check(hp-b.Enemy.CurrentHp==10,"Ball initial damage");Check(ball.Owner==ally&&ball.Pile?.Type==PileType.Draw,"Ball handoff");Check(ball.Value(ball.ActiveEffects.Single(),"amount")==20,"Ball growth");
    loaded=(FoolPrototypeCard)CardModel.FromSerializable(ball.ToSerializable());Check(loaded.Value(loaded.ActiveEffects.Single(),"amount")==20,"Ball saved growth");
    b.Reset();for(var level=0;level<2;level++){
     b.Reset();var abundance=b.Add("Abundance");if(level>0)abundance.UpgradeInternal(true);await b.Play(abundance);
     var choice=b.Player.PlayerCombatState.Hand.Cards.Single();Check(choice is FoolPrototypeCard&&choice.Type==CardType.Power,"Abundance modular selection");Check(choice.IsUpgraded==(version!=109||level>0),"Abundance version upgrade "+version);Check(choice.EnergyCost.GetWithModifiers(CostModifiers.All)==0,"Abundance free selection");
    }
    b.Reset();var quest=b.Player.RunState.CreateCard<Dowsing>(b.Player);PileType.Deck.GetPile(b.Player).AddInternal(quest,silent:true);await CardCmd.TransformTo<Abundance>(quest);
    Check(b.Player.Deck.Cards.Any(c=>c is FoolPrototypeCard f&&f.Definition.Replaces=="CARD.ABUNDANCE"),"Dowsing native transformation boundary");
    if(version<113)continue;
    foreach(var upgraded in new[]{false,true}){
     var damage=version==113?1:upgraded?3:2;
     var goldStep=version==113?(upgraded?10:20):25;
     var expectedText=version==113?$"每拥有{goldStep}金币，就命中一次，每次造成{damage}点伤害。":$"造成{damage}点伤害。每拥有25金币，就额外命中一次。";
     foreach(var gold in new[]{0,goldStep-1,goldStep,2*goldStep}){
      b.Reset();b.Player.Gold=gold;
      var coins=b.Add("MyShinies",PileType.Play);if(upgraded)coins.UpgradeInternal(true);
      var effect=coins.ActiveEffects.Single();
      Check(WordingExport.Plain(coins.GetDescriptionForPile(PileType.Hand))==expectedText,"My Shinies card text "+version);
      Check(FoolPrototypeCatalog.Modules.Registry.Get(effect.Template).Describe(effect,coins.CurrentUpgradeLevel)==expectedText,"My Shinies workshop text "+version);
      var hits=(version==113?0:1)+gold/goldStep;
      hp=b.Enemy.CurrentHp;await b.Play(coins);
      Check(hp-b.Enemy.CurrentHp==damage*hits,"My Shinies damage for "+gold+" gold in "+version);
     }
    }
    b.Reset();var mythic=(MythicFormPower)(await PowerCmd.Apply<MythicFormPower>(b.Context,b.Player.Creature,25,b.Player.Creature,null))!;await mythic.BeforeHandDraw(b.Player,b.Context,b.State);
    Check(b.Player.PlayerCombatState.AllCards.Count()>0&&b.Player.PlayerCombatState.AllCards.All(c=>c is FoolPrototypeCard),"Native tarot generator escaped profile");
    foreach(var canonical in TarotCards.All)Check(SpecialBridge.Convert(canonical) is FoolPrototypeCard,"Tarot conversion "+canonical.Id);
    b.Reset();var amnesia=b.State.CreateCard<Amnesia>(b.Player);amnesia.DynamicVars["AmnesiaPower"].BaseValue=3;var choiceCard=(FoolPrototypeCard)SpecialBridge.Convert(amnesia);await choiceCard.OnChosen();Check(b.Player.Creature.GetPowerAmount<AmnesiaPower>()==3,"Monster Amnesia assignment/choice");
    b.Reset();await b.Play("TheSun");var soot=b.Player.PlayerCombatState.AllCards.Where(c=>RoleResources.Is(c,"Soot")).ToArray();Check(soot.Length==(version==113?1:2)&&soot.All(c=>c.Pile?.Type==(version==113?PileType.Discard:PileType.Draw)),"Sun historical pile and count");
    b.Reset();var dagger=b.Add("DingyDagger");var native=RoleCatalog.Native("DingyDagger").ToMutable();
    for(int level=0;level<=6;level++){
     if(level>0){dagger.UpgradeInternal(true);native.UpgradeInternal(true);}hp=b.Enemy.CurrentHp;await b.Play(dagger);Check(hp-b.Enemy.CurrentHp==native.DynamicVars.Damage.BaseValue,"Dagger nonlinear upgrade "+level);Check(ModularPresentation.Calculate(dagger,dagger.ActiveEffects.Single())==native.DynamicVars.Damage.BaseValue,"Dagger calculated preview "+level);
    }
    loaded=(FoolPrototypeCard)CardModel.FromSerializable(dagger.ToSerializable());Check(loaded.CurrentUpgradeLevel==6,"Dagger high upgrade save");
    b.Reset();await b.Play("TheHierophant");Check(b.Player.PlayerCombatState.Hand.Cards.Count==3&&b.Player.PlayerCombatState.Hand.Cards.All(c=>c is FoolPrototypeCard),"Hierophant colorless generation");
    foreach(var created in b.Player.PlayerCombatState.Hand.Cards.Where(c=>!c.EnergyCost.CostsX))Check(created.EnergyCost.GetWithModifiers(CostModifiers.All)==Math.Max(0,created.EnergyCost.Canonical-(version==113?1:0)),"Hierophant historical discount");
   }
  }
  GD.Print($"PASS: {n} historical extra-card checks.");
 }
}
