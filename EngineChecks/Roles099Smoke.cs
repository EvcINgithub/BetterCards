using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;

static class Roles099Smoke
{
    internal static async Task Run(Node root)
    {
        var count=0;void Check(bool value,string why){if(!value)throw new Exception("0.99 roles: "+why);count++;}
        var original=ConfigurationJson.Write(ModularRuntime.AllDefaults);
        var bundles=BuiltIn099Profiles.Read().ToArray();Check(bundles.Length==9,"Missing bundled profiles");
        foreach(var (id,doc) in bundles){
            ModularRuntime.SelectProfile(id);ModularRuntime.ValidateComplete(ModularRuntime.Draft);
            Check(ConfigurationJson.Write(ModularRuntime.Draft)==ConfigurationJson.Write(doc.Configuration),"Bundled profile altered");
            foreach(var canonical in ModularRuntime.Cards){
                var card=(FoolPrototypeCard)canonical.ToMutable();
                foreach(var level in new[]{0,1}){
                    if(level>0){if(!card.IsUpgradable)continue;card.UpgradeInternal(true);}
                    var text=card.GetDescriptionForPile(PileType.None);
                    Check(!string.IsNullOrWhiteSpace(text)&&!text.Contains("9000000")&&!text.Contains("{effect"),"Invalid text: "+card.Id);
                    Check(card.EnergyCost.Canonical>=0||card.Keywords.Contains(CardKeyword.Unplayable),"Invalid cost");
                    _=card.HoverTips.ToArray();
                }
            }
            Check(ModularRuntime.Cards.Count==doc.Configuration.Cards.Count,"Profile card count differs");
        }
        Check(ConfigurationJson.Write(ModularRuntime.AllDefaults)==original,"Historical profiles mutated 0.114 baseline");
        ModularRuntime.SelectProfile("builtin-all-0099");
        Check(ModularRuntime.Cards.Count==539,"Unexpected combined count");
        Check(ModularRuntime.Draft.Cards.Count(c=>c.RewardPool=="Ironclad")==87,"Ironclad pool mismatch");
        foreach(var pool in new[]{"Silent","Regent","Necrobinder","Defect"})Check(ModularRuntime.Draft.Cards.Count(c=>c.RewardPool==pool)==88,pool+" pool mismatch");
        SerializableRun? saved=null;
        using(var b=new RoleMechanismSmoke.Battle("roles-099")){
            decimal hp;FoolPrototypeCard card;
            b.Reset();var top=b.Add("StrikeIronclad",PileType.Draw);var hand=b.Add("DefendIronclad");await b.Play("Cinder");Check(top.Pile!.Type==PileType.Exhaust&&hand.Pile!.Type==PileType.Hand,"Cinder exhausted wrong pile");
            b.Reset();await b.Play("DrumOfBattle");var drum=b.Player.Creature.GetPower<BetterCardsRoles_099_DrumOfBattlePower>();Check(drum?.Amount==1,"Drum not applied");top=b.Add("StrikeIronclad",PileType.Discard);await drum!.BeforeHandDrawLate(b.Player,b.Context,b.State);Check(top.Pile!.Type==PileType.Exhaust,"Drum did not reshuffle/exhaust before hand draw");
            b.Reset();b.Add("StrikeIronclad");b.Add("StrikeIronclad");b.Add("DefendIronclad");var energy=b.Player.PlayerCombatState!.Energy;await b.Play("ExpectAFight");Check(b.Player.PlayerCombatState.Energy==energy+2,"Old Expect a Fight energy");
            b.Reset();hp=b.Enemy.CurrentHp;await b.Play("Conflagration");Check(hp-b.Enemy.CurrentHp==10,"Old Conflagration counts earlier Cinder; actual="+(hp-b.Enemy.CurrentHp));
            b.Reset();card=(FoolPrototypeCard)b.State.CreateCard(ModularRuntime.Cards.Single(c=>c.Definition.SourceCard=="CARD.GRAPPLE"),b.Player);PileType.Play.GetPile(b.Player).AddInternal(card,silent:true);hp=b.Enemy.CurrentHp;await b.Play(card);Check(hp-b.Enemy.CurrentHp==7,"Grapple direct damage");await CreatureCmd.GainBlock(b.Player.Creature,5,ValueProp.Unpowered,null);Check(hp-b.Enemy.CurrentHp==12,"Grapple block trigger");var grapple=b.Enemy.GetPower<BetterCardsRoles_099_GrapplePower>();await grapple!.AfterSideTurnEnd(b.Context,CombatSide.Player,[b.Player.Creature]);Check(!b.Enemy.HasPower<BetterCardsRoles_099_GrapplePower>(),"Grapple expiry");
            b.Reset();card=b.Add("PactsEnd");Check(!(bool)AccessTools.Property(typeof(FoolPrototypeCard),"IsPlayable").GetValue(card)!,"Pacts End allowed under threshold");for(var i=0;i<3;i++)b.Add("StrikeIronclad",PileType.Exhaust);Check((bool)AccessTools.Property(typeof(FoolPrototypeCard),"IsPlayable").GetValue(card)!,"Pacts End blocked with enough exhaust");hp=b.Enemy.CurrentHp;await b.Play(card);Check(hp-b.Enemy.CurrentHp==17,"Pacts End damage");
            b.Reset();for(var i=0;i<2;i++)b.Add("DefendIronclad");for(var i=0;i<4;i++)b.Add("StrikeIronclad",PileType.Draw);await b.Play("Stoke");Check(b.Player.PlayerCombatState.Hand.Cards.Count==2&&b.Player.PlayerCombatState.ExhaustPile.Cards.Count==3,"Stoke should draw for exhausted hand");
            b.Reset();await b.Play("Arsenal");var arsenal=b.Player.Creature.GetPower<BetterCardsRoles_099_ArsenalPower>();Check(arsenal?.Amount==1&&!b.Player.Creature.HasPower<ArsenalPower>(),"Old Arsenal identity");var colorless=ModelDb.GetById<CardModel>(ModelDb.GetId(typeof(MegaCrit.Sts2.Core.Models.Cards.FlashOfSteel))).ToMutable();colorless.Owner=b.Player;await arsenal!.AfterCardPlayed(b.Context,new CardPlay{Card=colorless,Player=b.Player,Target=b.Enemy,ResultPile=PileType.Discard,Resources=new(){EnergySpent=0,EnergyValue=0,StarsSpent=0,StarValue=0},IsAutoPlay=false,PlayIndex=0,PlayCount=1});Check(b.Player.Creature.GetPowerAmount<StrengthPower>()==1,"Old Arsenal colorless trigger");
            b.Reset();b.Add("StrikeIronclad");b.Select(0);hp=b.Enemy.CurrentHp;await b.Play("Begone");Check(hp-b.Enemy.CurrentHp==4&&b.Player.PlayerCombatState.Hand.Cards.Any(c=>RoleResources.Is(c,"MinionDiveBomb")),"Old Begone damage/transformation");
            b.Reset();for(var i=0;i<2;i++)b.Add("StrikeIronclad",PileType.Draw);b.Select(0,1);card=b.Add("Charge",PileType.Play);card.UpgradeInternal(true);await b.Play(card);Check(b.Player.PlayerCombatState.DrawPile.Cards.Count(c=>RoleResources.Is(c,"MinionStrike")&&c.IsUpgraded)==2,"Old Charge upgraded minions");
            b.Reset();await b.Play("SwordSage");await b.Play("Parry");await RoleForge.Forge(5,b.Player,null);var blade=(FoolPrototypeCard)b.Player.PlayerCombatState.Hand.Cards.Single(c=>RoleResources.Is(c,"SovereignBlade"));var sage=b.Player.Creature.GetPower<BetterCardsRoles_099_SwordSagePower>();Check(sage!.TryModifyEnergyCostInCombat(blade,2,out var cost)&&cost==3,"Old Sword Sage cost");Check(blade.BaseReplayCount==0,"Old Sword Sage must add hits, not replay");await PowerCmd.Apply<DexterityPower>(b.Context,b.Player.Creature,9,b.Player.Creature,null);hp=b.Enemy.CurrentHp;await b.Play(blade);Check(hp-b.Enemy.CurrentHp==30&&b.Player.Creature.Block==6,"Old Sword Sage hits/Parry unpowered block");
            b.Reset();energy=b.Player.PlayerCombatState.Energy;await b.Play("BorrowedTime");Check(b.Player.PlayerCombatState.Energy==energy+1&&b.Player.Creature.GetPowerAmount<DoomPower>()==3&&!b.Player.Creature.HasPower<BorrowedTimePower>(),"Old Borrowed Time doom/energy");
            b.Reset();for(var i=0;i<8;i++)b.Add("StrikeIronclad");await b.Play("Eidolon");Check(!b.Player.Creature.HasPower<IntangiblePower>(),"Eidolon fired with 8 cards");b.Reset();for(var i=0;i<9;i++)b.Add("StrikeIronclad");await b.Play("Eidolon");Check(b.Player.Creature.GetPowerAmount<IntangiblePower>()==1&&b.Player.PlayerCombatState.ExhaustPile.Cards.Count==9,"Eidolon 9 card threshold");
            b.Reset();card=b.Add("GraveWarden",PileType.Play);card.UpgradeInternal(true);await b.Play(card);Check(b.Player.Creature.Block==10&&b.Player.PlayerCombatState.DrawPile.Cards.Any(c=>RoleResources.Is(c,"Soul")&&c.IsUpgraded),"Grave Warden upgraded soul");
            b.Reset();b.Add("StrikeIronclad",PileType.Draw);b.Select(0);card=b.Add("Seance",PileType.Play);card.UpgradeInternal(true);await b.Play(card);Check(b.Player.PlayerCombatState.DrawPile.Cards.Single().IsUpgraded&&RoleResources.Is(b.Player.PlayerCombatState.DrawPile.Cards.Single(),"Soul"),"Seance upgraded soul");
            b.Reset();await OstyCmd.Summon(b.Context,b.Player,20,null);var ostyHp=b.Player.Osty!.MaxHp;await b.Play("Sacrifice");Check(!b.Player.IsOstyAlive&&b.Player.Creature.Block==ostyHp*2,"Sacrifice double max HP");
            b.Reset();hp=b.Enemy.CurrentHp;await b.Play("Hyperbeam");Check(hp-b.Enemy.CurrentHp==26&&b.Player.Creature.GetPowerAmount<FocusPower>()==-3&&!b.Player.Creature.HasPower<HyperbeamFocusDownPower>(),"Hyperbeam permanent focus");
            b.Reset();var rocket=b.Add("RocketPunch");var status=b.State.CreateCard<MegaCrit.Sts2.Core.Models.Cards.Dazed>(b.Player);await rocket.AfterCardGeneratedForCombat(status,null);Check(rocket.EnergyCost.GetWithModifiers(CostModifiers.All)==0,"Rocket Punch should react to enemy-generated status");
            b.Reset();await OrbCmd.AddSlots(b.Player,2);await OrbCmd.Channel<LightningOrb>(b.Context,b.Player);hp=b.Enemy.CurrentHp;await b.Play("Shatter");Check(hp-b.Enemy.CurrentHp==19&&b.Player.PlayerCombatState.OrbQueue.Orbs.Count==0,"Shatter should evoke once");
            b.Reset();await OrbCmd.Channel<LightningOrb>(b.Context,b.Player);card=b.Add("TeslaCoil",PileType.Play);card.UpgradeInternal(true);hp=b.Enemy.CurrentHp;await b.Play(card);Check(hp-b.Enemy.CurrentHp==9,"Upgraded Tesla Coil should trigger lightning once");
            b.Reset();card=b.Add("HowlFromBeyond",PileType.Exhaust);hp=b.Enemy.CurrentHp;await card.BeforeHandDraw(b.Player,b.Context,b.State);Check(hp-b.Enemy.CurrentHp==16&&card.Pile!.Type==PileType.Discard,"Howl start-of-turn autoplay");hp=b.Enemy.CurrentHp;await card.AfterAutoPostPlayPhaseEntered(b.Context,b.Player);Check(hp==b.Enemy.CurrentHp,"Old Howl also triggered at turn end");
            b.Reset();await b.Play("Tank");var tank=b.Player.Creature.GetPower<BetterCardsRoles_099_TankPower>();Check(tank!.ModifyDamageMultiplicative(b.Player.Creature,10,ValueProp.Move,b.Enemy,null,null)==2,"Old Tank double damage");
            b.Reset();b.Add("StrikeIronclad",PileType.Draw);await CreatureCmd.Damage(b.Context,b.Player.Creature,1,ValueProp.Unpowered,b.Enemy);hp=b.Enemy.CurrentHp;await b.Play("Spite");Check(hp-b.Enemy.CurrentHp==6&&b.Player.PlayerCombatState.Hand.Cards.Count==1,"Spite draws after losing HP");
            b.Reset();await b.Play("SwordSage");await RoleForge.Forge(0,b.Player,null);blade=(FoolPrototypeCard)b.Player.PlayerCombatState.Hand.Cards.Single(c=>RoleResources.Is(c,"SovereignBlade"));Check(blade.DynamicVars["effect1_HitCount"].BaseValue==2,"Sword Sage hit count preview");var clone=(FoolPrototypeCard)blade.CreateClone();await b.Player.Creature.GetPower<BetterCardsRoles_099_SwordSagePower>()!.AfterCardEnteredCombat(clone);Check(clone.DynamicVars["effect1_HitCount"].BaseValue==2,"Cloning doubled old Sword Sage bonus");await PowerCmd.Remove(b.Player.Creature.GetPower<BetterCardsRoles_099_SwordSagePower>()!);Check(blade.DynamicVars["effect1_HitCount"].BaseValue==1,"Removing old Sword Sage did not restore hit count");
            var custom=b.Player.RunState.CreateCard(ModularRuntime.Cards.Single(c=>c.Definition.SourceCard=="CARD.GRAPPLE"),b.Player);b.Player.Deck.AddInternal(custom,silent:true);
            foreach(var act in b.Player.RunState.Acts)act.GenerateRooms((RunState)b.Player.RunState);
            saved=RunManager.Instance.ToSave(null);
        }
        var disk=System.Text.Json.JsonSerializer.Deserialize(JsonSerializationUtility.ToJson(saved!),JsonSerializationUtility.GetTypeInfo<SerializableRun>())!;
        var canonicalSave=RunManager.CanonicalizeSave(disk,1);Check(ModularRuntime.Active==null,"Save preview left active run lock");
        var message=new ClientLoadJoinResponseMessage{serializableRun=canonicalSave,playersAlreadyConnected=[]};var writer=new PacketWriter{WarnOnGrow=false};message.Serialize(writer);var reader=new PacketReader();reader.Reset(writer.Buffer);var received=new ClientLoadJoinResponseMessage();received.Deserialize(reader);Check(reader.BitPosition==writer.BitPosition,"Historical loaded-run packet truncated");
        var restored=RunState.FromSerializable(received.serializableRun!);Check(restored.Players.Single().Deck.Cards.Any(c=>c is BetterCardsDynamicCard&&c.Id.ToString().EndsWith("GRAPPLE")),"Old custom card lost through save/packet");ModularRuntime.End();
        var parent=new Control();root.AddChild(parent);ModularProfilesOverlay.Open(parent);
        var overlay=parent.GetNode<ModularProfilesOverlay>("BetterCardsProfiles");var list=(ItemList)AccessTools.Field(typeof(ModularProfilesOverlay),"_profiles").GetValue(overlay)!;
        foreach(var (id,_) in bundles)Check(Enumerable.Range(0,list.ItemCount).Any(i=>list.GetItemMetadata(i).AsString()==id),"Bundled profile absent from menu: "+id);
        parent.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        ModularRuntime.SelectProfile("builtin-all-0114");Check(ModularRuntime.Cards.Count==554,"Cannot return to 0.114");
        GD.Print($"PASS: {count} 0.99 checks: nine bundled profiles, descriptions/upgrades, role pools, historical commands and profile menu. No live multiplayer claim.");
    }
}




