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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;
static class CombatSmoke
{
    public static async Task Run()
    {
        var checks=0;void Check(bool value,string name){if(!value)throw new Exception("Native combat: "+name);checks++;}
        MegaCrit.Sts2.Core.Context.LocalContext.NetId=1;
        ModularRuntime.Start("BetterCardsCombat");
        var player=Player.CreateForNewRun<Fool>(UnlockState.all,1);
        var run=RunState.CreateForTest([player],seed:"BetterCardsCombat");
        RunManager.Instance.SetUpTest(run,new NetSingleplayerGameService());
        var state=new CombatState(runState:run);state.AddPlayer(player);
        var enemy=state.CreateCreature(ModelDb.Monster<MockAttackMonster>().ToMutable(),CombatSide.Enemy,null);state.AddCreature(enemy);
        enemy.SetMaxHpInternal(10000);enemy.SetCurrentHpInternal(10000);
        CombatManager.Instance.SetUpCombat(state);
        var turn=AccessTools.Field(typeof(CombatManager),"_turnState").GetValue(CombatManager.Instance)!;
        AccessTools.Property(turn.GetType(),"IsInProgress").SetValue(turn,true);
        var ctx=new ThrowingPlayerChoiceContext();
        async Task<FoolPrototypeCard> Play<T>(Creature? target=null) where T:FoolPrototypeCard
        {
            var card=state.CreateCard<T>(player);PileType.Play.GetPile(player).AddInternal(card,silent:true);
            await card.OnPlayWrapper(ctx,target,false,new ResourceInfo{EnergySpent=0,EnergyValue=0,StarsSpent=0,StarValue=0},true);
            GD.Print("COMBAT: "+typeof(T).Name);
            return card;
        }

        await Play<BetterCardsFool_113_StrikeFool>(enemy);Check(enemy.CurrentHp==9994,"Strike damage");
        await Play<BetterCardsFool_113_DefendFool>();Check(player.Creature.Block==5,"Defend block");
        await Play<BetterCardsFool_113_Rummage>();Check(player.PlayerCombatState!.Hand.Cards.OfType<BetterCardsFool_113_Sadness>().Any(),"Sadness generation");
        await Play<BetterCardsFool_113_Growth>();Check(!player.PlayerCombatState.Hand.Cards.OfType<BetterCardsFool_113_Sadness>().Any()&&player.Creature.GetPowerAmount<StretchPower>()>0,"Growth consumes modular sadness");
        ArrowCmd.GainArrowSlot(player);
        var before=enemy.CurrentHp;await Play<BetterCardsFool_113_QuickShot>(enemy);Check(enemy.CurrentHp<before&&enemy.HasPower<ImpaledPower>(),"Arrow impale");
        await Play<BetterCardsFool_113_Quietus>();ArrowCmd.GainArrowSlot(player);
        before=enemy.CurrentHp;var slots=player.PlayerCombatState.Arrows.ToArray();
        await Play<BetterCardsFool_113_QuickShot>(enemy);
        Check(before-enemy.CurrentHp==20,"Quietus doubles shot");
        Check(slots.Any(LegacyArrowDestruction.IsDestroyed),"Quietus destroys arrow after actual attack");
        await Play<BetterCardsFool_113_AllIsWell>();before=player.Creature.Block;
        await Play<BetterCardsFool_113_SorrowfulStrike>(enemy);Check(player.Creature.Block>=before+8,"Generated sadness triggers independent legacy state");
        var sadness=player.PlayerCombatState.Hand.Cards.OfType<BetterCardsFool_113_Sadness>().Count();
        await Play<BetterCardsFool_113_PunchOfJoy>(enemy);Check(player.PlayerCombatState.Hand.Cards.OfType<BetterCardsFool_113_Sadness>().Count()==sadness-1 && player.PlayerCombatState.Hand.Cards.OfType<BetterCardsFool_113_Joy>().Any(),"Modular sadness transforms to modular joy");
        await Play<BetterCardsFool_113_Ennui>();Check(player.Creature.GetPowerAmount<BetterCardsFool_113_EnnuiPower>()==2,"Old Ennui applies");
        await Play<BetterCardsFool_113_MythicForm>();Check(player.Creature.GetPowerAmount<BetterCardsFool_113_MythicFormPower>()==1,"Old Mythic Form applies");
        await Play<BetterCardsFool_113_KiVerse>();Check(player.Creature.GetPowerAmount<BetterCardsFool_113_KiVersePower>()==1,"Old Ki Verse applies");
        var selector=new MegaCrit.Sts2.Core.TestSupport.TestCardSelector();
        using var selectionScope=MegaCrit.Sts2.Core.CardSelection.CardSelectorStack.SetTestSelector(selector);
        foreach(var canonical in ModularRuntime.Cards.Where(c=>c is not BetterCardsFool_113_Sadness))
        foreach(var level in new[]{0,1}){
            foreach(var creature in state.Creatures){foreach(var power in creature.Powers.ToArray())creature.RemovePowerInternal(power);creature.LoseBlockInternal(creature.Block);}
            foreach(var pile in new[]{PileType.Hand,PileType.Draw,PileType.Discard,PileType.Exhaust,PileType.Play})pile.GetPile(player).Clear(true);
            for(var i=0;i<4;i++)ArrowCmd.GainArrowSlot(player);
            for(var i=0;i<5;i++)PileType.Draw.GetPile(player).AddInternal(state.CreateCard<BetterCardsFool_113_StrikeFool>(player),silent:true);
            PileType.Discard.GetPile(player).AddInternal(state.CreateCard<BetterCardsFool_113_QuickShot>(player),silent:true);
            PileType.Hand.GetPile(player).AddInternal(state.CreateCard<BetterCardsFool_113_Sadness>(player),silent:true);
            PileType.Hand.GetPile(player).AddInternal(state.CreateCard<BetterCardsFool_113_WahSweep>(player),silent:true);
            selector.Cleanup();for(var i=0;i<4;i++)selector.PrepareToSelect(new int[]{0});
            var card=(FoolPrototypeCard)state.CreateCard(canonical,player);
            if(level>0 && card.IsUpgradable)card.UpgradeInternal(true);
            if(card.EnergyCost.CostsX)card.EnergyCost.CapturedXValue=3;
            PileType.Hand.GetPile(player).AddInternal(card,silent:true);
            var target=card.TargetType==TargetType.AnyAlly?player.Creature:card.TargetType==TargetType.AnyEnemy?enemy:null;
            GD.Print("PLAY: "+card.Id+" level "+level);
            await card.OnPlayWrapper(ctx,target,false,new ResourceInfo{EnergySpent=3,EnergyValue=3,StarsSpent=0,StarValue=0},true);
            Check(player.Creature.IsAlive&&enemy.IsAlive,"Smoke battle terminated unexpectedly: "+card.Id);
        }
                var deckCard=run.CreateCard<BetterCardsFool_113_ShowOff>(player);player.Deck.AddInternal(deckCard,silent:true);deckCard.IncreasePermanentGrowth("effect1",4);deckCard.UpgradeInternal(true);
        foreach(var act in run.Acts)act.GenerateRooms(run);
        var save=RunManager.Instance.ToSave(null);
        var disk=System.Text.Json.JsonSerializer.Deserialize(MegaCrit.Sts2.Core.Saves.JsonSerializationUtility.ToJson(save),MegaCrit.Sts2.Core.Saves.JsonSerializationUtility.GetTypeInfo<MegaCrit.Sts2.Core.Saves.SerializableRun>())!;
        var fingerprint=ModularRuntime.Active!.Fingerprint;
        var changed=ModularRuntime.Draft;var strike=changed.Cards.FindIndex(c=>c.Id.EndsWith("STRIKE_FOOL"));changed.Cards[strike]=changed.Cards[strike] with {Cost=new(2)};ModularRuntime.SaveDraft(changed);
        Check(ModularRuntime.Active.Fingerprint==fingerprint,"Draft changed live battle definition");
        CombatManager.Instance.Reset(false);RunManager.Instance.CleanUp();
        var reason=ModularRuntime.SaveBlockReason(disk);
        Check(reason!=null&&reason.Contains("不匹配"),"Continue did not explain mismatch");
        var rejected=false;try{RunState.FromSerializable(disk);}catch(System.IO.InvalidDataException){rejected=true;}
        Check(rejected&&ModularRuntime.Active==null,"Native load accepted mismatched config or mutated active run");
        Check(disk.Modifiers.Count==save.Modifiers.Count,"Rejected load altered save marker");
        ModularRuntime.SaveDraft(ModularRuntime.DefaultsFor("0.113"));
        var canonicalSave=RunManager.CanonicalizeSave(disk,1);
        Check(ModularRuntime.Active==null,"Multiplayer preflight left an active run lock");
        Check(ModularRuntime.SaveBlockReason(canonicalSave)==null,"Canonicalization lost snapshot");
        var loaded=RunState.FromSerializable(disk);
        Check(ModularRuntime.Active!.Fingerprint==fingerprint,"Native save load did not restore frozen config");
        Check(loaded.Players.Single().Deck.Cards.All(c=>c is FoolPrototypeCard),"Native save load returned vanilla cards");
        var grown=(FoolPrototypeCard)loaded.Players.Single().Deck.Cards.Single(c=>c is BetterCardsFool_113_ShowOff);
        Check(grown.CurrentUpgradeLevel==1 && grown.GetPermanentGrowth("effect1")==4,"Upgrade/growth lost on native run save roundtrip");
        Check(ModelDb.Card<BetterCardsFool_113_StrikeFool>().EnergyCost.Canonical==1,"Loading old snapshot used changed file");
        ModularRuntime.End();ModularRuntime.SaveDraft(ModularRuntime.DefaultsFor("0.113"));
        GD.Print($"PASS: {checks} real-engine command checks; actual damage, block, powers, generated cards and arrows.");
    }
}
