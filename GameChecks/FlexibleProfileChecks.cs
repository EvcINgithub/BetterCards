using BetterCards.Core;
using BetterCards.Modular;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Unlocks;

static class FlexibleProfileChecks
{
    internal static void Run()
    {
        var count=0;void Check(bool ok,string why){if(!ok)throw new Exception("Flexible: "+why);count++;}
        void Reject(CardConfiguration c,string why){try{ModularRuntime.ValidateComplete(c);}catch(InvalidDataException){count++;return;}throw new Exception(why);}
        var previous=ModularRuntime.Profiles.SelectedId;
        var initialHash=ModelIdSerializationCache.Hash;
        var config=ModularRuntime.AllDefaults;
        var strike=config.Cards.Single(c=>c.Replaces=="CARD.STRIKE_SILENT");
        config.Cards.RemoveAll(c=>c.Replaces is "CARD.STRIKE_SILENT" or "CARD.SIDESTEP" or "CARD.NEUTRALIZE" or "CARD.CLAW" or "CARD.DIVINE_SHOT");
        var custom=CustomCards.Copy(strike) with{StartingCopies=2,RewardEligible=false};config.Cards.Add(custom);
        ModularRuntime.ValidateComplete(config);Check(config.Cards.Count==550,"Sparse size");
        var id=ModularRuntime.CreateProfile("自由卡组测试",config);ModularRuntime.SelectProfile(id);
        var model=ModelDb.GetById<CardModel>(ModelId.Deserialize(custom.Id));
        Check(model.Id.ToString()==custom.Id&&model is BetterCardsDynamicCard,"Custom registry");
        Check(ModularRuntime.Pool("Silent").AllCards.Any(c=>c.Id==model.Id),"Custom pool membership");
        Check(!ModularRuntime.Pool("Silent").AllCards.Any(c=>c.Id.ToString().Contains("SIDESTEP")),"Deleted reward leaked");
        Check(MegaCrit.Sts2.Core.Models.Relics.ArchaicTooth.TranscendenceCards.All(c=>!c.Id.ToString().EndsWith("SUPPRESS")&&!c.Id.ToString().EndsWith("DIVINE_SHOT")),"Ancient transformation restored deleted cards");
        Check(RoleItemFactoryPatch.EligibleClawBundle(ModelDb.Character<Defect>())==null,"Deleted Claw special bundle");
        Check(!ModelDb.Character<Silent>().StartingDeck.Any(c=>c.Id.ToString().Contains("STRIKE_SILENT")),"Deleted starter leaked");
        Check(ModelDb.Character<Silent>().StartingDeck.Count(c=>c.Id==model.Id)==2,"Custom starting count");
        Check(!ModularRuntime.Pool("Silent").GetUnlockedCards(UnlockState.none,CardMultiplayerConstraint.SingleplayerOnly).Any(c=>c.Id==model.Id),"Reward exclusion");
        var mutable=(FoolPrototypeCard)model.ToMutable();mutable.UpgradeInternal(true);mutable.IncreasePermanentGrowth("test",7);
        var loaded=(FoolPrototypeCard)CardModel.FromSerializable(mutable.ToSerializable());
        Check(loaded.Id==model.Id&&loaded.CurrentUpgradeLevel==1&&loaded.GetPermanentGrowth("test")==7,"Custom save/load");
        void Wire(bool full){var writer=new PacketWriter();if(full)writer.WriteFullModelId(model.Id);else writer.WriteModelEntry(model.Id);writer.WriteInt(123,16);var reader=new PacketReader();reader.Reset(writer.Buffer);var result=full?reader.ReadFullModelId():CustomCardReader.ReadId(reader);Check(result==model.Id&&reader.ReadInt(16)==123,"Custom wire alignment "+full);}
        Wire(false);Wire(true);
        var serial=mutable.ToSerializable();var packet=new PacketWriter();serial.Serialize(packet);packet.WriteInt(901,16);
        var input=new PacketReader();input.Reset(packet.Buffer);var roundTrip=new MegaCrit.Sts2.Core.Saves.Runs.SerializableCard();roundTrip.Deserialize(input);
        Check(roundTrip.Id==model.Id&&input.ReadInt(16)==901&&input.BitPosition==packet.BitPosition,"Native custom card packet");
        var modifiers=new List<ModifierModel>();ShareHostConfigurationPatch.Prefix("custom-wire",ref modifiers,false);var fingerprint=ModularRuntime.Active!.Fingerprint;
        var lobby=new MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby.LobbyBeginRunMessage{playersInLobby=[],seed="custom-wire",act1="OVERGROWTH",modifiers=modifiers.Select(m=>m.ToSerializable()).ToList()};
        packet=new(){WarnOnGrow=false};lobby.Serialize(packet);input.Reset(packet.Buffer);var incoming=new MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby.LobbyBeginRunMessage();incoming.Deserialize(input);
        ModularRuntime.End();ModularRuntime.SelectProfile(previous);var remote=incoming.modifiers!.Select(ModifierModel.FromSerializable).ToList();ReceiveHostConfigurationPatch.Prefix(incoming.seed!,ref remote);
        Check(ModularRuntime.Active!.Fingerprint==fingerprint&&ModelDb.GetByIdOrNull<CardModel>(model.Id) is BetterCardsDynamicCard,"Host custom definitions before player creation");
        ModularRuntime.End();ModularRuntime.SelectProfile(id);
        var transfer=ModularRuntime.ImportProfile(ModularRuntime.ExportProfile(id),"ignored");
        Check(transfer.Configuration.Cards.Any(c=>c.Id==custom.Id)&&ModularRuntime.Profiles.SelectedId==id,"Custom transfer identity/selection");
        var expanded=ModularRuntime.AllDefaults;for(var i=0;i<40;i++)expanded.Cards.Add(CustomCards.Copy(strike));ModularRuntime.ValidateComplete(expanded);
        var many=ModularRuntime.CreateProfile("超过基线",expanded);ModularRuntime.SelectProfile(many);Check(ModularRuntime.Cards.Count==594,"Arbitrary extra cards");
        ModelIdSerializationCache.ResetForTest();
        ModelIdSerializationCache.Init();
        ModelDb.InitIds();
        Check(ModelIdSerializationCache.Hash==initialHash,"Extra profile instances changed the native handshake hash");
        Check(ModelDb.GetByIdOrNull<CardModel>(ModelId.Deserialize(custom.Id))==null,"Stale custom registry");
        ModularRuntime.SelectProfile(id);Check(ModelDb.GetById<CardModel>(model.Id).Id==model.Id,"Reload custom ID");Wire(false);
        var bad=ModularRuntime.AllDefaults;bad.Cards.Add(bad.Cards[0]);Reject(bad,"Duplicate accepted");
        bad=ModularRuntime.AllDefaults;bad.Cards.RemoveAll(c=>c.Replaces=="CARD.SHIV");Reject(bad,"Dangling token accepted");
        bad=ModularRuntime.AllDefaults;bad.Cards.Add(custom with{Id="CARD.BETTER_CARDS_UNKNOWN"});Reject(bad,"Unknown builtin ID accepted");
        var empty=ModularRuntime.DefaultsFor("0.113");empty.Cards.RemoveAll(c=>c.Replaces is not ("CARD.JOY" or "CARD.SADNESS"));ModularRuntime.ValidateComplete(empty);Check(empty.Cards.Count==2,"Minimal covered pool");
        ModularRuntime.SelectProfile(previous);ModularRuntime.DeleteProfile(id);ModularRuntime.DeleteProfile(many);ModularRuntime.DeleteProfile(transfer.Id);
        Console.WriteLine($"PASS: {count} flexible profile checks (sparse pools, stable IDs, arbitrary count, starters, rewards, save and network round trips).");
    }
}
