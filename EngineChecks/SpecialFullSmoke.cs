using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.ValueProps;

static class SpecialFullSmoke
{
 const string Profile="builtin-all-complete-0099";
 internal static async Task Run(Node root)
 {
  var checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Special full: "+why);checks++;}
  ModularRuntime.SelectProfile(Profile);Check(ModularRuntime.Cards.Count==667,"Full roster");
  var ids=RoleCatalog.SpecialActions.Select(a=>a.Name).Distinct().ToArray();Check(ids.Length==64,"Special roster");
  var errors=new List<string>();var plays=0;
  using(var b=new RoleMechanismSmoke.Battle("special-full")){
   await CheckInfectionPreview(root,b,Check);
   foreach(var name in ids)foreach(var level in new[]{0,1}){
    try{
     b.Reset();for(int i=0;i<5;i++)b.Add("StrikeIronclad",PileType.Draw);b.Add("StrikeIronclad");b.Add("DefendIronclad");b.Add("Shiv",PileType.Discard);
     await OstyCmd.Summon(b.Context,b.Player,20,null);
     var card=b.Add(name);if(level>0){if(!card.IsUpgradable)continue;card.UpgradeInternal(true);}
     var description=card.GetDescriptionForPile(PileType.Hand);Check(!description.Contains('{')&&!description.Contains("900000"),name+" description: "+description);_=card.HoverTips.ToArray();Check(ResourceLoader.Exists(card.PortraitPath),name+" portrait");
     Check(SpecialBridge.Convert(RoleCatalog.Native(name)).Id==card.Id,name+" canonical mapping");
     var restored=CardModel.FromSerializable(card.ToSerializable());Check(restored.Id==card.Id&&restored.CurrentUpgradeLevel==card.CurrentUpgradeLevel,name+" serialized identity/upgrade");
     if(card.HasTurnEndInHandEffect){await card.BeforeSideTurnEnd(b.Context,CombatSide.Player,[b.Player.Creature]);await card.OnTurnEndInHandWrapper(b.Context);}
     else if(name is "Disintegration" or "MindRot" or "Sloth" or "WasteAway")await card.OnChosen();
     else if(!card.Keywords.Contains(CardKeyword.Unplayable))await b.Play(card);
     plays++;
    }catch(Exception ex){errors.Add(name+" +"+level+": "+ex);GD.Print("ROLE FAILURE: "+errors.Last());}
   }
   b.Reset();var flame=b.Add("BrightestFlame");await PowerCmd.Apply<BufferPower>(b.Context,b.Player.Creature,1,b.Player.Creature,null);var max=b.Player.Creature.MaxHp;await b.Play(flame);Check(b.Player.Creature.MaxHp==max-1,"0.99 flame max HP");
   b.Reset();var fuel=b.Add("Fuel");fuel.UpgradeInternal(true);for(int i=0;i<4;i++)b.Add("DefendIronclad",PileType.Draw);var energy=b.Player.PlayerCombatState!.Energy;await b.Play(fuel);Check(b.Player.PlayerCombatState.Energy==energy+1&&b.Player.PlayerCombatState.Hand.Cards.Count==2,"0.99 Fuel upgrade");
   b.Reset();var maul=b.Add("Maul");var peer=b.Add("Maul");var hp=b.Enemy.CurrentHp;await b.Play(maul);Check(hp-b.Enemy.CurrentHp==10&&peer.DynamicVars["effect1_Damage"].BaseValue==6,"0.99 Maul growth");var loaded=(FoolPrototypeCard)CardModel.FromSerializable(peer.ToSerializable());Check(loaded.DynamicVars["effect1_Damage"].BaseValue==6,"Maul growth serialization");
   b.Reset();for(int i=0;i<3;i++)b.Add("DefendIronclad",PileType.Discard);await b.Play("NeowsFury");Check(b.Player.PlayerCombatState.Hand.Cards.Count==2,"0.99 random retrieval");
   b.Reset();var curse=b.Add("Enthralled");var strike=b.Add("StrikeIronclad");Check(!curse.ShouldPlay(strike,AutoPlayType.None)&&curse.ShouldPlay(curse,AutoPlayType.None),"Enthralled priority");
   b.Reset();var normal=b.Add("Normality");var initial=CombatManager.Instance.History.CardPlaysStarted.Count();for(int i=0;i<3;i++)await b.Play("StrikeIronclad");Check(!normal.ShouldPlay(b.Add("DefendIronclad"),AutoPlayType.None),"Normality limit");
   b.Reset();var guilty=b.Add("Guilty",PileType.Deck);await guilty.AfterCombatEnd(null!);loaded=(FoolPrototypeCard)CardModel.FromSerializable(guilty.ToSerializable());Check(loaded.DynamicVars["effect1_Combats"].BaseValue==4,"Guilty serialized countdown");
   // Native monster entry, including phase-dependent assignment before selection.
   b.Reset();var demon=ModelDb.Monster<KnowledgeDemon>().ToMutable();var creature=b.State.CreateCreature(demon,CombatSide.Enemy,null);b.State.AddCreature(creature);
   for(int phase=0;phase<3;phase++){b.Reset();AccessTools.Property(typeof(KnowledgeDemon),"CurseOfKnowledgeCounter").SetValue(demon,phase);await (Task)AccessTools.Method(typeof(KnowledgeDemon),"ChooseCurse").Invoke(demon,[b.Player.Creature])!;Check(b.Player.Creature.GetPowerAmount<DisintegrationPower>()==6+phase,"Actual monster phase "+phase);}
   // Actual event reward path, not merely constructing an equivalent test card.
   var ev=ModelDb.Event<TinkerTime>().ToMutable();await ev.BeginEvent(b.Player,null,false);AccessTools.Property(typeof(TinkerTime),"ChosenCardType").SetValue(ev,CardType.Skill);
   _=AccessTools.Method(typeof(TinkerTime),"GetCardTypeHoverTip").Invoke(ev,[CardType.Skill]);_=AccessTools.Method(typeof(TinkerTime),"GetRiderHoverTip").Invoke(ev,[TinkerTime.RiderEffect.Wisdom]);
   await (Task)AccessTools.Method(typeof(TinkerTime),"RiderChosen").Invoke(ev,[TinkerTime.RiderEffect.Wisdom])!;
   var reward=(FoolPrototypeCard)PileType.Deck.GetPile(b.Player).Cards.Single(c=>RoleResources.Is(c,"MadScience"));Check(reward.Type==CardType.Skill&&reward.SpecialScienceRiderChoice==(int)TinkerTime.RiderEffect.Wisdom,"Actual event reward");Check(reward.GetDescriptionForPile(PileType.Deck).Contains("3"),"Science chosen description");
  }
  if(errors.Count>0)throw new Exception(errors.Count+" special card failures");
  var exported=ModularRuntime.ExportProfile(Profile);var imported=ModularRuntime.ImportProfile(exported,"special-complete");Check(imported.Configuration.Cards.Count==667&&ModularRuntime.Profiles.SelectedId==Profile,"Complete profile transfer");ModularRuntime.DeleteProfile(imported.Id);
  GD.Print($"PASS: {checks} special099 full checks; {plays} base/upgraded special cards, native event and monster flows, passive hooks, save and profile transfer.");
 }
 private static async Task CheckInfectionPreview(Node root,RoleMechanismSmoke.Battle battle,Action<bool,string> check)
 {
  var parasite=ModelDb.Monster<PhrogParasite>().ToMutable();
  battle.State.AddCreature(battle.State.CreateCreature(parasite,CombatSide.Enemy,null));
  await (Task)AccessTools.Method(typeof(PhrogParasite),"InfectMove").Invoke(parasite,[new[]{battle.Player.Creature}])!;
  var added=PileType.Discard.GetPile(battle.Player).Cards.ToArray();
  check(added.Length==3 && added.All(card=>card is BetterCardsRole_114_Infection),"Parasite adds three modular Infection cards");

  // The engine test mode skips card popups. Bind the cards to the same NCard scene the popup uses.
  var view=ResourceLoader.Load<PackedScene>("res://scenes/cards/card.tscn").Instantiate<NCard>();
  root.AddChild(view);
  try{
   var native=ModelDb.Card<Infection>();
   var copy=CustomCards.ArtPreview(((FoolPrototypeCard)added[0]).Definition);
   foreach(var card in added.Append<CardModel>(copy).Append(native)){
    check(card.HasBuiltInOverlay && card.OverlayPath==native.OverlayPath && ResourceLoader.Exists(card.OverlayPath),"Infection overlay resource for "+card.Id);
    view.Model=card;
    check(view.OverlayContainer.GetChildren().Any(child=>child.SceneFilePath==native.OverlayPath),"Native infection effect attached to preview for "+card.Id);
   }
   view.Model=battle.Add("StrikeIronclad");
   check(view.OverlayContainer.GetChildCount()==0,"Reusing the preview for Strike clears the Infection effect");
  }finally{view.Free();}
 }
}
