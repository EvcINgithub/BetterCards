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
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;
static class RoleCombatSmoke
{
    internal static async Task Run(string profile="builtin-all-0114",string[]? pools=null)
    {
        var errors=new List<string>();var count=0;
        var prefs=(MegaCrit.Sts2.Core.Saves.Managers.PrefsSaveManager)AccessTools.Field(typeof(MegaCrit.Sts2.Core.Saves.SaveManager),"_prefsSaveManager").GetValue(MegaCrit.Sts2.Core.Saves.SaveManager.Instance)!;
        prefs.Prefs=new MegaCrit.Sts2.Core.Saves.PrefsSave();
        ModularRuntime.SelectProfile(profile);
        foreach(var role in pools??new[]{"Ironclad","Silent","Regent","Necrobinder","Defect","Token"}){
            MegaCrit.Sts2.Core.Context.LocalContext.NetId=1;
            ModularRuntime.Start("BetterCardsRole"+role);
            var character=role is "Token" or "Colorless" or "Event" or "Status" or "Curse"?typeof(Necrobinder):typeof(CardModel).Assembly.GetType("MegaCrit.Sts2.Core.Models.Characters."+role)!;
            var player=Player.CreateForNewRun(ModelDb.GetById<CharacterModel>(ModelDb.GetId(character)),UnlockState.none,1);
            var run=RunState.CreateForTest([player],seed:"BetterCardsRole"+role);RunManager.Instance.SetUpTest(run,new NetSingleplayerGameService());
            var state=new CombatState(runState:run);state.AddPlayer(player);
            var enemy=state.CreateCreature(ModelDb.Monster<MockAttackMonster>().ToMutable(),CombatSide.Enemy,null);state.AddCreature(enemy);
            enemy.SetMaxHpInternal(1000000);enemy.SetCurrentHpInternal(1000000);player.Creature.SetMaxHpInternal(10000);player.Creature.SetCurrentHpInternal(10000);
            CombatManager.Instance.SetUpCombat(state);
            var turn=AccessTools.Field(typeof(CombatManager),"_turnState").GetValue(CombatManager.Instance)!;AccessTools.Property(turn.GetType(),"IsInProgress").SetValue(turn,true);
            var ctx=new ThrowingPlayerChoiceContext();var selector=new MegaCrit.Sts2.Core.TestSupport.TestCardSelector();
            using var selection=MegaCrit.Sts2.Core.CardSelection.CardSelectorStack.SetTestSelector(selector);
            CardModel Add(string name,PileType pile){var card=state.CreateCard(ModularRuntime.Replace(RoleCatalog.Native(name)),player);pile.GetPile(player).AddInternal(card,silent:true);return card;}
            foreach(var canonical in ModularRuntime.Cards.Where(c=>(c.GetType().Name.StartsWith("BetterCardsRole_")||c.GetType().Name.StartsWith("BetterCardsHistory_")||c is BetterCardsDynamicCard) && c.Definition.RewardPool==role))foreach(var level in new[]{0,1}){
                GD.Print("ROLE PLAY: "+canonical.Id+" +"+level);
                try{
                    foreach(var creature in state.Creatures.ToArray()){foreach(var power in creature.Powers.ToArray())creature.RemovePowerInternal(power);creature.LoseBlockInternal(creature.Block);}
                    player.Creature.SetCurrentHpInternal(player.Creature.MaxHp);enemy.SetCurrentHpInternal(enemy.MaxHp);
                    foreach(var pile in new[]{PileType.Hand,PileType.Draw,PileType.Discard,PileType.Exhaust,PileType.Play})pile.GetPile(player).Clear(true);
                    selector.Cleanup();for(var i=0;i<12;i++)selector.PrepareToSelect([0]);
                    for(var i=0;i<5;i++)Add("StrikeIronclad",PileType.Draw);
                    Add("DefendIronclad",PileType.Hand);Add("StrikeIronclad",PileType.Hand);Add("Shiv",PileType.Discard);Add("Soul",PileType.Exhaust);
                    if(role is "Necrobinder" or "Token")await OstyCmd.Summon(ctx,player,20,null);
                    var card=(FoolPrototypeCard)state.CreateCard(canonical,player);if(level>0&&card.IsUpgradable)card.UpgradeInternal(true);
                    if(card.EnergyCost.CostsX)card.EnergyCost.CapturedXValue=3;
                    card.LastStarsSpent=3;
                    PileType.Hand.GetPile(player).AddInternal(card,silent:true);
                    var text=card.GetDescriptionForPile(PileType.Hand);if(string.IsNullOrWhiteSpace(text))throw new Exception("empty description");
                    _=card.HoverTips.ToArray();if(!ResourceLoader.Exists(card.PortraitPath))throw new Exception("missing portrait");
                    var target=card.TargetType==TargetType.AnyAlly?player.Creature:card.TargetType==TargetType.AnyEnemy?enemy:null;
                    await card.OnPlayWrapper(ctx,target,false,new ResourceInfo{EnergySpent=3,EnergyValue=3,StarsSpent=3,StarValue=3},true);
                    count++;
                }catch(Exception e){var reason=canonical.Id+" +"+level+": "+e;errors.Add(reason);GD.Print("ROLE FAILURE: "+reason);}
            }
            CombatManager.Instance.Reset(false);RunManager.Instance.CleanUp();ModularRuntime.End();
        }
        System.IO.File.WriteAllLines(ProjectSettings.GlobalizePath("user://role-failures.txt"),errors);
        if(errors.Count>0)throw new Exception($"{errors.Count} role combat failures; {count} completed. See ROLE FAILURE entries.");
        GD.Print($"PASS: {count} other-character real-engine card play checks.");
    }
}
