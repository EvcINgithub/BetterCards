using BetterCards.Core;
using BetterCards.Modular;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Unlocks;
static class Role114Checks
{
    internal static void Run()
    {
        var previous=ModularRuntime.Profiles.SelectedId;var count=0;
        void Check(bool value,string reason){if(!value)throw new Exception("Full roster: "+reason);count++;}
        ModularRuntime.SelectProfile("builtin-all-0114");
        Check(ModularRuntime.Cards.Count==554,"Full roster cardinality");
        ModularRuntime.ValidateComplete(ModularRuntime.Draft);
        foreach(var name in new[]{"Ironclad","Silent","Regent","Necrobinder","Defect"}){
            var cards=ModularRuntime.Pool(name).AllCards.ToArray();
            Check(cards.Length==(name=="Ironclad"?90:91),name+" pool size");
            Check(cards.All(c=>c is IModularCard),name+" original leaked");
            foreach(var constraint in new[]{CardMultiplayerConstraint.SingleplayerOnly,CardMultiplayerConstraint.MultiplayerOnly}){
                var eligible=cards.Where(c=>!(constraint==CardMultiplayerConstraint.SingleplayerOnly && c.MultiplayerConstraint==CardMultiplayerConstraint.MultiplayerOnly) && !(constraint==CardMultiplayerConstraint.MultiplayerOnly && c.MultiplayerConstraint==CardMultiplayerConstraint.SingleplayerOnly)).Select(c=>c.Id).ToHashSet();
                Check(eligible.SetEquals(ModularRuntime.Pool(name).GetUnlockedCards(UnlockState.none,constraint).Select(c=>c.Id)),name+" unlocks/constraints");
            }
        }
        foreach(var card in ModularRuntime.Cards.Where(c=>c.GetType().Name.StartsWith("BetterCardsRole_"))){
            var original=card.Original!;
            foreach(var level in new[]{0,1}){
                var native=original.ToMutable();var modular=(FoolPrototypeCard)card.ToMutable();
                if(level==1){if(native.IsUpgradable)native.UpgradeInternal(true);if(modular.IsUpgradable)modular.UpgradeInternal(true);}
                Check(native.EnergyCost.GetWithModifiers(CostModifiers.None)==modular.EnergyCost.GetWithModifiers(CostModifiers.None),"energy "+card.Id);
                Check(native.CurrentStarCost==modular.CurrentStarCost && native.HasStarCostX==modular.HasStarCostX,"stars "+card.Id);
                Check(native.Type==modular.Type && native.Rarity==modular.Rarity,"metadata "+card.Id);
                Check(native.GainsBlock==modular.GainsBlock && native.OrbEvokeType==modular.OrbEvokeType,"block/orb metadata "+card.Id);
                Check(native.TargetType==modular.TargetType,"target "+card.Id+" native="+native.TargetType+" modular="+modular.TargetType+" effects="+string.Join(",",modular.Definition.Effects.Select(e=>e.Target)));
                Check(native.Tags.ToHashSet().SetEquals(modular.Tags) && native.Keywords.ToHashSet().SetEquals(modular.Keywords),"tags/keywords "+card.Id);
                Check(native.MultiplayerConstraint==modular.MultiplayerConstraint && native.CanBeGeneratedInCombat==modular.CanBeGeneratedInCombat,"generation "+card.Id);
                foreach(var effect in modular.Definition.Effects)foreach(var value in effect.Numbers){Check(modular.DynamicVars[effect.InstanceId+"_"+value.Key].BaseValue==value.Value.At(level),"parameter "+card.Id+" "+value.Key);}
            }
        }
        var characterTypes=new[]{typeof(Ironclad),typeof(Silent),typeof(Regent),typeof(Necrobinder),typeof(Defect)};
        foreach(var t in characterTypes)Check(ModelDb.GetById<CharacterModel>(ModelDb.GetId(t)).StartingDeck.All(c=>c is IModularCard),"starting deck "+t.Name);
        ModularRuntime.Start("FullRosterFrozen");var snapshot=ModularRuntime.Active!.Save();ModularRuntime.End();
        ModularRuntime.SelectProfile("builtin-fool-0114");
        Check(ModularRuntime.Pool("Ironclad").AllCards.All(c=>c is not IModularCard),"partial replacement did not restore native pools");
        try{ModularRuntime.Restore(snapshot);throw new Exception("Mismatched scope accepted");}catch(InvalidDataException){}catch(InvalidOperationException){}
        ModularRuntime.SelectProfile("builtin-all-0114");ModularRuntime.Restore(snapshot);Check(ModularRuntime.Active!.Read().Cards.Count==554,"snapshot roster");ModularRuntime.End();
        var modifiers=new List<ModifierModel>();ShareHostConfigurationPatch.Prefix("full-wire",ref modifiers,false);
        var fingerprint=ModularRuntime.Active!.Fingerprint;
        var message=new MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby.LobbyBeginRunMessage{playersInLobby=[],seed="full-wire",act1="OVERGROWTH",modifiers=modifiers.Select(m=>m.ToSerializable()).ToList()};
        var writer=new MegaCrit.Sts2.Core.Multiplayer.Serialization.PacketWriter{WarnOnGrow=false};message.Serialize(writer);
        var reader=new MegaCrit.Sts2.Core.Multiplayer.Serialization.PacketReader();reader.Reset(writer.Buffer);var received=new MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby.LobbyBeginRunMessage();received.Deserialize(reader);
        Check(reader.BitPosition==writer.BitPosition,"full configuration packet truncated");ModularRuntime.End();
        var remote=received.modifiers!.Select(ModifierModel.FromSerializable).ToList();ReceiveHostConfigurationPatch.Prefix(received.seed!,ref remote);
        Check(remote.Count==0&&ModularRuntime.Active!.Fingerprint==fingerprint&&ModularRuntime.Active.Read().Cards.Count==554,"full configuration wire restore");ModularRuntime.End();
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"all-0.114-default.json"),ConfigurationJson.Write(ModularRuntime.AllDefaults));
        ModularRuntime.SelectProfile(previous);
        Console.WriteLine($"PASS: {count} full-roster metadata, unlock, pool, configuration and snapshot assertions; native lobby packet {writer.BytePosition} bytes.");
    }
}
