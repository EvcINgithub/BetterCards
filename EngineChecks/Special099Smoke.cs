using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;

static class Special099Smoke
{
 internal static async Task Run()
 {
  var count=0;void Check(bool ok,string reason){if(!ok)throw new Exception("Special099: "+reason);count++;}
  var original=BuiltIn099Profiles.Read().Single(p=>p.Id=="builtin-all-colorless-0099-gameplay").Document.Configuration;
  var config=original with{Scope="AllCards",Cards=original.Cards.Concat(ModularRuntime.SpecialDefaults.Cards).ToList()};
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../reference/special-0.114-default.json"),ConfigurationJson.Write(ModularRuntime.SpecialDefaults));
  var id=ModularRuntime.CreateProfile("special-pilots",config);ModularRuntime.SelectProfile(id);
  using(var b=new RoleMechanismSmoke.Battle("special-pilots","Defect")){
   b.Reset();b.Add("Wound");await b.Play("Compact");var fuel=b.Player.PlayerCombatState!.Hand.Cards.Single(c=>RoleResources.Is(c,"Fuel"));Check(fuel is FoolPrototypeCard,"Compact generated native Fuel");
   var before=b.Player.PlayerCombatState.Energy;await b.Play((FoolPrototypeCard)fuel);Check(b.Player.PlayerCombatState.Energy==before+1,"Fuel payload");
   b.Reset();var native=b.State.CreateCard<Disintegration>(b.Player);native.DynamicVars["DisintegrationPower"].BaseValue=19;
   var selected=await CardSelectCmd.FromChooseACardScreen(b.Context,[native],b.Player);
   Check(selected is FoolPrototypeCard,"Monster choice not converted");Check(!b.State.ContainsCard(native)&&b.State.ContainsCard(selected!),"Native choice remained registered");
   await ((KnowledgeDemon.IChoosable)selected!).OnChosen();Check(b.Player.Creature.GetPowerAmount<DisintegrationPower>()==19,"Monster phase value lost");
   var saved=(FoolPrototypeCard)CardModel.FromSerializable(selected.ToSerializable());Check(saved.DynamicVars.Values.Single(v=>v.Name.EndsWith("_DisintegrationPower")).BaseValue==19,"Monster value lost on serialization");
   foreach(var type in new[]{CardType.Attack,CardType.Skill,CardType.Power}){
    var riders=type==CardType.Attack?new[]{TinkerTime.RiderEffect.Sapping,TinkerTime.RiderEffect.Violence,TinkerTime.RiderEffect.Choking}:type==CardType.Skill?new[]{TinkerTime.RiderEffect.Energized,TinkerTime.RiderEffect.Wisdom,TinkerTime.RiderEffect.Chaos}:new[]{TinkerTime.RiderEffect.Expertise,TinkerTime.RiderEffect.Curious,TinkerTime.RiderEffect.Improvement};
    foreach(var rider in riders){
     b.Reset();for(var i=0;i<5;i++)b.Add("DefendIronclad",PileType.Draw);
     var science=b.State.CreateCard<MadScience>(b.Player);science.TinkerTimeType=type;science.TinkerTimeRider=rider;
     var added=await CardPileCmd.AddGeneratedCardToCombat(science,PileType.Hand,b.Player);
     var card=(FoolPrototypeCard)b.Player.PlayerCombatState.Hand.Cards.Single(c=>RoleResources.Is(c,"MadScience"));
     Check(card.Type==type&&card.SpecialScienceRiderChoice==(int)rider,"Science event choice lost");
     var restored=(FoolPrototypeCard)CardModel.FromSerializable(card.ToSerializable());Check(restored.Type==type&&restored.SpecialScienceRiderChoice==(int)rider,"Science save choice lost");
     var clone=(FoolPrototypeCard)b.State.CloneCard(card);Check(clone.Type==type&&clone.SpecialScienceRiderChoice==(int)rider,"Science clone choice lost");b.State.RemoveCard(clone);
     var hp=b.Enemy.CurrentHp;var block=b.Player.Creature.Block;var energy=b.Player.PlayerCombatState.Energy;
     await b.Play(card);
     if(type==CardType.Attack)Check(hp-b.Enemy.CurrentHp==12*(rider==TinkerTime.RiderEffect.Violence?3:1),"Science attack damage");
     if(type==CardType.Skill)Check(b.Player.Creature.Block-block==8,"Science block");
     if(rider==TinkerTime.RiderEffect.Energized)Check(b.Player.PlayerCombatState.Energy==energy+2,"Science energy rider");
     if(rider==TinkerTime.RiderEffect.Expertise)Check(b.Player.Creature.GetPowerAmount<StrengthPower>()==2&&b.Player.Creature.GetPowerAmount<DexterityPower>()==2,"Science power rider");
    }
   }
  }
  ModularRuntime.SelectProfile("builtin-all-colorless-0099-gameplay");ModularRuntime.DeleteProfile(id);
  GD.Print($"PASS: {count} special099 pilot checks: generation, monster assigned values, science choices and serialization.");
 }
}
