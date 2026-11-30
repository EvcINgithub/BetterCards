using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Unlocks;

static class SpecialEditingSmoke
{
 internal static async Task Run()
 {
  var n=0;void Check(bool ok,string why){if(!ok)throw new Exception("Special editing: "+why);n++;}
  ModularRuntime.SelectProfile("builtin-all-complete-0099");var baseline=ModularRuntime.Draft;var config=ModularRuntime.Draft;
  var flame=config.Cards.Single(c=>c.Replaces=="CARD.BRIGHTEST_FLAME");var burn=config.Cards.Single(c=>c.Replaces=="CARD.BURN").Effects.Single();
  var index=config.Cards.FindIndex(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");config.Cards[index]=config.Cards[index] with{Effects=[burn with{InstanceId="burnA",Numbers=new(){["Damage"]=new(3)}},burn with{InstanceId="burnB",Numbers=new(){["Damage"]=new(5)}}]};
  var guilty=config.Cards.Single(c=>c.Replaces=="CARD.GUILTY");guilty.Effects[0].Numbers["Combats"]=new(2);
  var dis=config.Cards.Single(c=>c.Replaces=="CARD.DISINTEGRATION");dis.Effects[0].Numbers["DisintegrationPower"]=new(10);
  var science=config.Cards.Single(c=>c.Replaces=="CARD.MAD_SCIENCE");science.Effects[0].Numbers["Damage"]=new(21);science.Effects[1].Numbers["ChokingDamage"]=new(9);
  foreach(var c in config.Cards.Where(c=>c.RewardPool=="Defect").ToArray()){
   var i=config.Cards.IndexOf(c);config.Cards[i]=c with{Cost=new(3),StarCost=new(2),Effects=[new(){InstanceId="empty",Template="GainEnergy",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(0)}}]};
  }
  bool dependencyRefused=false;try{ModularRuntime.ValidateComplete(config with{Cards=config.Cards.Where(c=>c.Replaces!="CARD.MAD_SCIENCE").ToList()});}catch(Exception ex){dependencyRefused=ex.Message.Contains("事件");}Check(dependencyRefused,"Fixed event reference not validated");
  var profile=ModularRuntime.CreateProfile("special edited",config);ModularRuntime.SelectProfile(profile);
  MegaCrit.Sts2.Core.Saves.SerializableRun? save=null;
  using(var b=new RoleMechanismSmoke.Battle("special-editing","Defect")){
   b.Reset();var changed=b.Add("StrikeIronclad");var hp=b.Player.Creature.CurrentHp;Check(changed.HasTurnEndInHandEffect,"Moved passive lost hook");await changed.OnTurnEndInHandWrapper(b.Context);Check(hp-b.Player.Creature.CurrentHp==8,"Independent passive modules");
   b.Reset();var raw=b.State.CreateCard<Disintegration>(b.Player);raw.DynamicVars["DisintegrationPower"].BaseValue=8;var converted=(FoolPrototypeCard)SpecialBridge.Convert(raw);await converted.OnChosen();Check(b.Player.Creature.GetPowerAmount<DisintegrationPower>()==12,"Edited base plus monster phase adjustment");
   b.Reset();var g=b.Add("Guilty",PileType.Deck);await g.AfterCombatEnd(null!);Check(g.DynamicVars["effect1_Combats"].BaseValue==1,"Edited countdown");var restored=(FoolPrototypeCard)CardModel.FromSerializable(g.ToSerializable());Check(restored.DynamicVars["effect1_Combats"].BaseValue==1,"Edited countdown reload");await g.AfterCombatEnd(null!);Check(!b.Player.Deck.Cards.Contains(g),"Edited expiry removal");
   b.Reset();var ally=Player.CreateForNewRun<Necrobinder>(UnlockState.none,2);((RunState)b.Player.RunState).AddPlayerDebug(ally,-1);b.State.AddPlayer(ally);ally.ResetCombatState();ally.Creature.SetMaxHpInternal(100);ally.Creature.SetCurrentHpInternal(100);
   var native=b.State.CreateCard<MadScience>(b.Player);native.TinkerTimeType=CardType.Attack;native.TinkerTimeRider=TinkerTime.RiderEffect.Choking;await CardPileCmd.AddGeneratedCardToCombat(native,PileType.Hand,b.Player);
   var attack=(FoolPrototypeCard)b.Player.PlayerCombatState!.Hand.Cards.Single();hp=b.Enemy.CurrentHp;await b.Play(attack);Check(hp-b.Enemy.CurrentHp==21,"Edited science damage");Check(b.Enemy.GetPowerAmount<BetterCardsRoles_099_TeamStranglePower>()==9,"0.99 science shared strangle");
   var allyCard=(FoolPrototypeCard)b.State.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("DefendIronclad")),ally);PileType.Hand.GetPile(ally).AddInternal(allyCard);hp=b.Enemy.CurrentHp;await allyCard.OnPlayWrapper(b.Context,null,false,new(){EnergySpent=0,EnergyValue=0,StarValue=0,StarsSpent=0},true);Check(hp-b.Enemy.CurrentHp==9,"Ally triggered science strangle");
   b.Reset();native=b.State.CreateCard<MadScience>(b.Player);native.TinkerTimeType=CardType.Skill;native.TinkerTimeRider=TinkerTime.RiderEffect.Chaos;await CardPileCmd.AddGeneratedCardToCombat(native,PileType.Hand,b.Player);var chaos=(FoolPrototypeCard)b.Player.PlayerCombatState.Hand.Cards.Single();await b.Play(chaos);var generated=(FoolPrototypeCard)b.Player.PlayerCombatState.Hand.Cards.Single();Check(generated.EnergyCost.GetWithModifiers(CostModifiers.All)==0&&generated.CurrentStarCost==2,"0.99 Chaos energy/star costs");await b.Play(generated);await CardPileCmd.Add(generated,PileType.Hand);Check(generated.EnergyCost.GetWithModifiers(CostModifiers.All)==3,"Chaos discount expiry");
   // Save the actual modular event state, and a partially completed countdown.
   var deckScience=b.Player.RunState.CreateCard<MadScience>(b.Player);deckScience.TinkerTimeType=CardType.Skill;deckScience.TinkerTimeRider=TinkerTime.RiderEffect.Wisdom;await CardPileCmd.Add(deckScience,PileType.Deck);
   var deckGuilty=b.Add("Guilty",PileType.Deck);await deckGuilty.AfterCombatEnd(null!);
   foreach(var act in b.Player.RunState.Acts)act.GenerateRooms((RunState)b.Player.RunState);save=RunManager.Instance.ToSave(null);
  }
  var disk=System.Text.Json.JsonSerializer.Deserialize(JsonSerializationUtility.ToJson(save!),JsonSerializationUtility.GetTypeInfo<MegaCrit.Sts2.Core.Saves.SerializableRun>())!;
  var canonical=RunManager.CanonicalizeSave(disk,1);Check(ModularRuntime.Active==null,"Save preview leaked active run");
  var message=new ClientLoadJoinResponseMessage{serializableRun=canonical,playersAlreadyConnected=[]};var writer=new PacketWriter{WarnOnGrow=false};message.Serialize(writer);var reader=new PacketReader();reader.Reset(writer.Buffer);var received=new ClientLoadJoinResponseMessage();received.Deserialize(reader);Check(reader.BitPosition==writer.BitPosition,"Multiplayer save packet");
  var run=RunState.FromSerializable(received.serializableRun!);var deck=run.Players.First().Deck.Cards;
  Check(deck.OfType<FoolPrototypeCard>().Any(c=>RoleResources.Is(c,"MadScience")&&c.Type==CardType.Skill&&c.SpecialScienceRiderChoice==(int)TinkerTime.RiderEffect.Wisdom),"Science lost in run/packet restore");Check(deck.OfType<FoolPrototypeCard>().Any(c=>RoleResources.Is(c,"Guilty")&&c.DynamicVars["effect1_Combats"].BaseValue==1),"Countdown lost in run/packet restore");ModularRuntime.End();
  ModularRuntime.SelectProfile("builtin-all-complete-0099");bool refused=false;try{RunState.FromSerializable(received.serializableRun!);}catch(Exception ex){refused=ex.Message.Contains("配置")||ex.Message.Contains("方案");} Check(refused,"Mismatched configuration allowed loaded run");
  ModularRuntime.DeleteProfile(profile);Check(ConfigurationJson.Write(ModularRuntime.Draft)==ConfigurationJson.Write(baseline),"Built-in profile changed");
  GD.Print($"PASS: {n} special099 editing checks including moved/duplicated modules, edited dynamic values, legacy science and full run/network-packet restore.");
 }
}
