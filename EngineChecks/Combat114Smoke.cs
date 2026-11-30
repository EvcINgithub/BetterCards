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
static class Combat114Smoke
{
    public static async Task Run()
    {
        var checks=0;void Check(bool value,string message){if(!value)throw new Exception("0.114 engine: "+message);checks++;}
        MegaCrit.Sts2.Core.Context.LocalContext.NetId=1;
        ModularRuntime.SelectProfile("builtin-fool-0114");ModularRuntime.Start("BetterCards114Combat");
        var player=Player.CreateForNewRun<Fool>(UnlockState.none,1);
        var run=RunState.CreateForTest([player],seed:"BetterCards114Combat");RunManager.Instance.SetUpTest(run,new NetSingleplayerGameService());
        var state=new CombatState(runState:run);state.AddPlayer(player);
        var enemy=state.CreateCreature(ModelDb.Monster<MockAttackMonster>().ToMutable(),CombatSide.Enemy,null);state.AddCreature(enemy);
        enemy.SetMaxHpInternal(10000);enemy.SetCurrentHpInternal(10000);CombatManager.Instance.SetUpCombat(state);
        var turn=AccessTools.Field(typeof(CombatManager),"_turnState").GetValue(CombatManager.Instance)!;AccessTools.Property(turn.GetType(),"IsInProgress").SetValue(turn,true);
        var ctx=new ThrowingPlayerChoiceContext();var selector=new MegaCrit.Sts2.Core.TestSupport.TestCardSelector();
        using var selection=MegaCrit.Sts2.Core.CardSelection.CardSelectorStack.SetTestSelector(selector);
        void Reset()
        {
            foreach(var creature in state.Creatures){foreach(var power in creature.Powers.ToArray())creature.RemovePowerInternal(power);creature.LoseBlockInternal(creature.Block);}
            foreach(var pile in new[]{PileType.Hand,PileType.Draw,PileType.Discard,PileType.Exhaust,PileType.Play})pile.GetPile(player).Clear(true);
            selector.Cleanup();for(var i=0;i<5;i++)selector.PrepareToSelect(new int[]{0});
        }
        T Add<T>(PileType pile=PileType.Hand) where T:CardModel,new(){var card=state.CreateCard<T>(player);pile.GetPile(player).AddInternal(card,silent:true);return card;}
        async Task<FoolPrototypeCard> Play<T>(bool upgraded=false) where T:FoolPrototypeCard,new()
        {
            var card=Add<T>(PileType.Play);if(upgraded&&card.IsUpgradable)card.UpgradeInternal(true);
            var target=card.TargetType==TargetType.AnyEnemy?enemy:card.TargetType==TargetType.AnyAlly?player.Creature:null;
            await card.OnPlayWrapper(ctx,target,false,new ResourceInfo{EnergySpent=0,EnergyValue=0,StarsSpent=0,StarValue=0},true);return card;
        }
        // Tune upgrades the first Ki's hand targets, with no old free-card-next-turn state.
        Reset();await Play<BetterCardsFool_113_Tune>();var upgradeTarget=Add<BetterCardsFool_113_StrikeFool>();await Play<BetterCardsFool_113_KiWhip>();
        Check(upgradeTarget.CurrentUpgradeLevel==1&&player.Creature.HasPower<TunePower>()&&!player.Creature.HasPower<BetterCardsFool_113_TunePower>(),"Tune uses old effect");
        Reset();Add<BetterCardsFool_113_Sadness>();await Play<BetterCardsFool_113_Growth>(true);
        Check(player.Creature.Block==11&&player.PlayerCombatState!.Hand.Cards.OfType<BetterCardsFool_113_Growth>().Single().CurrentUpgradeLevel==1,"Growth did not create upgraded self clone");
        Check(!player.PlayerCombatState!.Hand.Cards.OfType<BetterCardsFool_113_Sadness>().Any()&&!player.Creature.HasPower<StretchPower>(),"Growth retained old exhaust/stretch");
        Reset();Add<BetterCardsFool_113_Sadness>();await Play<BetterCardsFool_113_Florescence>(true);
        var ultimate=player.PlayerCombatState!.Hand.Cards.OfType<BetterCardsFool_113_TheShot>().Single();
        Check(ultimate.CurrentUpgradeLevel==1&&ultimate.EnergyCost.Canonical==0&&ultimate.Keywords.Contains(CardKeyword.Exhaust),"Florescence transformation/TheShot keywords");
        Reset();Add<BetterCardsFool_113_Sadness>();Add<BetterCardsFool_113_Sadness>();Add<BetterCardsFool_113_StrikeFool>(PileType.Draw);Add<BetterCardsFool_113_DefendFool>(PileType.Draw);
        await Play<BetterCardsFool_114_Optimism>();Check(PileType.Exhaust.GetPile(player).Cards.OfType<BetterCardsFool_113_Sadness>().Count()==2&&player.PlayerCombatState!.Hand.Cards.Count==2,"Optimism exhaust/draw");
        Reset();ArrowCmd.GainArrowSlot(player);await Play<BetterCardsFool_113_Quietus>();var before=enemy.CurrentHp;await Play<BetterCardsFool_113_QuickShot>();
        Check(before-enemy.CurrentHp==20&&!player.PlayerCombatState!.Arrows.Any(LegacyArrowDestruction.IsDestroyed),"0.114 Quietus destroyed arrows or wrong multiplier");
        Check(enemy.HasPower<ImpaledPower>(),"Quietus arrow no longer retrievable");
        await Play<BetterCardsFool_113_Recall>();Check(!enemy.HasPower<ImpaledPower>(),"Recall did not retrieve arrows");
        foreach(var level in new[]{0,1}){
            Reset();ArrowCmd.GainArrowSlot(player);await PowerCmd.Apply<AimPower>(ctx,player.Creature,4,player.Creature,null);before=enemy.CurrentHp;
            await Play<BetterCardsFool_113_HeavyShot>(level==1);Check(before-enemy.CurrentHp==(level==0?28:33),"Heavy Shot 3x/4x aim");
        }
        Reset();ArrowCmd.GainArrowSlot(player);Add<BetterCardsFool_113_StrikeFool>(PileType.Draw);Add<BetterCardsFool_113_DefendFool>(PileType.Draw);
        await Play<BetterCardsFool_113_TrickShot>();Check(player.PlayerCombatState!.Hand.Cards.Count==2,"Trick Shot did not draw on successful shot");
        Reset();Add<BetterCardsFool_113_WahSweep>();Add<BetterCardsFool_113_ChoReady>();Add<BetterCardsFool_113_KiChant>();before=enemy.CurrentHp;
        await Play<BetterCardsFool_113_WahSymphony>();Check(before-enemy.CurrentHp==14,"Symphony counted Wah-only cards");
        Reset();Add<BetterCardsFool_113_Sadness>();Add<BetterCardsFool_113_Sadness>();await Play<BetterCardsFool_113_PunchOfJoy>(true);
        Check(player.PlayerCombatState!.Hand.Cards.OfType<BetterCardsFool_113_Joy>().Count()==2,"Upgraded Punch converts two sadness");
        Reset();await Play<BetterCardsFool_113_MythicForm>(true);Check(player.Creature.HasPower<MythicFormPower>()&&!player.Creature.HasPower<BetterCardsFool_113_MythicFormPower>(),"Mythic Form uses legacy state");
        // Every 0.114 playable card through the native wrapper, with real module commands.
        foreach(var canonical in ModularRuntime.Cards){
            GD.Print("114 TITLE: "+canonical.Definition.Replaces+" = "+canonical.Original!.Title);
            foreach(var level in new[]{0,1}){
                var preview=(FoolPrototypeCard)canonical.ToMutable();if(level>0&&preview.IsUpgradable)preview.UpgradeInternal(true);
                Check(!preview.GetDescriptionForPile(PileType.None).Contains("9000000"),"Unformatted description "+canonical.Id);
                _=preview.HoverTips.ToArray();Check(ResourceLoader.Exists(preview.PortraitPath),"Missing art "+canonical.Id);
                if(canonical is BetterCardsFool_113_Sadness)continue;
                Reset();for(var i=0;i<4;i++)ArrowCmd.GainArrowSlot(player);
                for(var i=0;i<5;i++)Add<BetterCardsFool_113_StrikeFool>(PileType.Draw);
                Add<BetterCardsFool_113_QuickShot>(PileType.Discard);Add<BetterCardsFool_113_Sadness>();Add<BetterCardsFool_113_WahSweep>();
                var card=(FoolPrototypeCard)state.CreateCard(canonical,player);if(level>0&&card.IsUpgradable)card.UpgradeInternal(true);if(card.EnergyCost.CostsX)card.EnergyCost.CapturedXValue=3;
                PileType.Hand.GetPile(player).AddInternal(card,silent:true);
                var target=card.TargetType==TargetType.AnyAlly?player.Creature:card.TargetType==TargetType.AnyEnemy?enemy:null;
                GD.Print("PLAY114: "+card.Id+" level "+level);
                await card.OnPlayWrapper(ctx,target,false,new ResourceInfo{EnergySpent=3,EnergyValue=3,StarsSpent=0,StarValue=0},true);
                Check(player.Creature.IsAlive&&enemy.IsAlive,"Smoke battle ended "+card.Id);
            }
        }
        Reset();
        var survivor=enemy;var survivorBefore=survivor.CurrentHp;
        enemy=state.CreateCreature(ModelDb.Monster<MockAttackMonster>().ToMutable(),CombatSide.Enemy,null);state.AddCreature(enemy);enemy.SetMaxHpInternal(5);enemy.SetCurrentHpInternal(5);
        await Play<BetterCardsFool_113_Timber>();
        Check(enemy.IsDead&&survivorBefore-survivor.CurrentHp==30,"Timber fatal sweep did not hit surviving enemy");
        enemy=survivor;
        foreach(var act in run.Acts)act.GenerateRooms(run);
        var save=RunManager.Instance.ToSave(null);var json=MegaCrit.Sts2.Core.Saves.JsonSerializationUtility.ToJson(save);
        var disk=System.Text.Json.JsonSerializer.Deserialize(json,MegaCrit.Sts2.Core.Saves.JsonSerializationUtility.GetTypeInfo<MegaCrit.Sts2.Core.Saves.SerializableRun>())!;
        CombatManager.Instance.Reset(false);RunManager.Instance.CleanUp();ModularRuntime.SelectProfile("builtin-fool-0113");
        Check(ModularRuntime.SaveBlockReason(disk)!=null,"0.114 run accepted 0.113 config");
        ModularRuntime.SelectProfile("builtin-fool-0114");var loaded=RunState.FromSerializable(disk);
        Check(ModularRuntime.Active!.Read().RuleVersion=="0.114"&&loaded.Players.Single().Deck.Cards.All(c=>c is IModularCard),"0.114 snapshot load lost modular rules");
        ModularRuntime.End();GD.Print($"PASS: {checks} 0.114 real-engine checks; 94 card text/art and 93 playable cards at base/upgrade, changed mechanisms, cross-version save guard.");
    }
}


