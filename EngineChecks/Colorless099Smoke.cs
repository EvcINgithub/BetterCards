using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Factories;

static class Colorless099Smoke
{
    internal static async Task Run(Node root)
    {
        var count=0;void Check(bool ok,string why){if(!ok)throw new Exception("Colorless 0.99: "+why);count++;}
        ModularRuntime.SelectProfile("builtin-all-0099");Check(ModularRuntime.Cards.Count==539,"Old aggregate changed");
        Check(ModelDb.CardPool<ColorlessCardPool>().AllCards.All(c=>c is not FoolPrototypeCard),"Old aggregate unexpectedly replaces colorless cards");
        var oldFingerprint=RunConfiguration.Start("test",ModularRuntime.Draft,FoolPrototypeCatalog.Modules.Registry).Fingerprint;
        ModularRuntime.SelectProfile("builtin-all-colorless-0099");Check(ModularRuntime.Cards.Count==603,"New aggregate count");
        var all=ModelDb.CardPool<ColorlessCardPool>().AllCards.ToArray();Check(all.Length==64&&all.All(c=>c is FoolPrototypeCard),"Native/new colorless cards leaked");
        var expected=System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://../reference/099-source/cards-099-exact.json"))).RootElement.EnumerateArray().Where(x=>x.GetProperty("color").GetString()=="colorless").ToDictionary(x=>"CARD."+x.GetProperty("id").GetString());
        Check(all.Cast<FoolPrototypeCard>().Select(c=>c.Definition.Replaces!).ToHashSet().SetEquals(expected.Keys),"Historical pool identity mismatch");
        foreach(var canonical in all.Cast<FoolPrototypeCard>()){
            var source=expected[canonical.Definition.Replaces!];var card=(FoolPrototypeCard)canonical.ToMutable();
            foreach(var level in new[]{0,1}){
                if(level>0)card.UpgradeInternal(true);
                var cost=source.GetProperty("cost").GetInt32();if(level>0&&source.GetProperty("upgrade").TryGetProperty("cost",out var up))cost=up.GetInt32();
                Check(card.EnergyCost.GetWithModifiers(CostModifiers.None)==Math.Max(0,cost),"Historical energy cost: "+card.Id);
                var text=card.GetDescriptionForPile(PileType.None);Check(!string.IsNullOrWhiteSpace(text)&&!text.Contains('{')&&!text.Contains("900000"),"Unformatted description "+card.Id+": "+text);
                _=card.HoverTips.ToArray();Check(ResourceLoader.Exists(card.PortraitPath),"Missing portrait "+card.Id);
            }
        }
        Check(ModelDb.CardPool<ColorlessCardPool>().GetUnlockedCards(UnlockState.none,CardMultiplayerConstraint.MultiplayerOnly).Count()==64,"Colorless cards remain progression locked");
        Check(ModelDb.Card<BetterCardsRole_114_HiddenGem>().CanBeGeneratedInCombat,"Old Hidden Gem generation restriction");
        SerializableRun? save=null;
        using(var b=new RoleMechanismSmoke.Battle("colorless099")){
            foreach(var rarity in new[]{CardRarity.Uncommon,CardRarity.Rare})Check(CardFactory.CreateForMerchant(b.Player,all,[],rarity).Card is FoolPrototypeCard,"Merchant generated native colorless");
            Check(CardFactory.GetForCombat(b.Player,all,30,b.Player.RunState.Rng.CombatCardGeneration).All(c=>c is FoolPrototypeCard),"Combat generation leaked native colorless");
            foreach(var name in new[]{"Bolas","ThrummingHatchet"}){b.Reset();var returning=await b.Play(name);b.Player.PlayerCombatState!.IncrementTurnNumber();await returning.BeforeHandDraw(b.Player,b.Context,b.State);Check(returning.Pile?.Type==PileType.Hand,name+" did not return next turn");}
            b.Reset();var attack=b.Add("StrikeIronclad",PileType.Draw);attack.BaseReplayCount=2;await b.Play("HiddenGem");Check(attack.BaseReplayCount==4,"Hidden Gem cannot stack replay");
            var gem=b.Add("HiddenGem",PileType.Play);gem.UpgradeInternal(true);await b.Play(gem);Check(attack.BaseReplayCount==7,"Hidden Gem upgrade replay");
            b.Reset();b.Add("StrikeIronclad",PileType.Draw);await b.Play("Finesse");Check(b.Player.Creature.Block==4&&b.Player.PlayerCombatState!.Hand.Cards.Count==1,"Old Finesse block/draw");
            b.Reset();await b.Play("EternalArmor");Check(b.Player.Creature.GetPowerAmount<PlatingPower>()==7,"Old Eternal Armor");
            b.Reset();var energy=b.Player.PlayerCombatState!.Energy;await b.Play("Production");Check(b.Player.PlayerCombatState.Energy==energy+2,"Old Production energy");
            b.Reset();var run=(RunState)b.Player.RunState;var ally=Player.CreateForNewRun<Ironclad>(UnlockState.all,2);run.AddPlayerDebug(ally,-1);b.State.AddPlayer(ally);ally.ResetCombatState();ally.Creature.SetMaxHpInternal(100);ally.Creature.SetCurrentHpInternal(100);
            await b.Play("BeaconOfHope");await b.Play("BeaconOfHope");await CreatureCmd.GainBlock(b.Player.Creature,10,ValueProp.Unpowered,null);Check(ally.Creature.Block==10,"Beacon stack amount/share");
            await PowerCmd.Apply<BetterCardsRoles_099_BeaconOfHopePower>(b.Context,ally.Creature,1,ally.Creature,null);var before=b.Player.Creature.Block;await CreatureCmd.GainBlock(b.Player.Creature,4,ValueProp.Unpowered,null);Check(b.Player.Creature.Block==before+6,"Beacon reciprocal recursion guard");
            b.Reset();b.Add("FlashOfSteel",PileType.Deck);foreach(var act in run.Acts)act.GenerateRooms(run);save=RunManager.Instance.ToSave(null);
        }
        var canonicalSave=RunManager.CanonicalizeSave(save!,1);var message=new ClientLoadJoinResponseMessage{serializableRun=canonicalSave,playersAlreadyConnected=[]};var writer=new PacketWriter{WarnOnGrow=false};message.Serialize(writer);var reader=new PacketReader();reader.Reset(writer.Buffer);var received=new ClientLoadJoinResponseMessage();received.Deserialize(reader);Check(reader.BitPosition==writer.BitPosition,"Packet not fully consumed");
        var restored=RunState.FromSerializable(received.serializableRun!);Check(restored.Players.First().Deck.Cards.Any(c=>c is BetterCardsRole_114_FlashOfSteel),"Colorless save roundtrip");ModularRuntime.End();
        ModularRuntime.SelectProfile("builtin-all-0099");Check(ModularRuntime.SaveBlockReason(save!)!=null,"Old aggregate incorrectly accepts expanded save");Check(oldFingerprint==RunConfiguration.Start("test",ModularRuntime.Draft,FoolPrototypeCatalog.Modules.Registry).Fingerprint,"Old profile fingerprint changed");
        ModularRuntime.SelectProfile("builtin-all-colorless-0099");Check(ModularRuntime.SaveBlockReason(save!)==null,"Expanded save does not resume with matching profile");
        var parent=new Control();root.AddChild(parent);ModularProfilesOverlay.Open(parent);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);parent.QueueFree();
        var imported=ModularRuntime.ImportProfile(ModularRuntime.ExportProfile("builtin-all-colorless-0099"),"colorless-test");
        Check(imported.Id!="builtin-all-colorless-0099"&&ModularRuntime.Profiles.SelectedId=="builtin-all-colorless-0099"&&imported.Configuration.Scope=="AllCharactersWithColorless"&&imported.Description.Length>0,"Expanded profile import isolation/metadata");
        ModularRuntime.SelectProfile(imported.Id);var sparse=ModularRuntime.Draft;sparse.Cards.RemoveAll(c=>c.Replaces=="CARD.FINESSE");
        for(var i=0;i<sparse.Cards.Count;i++)if(sparse.Cards[i].RewardPool=="Necrobinder")sparse.Cards[i]=sparse.Cards[i] with {StarCost=new LevelNumber(2)};
        ModularRuntime.SaveDraft(sparse);
        Check(ModelDb.CardPool<ColorlessCardPool>().AllCards.Count()==63&&ModularRuntime.IsRemoved(RoleCatalog.Native("Finesse")),"Deleted colorless card fell back to original");
        using(var b=new RoleMechanismSmoke.Battle("discovery-star-cost")){b.Reset();await b.Play("Discovery");var chosen=b.Player.PlayerCombatState!.Hand.Cards.Single();Check(chosen.EnergyCost.GetWithModifiers(CostModifiers.All)==0&&chosen.CurrentStarCost==2,"Old Discovery must preserve star cost");}
        ModularRuntime.SelectProfile("builtin-all-colorless-0099");ModularRuntime.DeleteProfile(imported.Id);
        ModularRuntime.SelectProfile("builtin-all-0114");Check(ModularRuntime.Cards.Count==554&&ModelDb.CardPool<ColorlessCardPool>().AllCards.All(c=>c is not FoolPrototypeCard),"Vanilla scope did not restore");
        GD.Print($"PASS: {count} colorless 0.99 pool, upgrade, text, power, save, packet, UI and old-profile preservation checks.");
    }
}
