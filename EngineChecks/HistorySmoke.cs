using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;

static class HistorySmoke
{
    internal static async Task Run()
    {
        int n=0;void Check(bool ok,string why){if(!ok)throw new Exception("History: "+why);n++;}
        var bundles=HistoricalProfiles.Read().ToArray();Check(bundles.Length>=3,"Missing history bundles");
        var baseline=ConfigurationJson.Write(ModularRuntime.AllDefaults);
        foreach(var(id,doc)in bundles){
            ModularRuntime.SelectProfile(id);ModularRuntime.ValidateComplete(ModularRuntime.Draft);
            Check(ModularRuntime.Draft.RuleVersion==(id=="builtin-history-115"?"0.115":id=="builtin-history-113"?"0.113":"0.114"),"Fool stretch compatibility mode "+id);
            Check(ConfigurationJson.Write(ModularRuntime.Draft)==ConfigurationJson.Write(CardDependencies.PinSpecials(doc.Configuration)),"Profile installation altered data: "+id);
            foreach(var canonical in ModularRuntime.Cards)foreach(var level in new[]{0,1}){
                var card=(FoolPrototypeCard)canonical.ToMutable();if(level==1){if(!card.IsUpgradable)continue;card.UpgradeInternal(true);}
                var desc=card.GetDescriptionForPile(PileType.None);
                Check(!string.IsNullOrWhiteSpace(desc)&&!desc.Contains("900000")&&!desc.Contains("{effect"),id+" description "+card.Id+": "+desc);
                _=card.HoverTips.ToArray();Check(ResourceLoader.Exists(card.PortraitPath),"Missing historical art "+card.Id);
            }
            ModularRuntime.Start("history-packet-"+id);
            var envelope=ModularRuntime.Active!.Save();ModularRuntime.End();ModularRuntime.Restore(SnapshotCodec.Encode(envelope),"history-packet-"+id);
            Check(ModularRuntime.Active!.Save()==envelope,"Snapshot changed");ModularRuntime.End();
        }
        Check(ConfigurationJson.Write(ModularRuntime.AllDefaults)==baseline,"Current baseline mutated");
        ModularRuntime.SelectProfile("builtin-history-100");
        using(var b=new RoleMechanismSmoke.Battle("history100")){
            b.Reset();b.Add("StrikeIronclad");var energy=b.Player.PlayerCombatState!.Energy;await b.Play("ExpectAFight");Check(b.Player.PlayerCombatState.Energy==energy+1,"100 attack-based energy");
            await PlayerCmd.GainEnergy(4,b.Player);Check(b.Player.PlayerCombatState.Energy==energy+1,"100 energy lock");
            b.Reset();var rocket=b.Add("RocketPunch");var status=b.State.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("Dazed")),b.Player);await CardPileCmd.AddGeneratedCardToCombat(status,PileType.Discard,b.Player);
            Check(rocket.EnergyCost.GetWithModifiers(CostModifiers.All)==0,"100 rocket discount");rocket.EnergyCost.EndOfTurnCleanup();Check(rocket.EnergyCost.GetWithModifiers(CostModifiers.All)==0,"100 rocket discount must survive turn end");
            b.Reset();var custom=ModularRuntime.Cards.Single(c=>c.Definition.SourceCard=="CARD.PREPARE");var prepare=(FoolPrototypeCard)b.State.CreateCard(custom,b.Player);var discardA=b.Add("StrikeIronclad");var discardB=b.Add("DefendIronclad");b.Select(0,1);await b.Play(prepare);
            Check(b.Player.Creature.GetPowerAmount<EnergyNextTurnPower>()==2&&b.Player.PlayerCombatState.DiscardPile.Cards.Contains(discardA)&&b.Player.PlayerCombatState.DiscardPile.Cards.Contains(discardB),$"100 Prepare discard and delayed energy: energy={b.Player.Creature.GetPowerAmount<EnergyNextTurnPower>()}, discards={b.Player.PlayerCombatState.DiscardPile.Cards.Count}");
        }
        ModularRuntime.SelectProfile("builtin-history-109");
        foreach(var version in new[]{101,103,104,108}){
            ModularRuntime.SelectProfile("builtin-history-"+version);
            using(var b=new RoleMechanismSmoke.Battle("history-boundaries"+version)){
                b.Reset();var ally=MegaCrit.Sts2.Core.Entities.Players.Player.CreateForNewRun<MegaCrit.Sts2.Core.Models.Characters.Ironclad>(MegaCrit.Sts2.Core.Unlocks.UnlockState.none,2);((MegaCrit.Sts2.Core.Runs.RunState)b.Player.RunState).AddPlayerDebug(ally,-1);b.State.AddPlayer(ally);ally.ResetCombatState();ally.Creature.SetMaxHpInternal(100);ally.Creature.SetCurrentHpInternal(100);
                await b.Play("Tracking");await PowerCmd.Apply<WeakPower>(b.Context,b.Enemy,1,b.Player.Creature,null);var hp=b.Enemy.CurrentHp;await b.Play("StrikeIronclad");Check(hp-b.Enemy.CurrentHp==(version<108?12:9),"Tracking numeric cutover "+version);
                var allyStrike=(FoolPrototypeCard)b.State.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("StrikeIronclad")),ally);PileType.Hand.GetPile(ally).AddInternal(allyStrike,silent:true);hp=b.Enemy.CurrentHp;await b.Play(allyStrike);Check(hp-b.Enemy.CurrentHp==6,"Tracking clarification must not create a team effect "+version);
                if(version==101){
                    b.Reset();var blade=b.Add("SovereignBlade");var e=blade.ActiveEffects.Single(x=>x.Template=="Role.SovereignBlade.0");var hits=blade.Value(e,"HitCount");var cost=blade.EnergyCost.GetWithModifiers(CostModifiers.All);await b.Play("SwordSage");
                    Check(blade.Value(e,"HitCount")==hits+1&&blade.EnergyCost.GetWithModifiers(CostModifiers.All)==cost,"101 sword sage hits without cost increase");
                    await PowerCmd.Remove(b.Player.Creature.GetPower<BetterCardsHistory_101_SwordSagePower>()!);Check(blade.Value(e,"HitCount")==hits,"101 sword sage removal");
                }
                if(version==103){
                    b.Reset();for(int i=0;i<5;i++)b.Add("DefendIronclad");hp=b.Enemy.CurrentHp;var follow=(FoolPrototypeCard)b.State.CreateCard(ModularRuntime.Cards.Single(c=>c.Definition.SourceCard=="CARD.FOLLOW_THROUGH"),b.Player);await b.Play(follow);Check(hp-b.Enemy.CurrentHp==14,"103 follow through hand threshold");
                }
                b.Reset();await b.Play("Arsenal");var before=b.Player.Creature.GetPowerAmount<StrengthPower>();await CardPileCmd.AddGeneratedCardToCombat(b.State.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("Wound")),b.Player),PileType.Hand,ally);
                Check(b.Player.Creature.GetPowerAmount<StrengthPower>()-before==(version<104?1:0),"Arsenal recipient cutover "+version);
            }
        }
        ModularRuntime.SelectProfile("builtin-history-109");
        using(var b=new RoleMechanismSmoke.Battle("history109")){
            b.Reset();var existing=b.Add("StrikeIronclad");var a=b.Add("DefendIronclad",PileType.Draw);var c=b.Add("DefendIronclad",PileType.Draw);await b.Play("Expertise");
            Check(a.ShouldRetainThisTurn&&c.ShouldRetainThisTurn&&!existing.ShouldRetainThisTurn,"109 Expertise retains only drawn cards");
            b.Reset();await b.Play("Mirage");Check(b.Player.Creature.GetPowerAmount<EnergyNextTurnPower>()==1,"109 Mirage");
            b.Reset();await b.Play("PillarOfCreation");for(var i=0;i<2;i++)await CardPileCmd.AddGeneratedCardToCombat(b.State.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("Shiv")),b.Player),PileType.Hand,b.Player);
            Check(b.Player.Creature.Block==5,"109 first-creation limit");
            var power=b.Player.Creature.GetPower<BetterCardsHistory_109_FirstCreationPower>()!;await power.BeforeSideTurnStart(b.Context,MegaCrit.Sts2.Core.Combat.CombatSide.Player,[b.Player.Creature],b.State);
            await CardPileCmd.AddGeneratedCardToCombat(b.State.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("Shiv")),b.Player),PileType.Hand,b.Player);Check(b.Player.Creature.Block==10,"109 first-creation reset");
            b.Reset();await b.Play("Outbreak");var hp=b.Enemy.CurrentHp;await PowerCmd.Apply<PoisonPower>(b.Context,b.Enemy,1,b.Player.Creature,null);Check(hp-b.Enemy.CurrentHp==4,"109 poison application damage");
        }
        ModularRuntime.SelectProfile("builtin-history-111");
        using(var b=new RoleMechanismSmoke.Battle("history111")){
            b.Reset();await PowerCmd.Apply<StrengthPower>(b.Context,b.Player.Creature,2,b.Player.Creature,null);await b.Play("ExpectAFight");Check(b.Player.Creature.Block==25,"111 Strength-scaled Block");
            b.Reset();var energy=b.Player.PlayerCombatState!.Energy;await b.Play("ForgottenRitual");Check(b.Player.PlayerCombatState.Energy==energy+3,"111 unconditional Forgotten Ritual");
        }
        GD.Print($"PASS: {n} historical profile and mechanism checks.");
    }
}
