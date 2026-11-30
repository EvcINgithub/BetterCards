using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Unlocks;

internal static class LocalMultiplayerArtSmoke
{
    private sealed class Listener:ILoadRunLobbyListener
    {
        public void PlayerConnected(LoadRunLobbyPlayer p){} public void RemotePlayerDisconnected(ulong id){}
        public Task<bool> ShouldAllowRunToBegin()=>Task.FromResult(true); public void BeginRun(){}
        public void PlayerReadyChanged(ulong id){} public void LocalPlayerDisconnected(NetErrorInfo info){}
    }
    internal static async Task Run()
    {
        int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Local multiplayer art: "+why);checks++;}
        var root=ProjectSettings.GlobalizePath("user://local-multiplayer-art/"+Guid.NewGuid().ToString("N"));
        var originalMod=WorkshopStorage.DirectoryOverride;var originalProfile=ModularRuntime.Profiles.SelectedId;
        WorkshopStorage.DirectoryOverride=System.IO.Path.Combine(root,"host","BetterCards");
        using var red=Image.CreateEmpty(128,80,false,Image.Format.Rgba8);red.Fill(Colors.Red);var hostAsset=CardArtStore.Save(red);var hostBytes=System.IO.File.ReadAllBytes(CardArtStore.FilePath(hostAsset));
        using var blue=Image.CreateEmpty(64,64,false,Image.Format.Rgba8);blue.Fill(Colors.Blue);var clientAsset=CardArtStore.Save(blue);
        var host=ModularRuntime.AllDefaults;var strike=host.Cards.Single(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");
        var damage=new EffectDefinition{InstanceId="hostdamage",Template="Damage",Target=EffectTarget.SelectedEnemy,Timing=EffectTiming.OnPlay,Numbers=new(){["amount"]=new(37),["hits"]=new(1)}};
        host.Cards[host.Cards.IndexOf(strike)]=strike with{Artwork=new(Asset:hostAsset),Effects=[damage]};
        var custom=CustomCards.New("Ironclad") with{Name="房主独立牌",Artwork=new(Asset:hostAsset),Effects=[damage]};host.Cards.Add(custom);
        var defend=host.Cards.Single(c=>c.Replaces=="CARD.DEFEND_IRONCLAD");host.Cards[host.Cards.IndexOf(defend)]=defend with{Artwork=new(NativeCard:"CARD.STRIKE_IRONCLAD")};
        var client=ModularRuntime.AllDefaults;var localStrike=client.Cards.Single(c=>c.Id==strike.Id);client.Cards[client.Cards.IndexOf(localStrike)]=localStrike with{Artwork=new(Asset:clientAsset)};
        var hostId=ModularRuntime.CreateProfile("联机房主卡图测试",host);var clientId=ModularRuntime.CreateProfile("联机本地方案测试",client);
        foreach(var mode in new[]{GameMode.Standard,GameMode.Blitz}){
            WorkshopStorage.DirectoryOverride=System.IO.Path.Combine(root,"host","BetterCards");ModularRuntime.SelectProfile(hostId);
            string seed="local-art-"+mode;List<ModifierModel> mods=[];ShareHostConfigurationPatch.Prefix(seed,ref mods,false);
            var payload=mods.OfType<BetterCardsFool_113_RunSnapshot>().Single().Payload;var fingerprint=ModularRuntime.Active!.Fingerprint;
            var text=SnapshotCodec.Decode(payload);
            Check(text.Contains(hostAsset)&&!text.Contains(Convert.ToBase64String(hostBytes)),"Snapshot carries artwork ID but no image bytes "+mode);
            var begin=new LobbyBeginRunMessage{seed=seed,act1="OVERGROWTH",playersInLobby=[],modifiers=mods.Select(m=>m.ToSerializable()).ToList()};
            var writer=new PacketWriter{WarnOnGrow=false};begin.Serialize(writer);var reader=new PacketReader();reader.Reset(writer.Buffer);var received=new LobbyBeginRunMessage();received.Deserialize(reader);
            Check(reader.BitPosition==writer.BitPosition,"Native start packet roundtrip "+mode);
            SerializableRun save;
            using(var battle=new RoleMechanismSmoke.Battle(seed,"Ironclad",mode)){
                var run=(RunState)battle.Player.RunState;run.AddPlayerDebug(Player.CreateForNewRun<Silent>(UnlockState.none,2),-1);
                battle.Player.Deck.AddInternal(battle.State.CreateCard(ModelDb.GetById<CardModel>(ModelId.Deserialize(custom.Id)),battle.Player),silent:true);
                foreach(var act in run.Acts)act.GenerateRooms(run);
                save=RunManager.Instance.ToSave(null);
            }
            ModularRuntime.SelectProfile(clientId);WorkshopStorage.DirectoryOverride=System.IO.Path.Combine(root,"start-client",mode.ToString(),"BetterCards");
            Check(!System.IO.Directory.Exists(CardArtStore.DirectoryPath),"Client joins with no artwork folder "+mode);
            var library=System.IO.File.ReadAllText(ModularRuntime.ProfilesPath);var localDraft=ConfigurationJson.Write(ModularRuntime.Draft);
            var receivedMods=received.modifiers!.Select(ModifierModel.FromSerializable).ToList();ReceiveHostConfigurationPatch.Prefix(received.seed!,ref receivedMods);
            Check(ModularRuntime.Active!.Fingerprint==fingerprint&&receivedMods.Count==0,"Client adopts host rules without needing images "+mode);
            Check(ModularRuntime.ExportActiveSnapshot()==payload&&!System.IO.Directory.Exists(CardArtStore.DirectoryPath),"Config sync never reads/packages/downloads images "+mode);
            void Portraits(bool present){
                var card=(FoolPrototypeCard)ModelDb.GetById<CardModel>(ModelId.Deserialize(strike.Id));
                var extra=(FoolPrototypeCard)ModelDb.GetById<CardModel>(ModelId.Deserialize(custom.Id));
                Check(card.Definition.Artwork?.Asset==hostAsset&&card.Definition.Effects[0].Numbers["amount"].Base==37,"Host definition wins over local rules/art");
                if(present)Check(card.Portrait==CardArtStore.Texture(hostAsset)&&card.BigPortrait==card.Portrait&&extra.Portrait==card.Portrait,"Matching local artwork renders normally and enlarged");
                else{
                    Check(card.Portrait==ResourceLoader.Load<Texture2D>(card.PortraitPath)&&card.BigPortrait==card.Portrait,"Missing/broken art uses native image in hand and inspect");
                    Check(extra.Portrait==ResourceLoader.Load<Texture2D>(CardModel.MissingPortraitPath)&&extra.BigPortrait==extra.Portrait,"New independent card falls back to placeholder");
                }
                var reused=ModelDb.GetById<CardModel>(ModelId.Deserialize(defend.Id));Check(reused.Portrait==ResourceLoader.Load<Texture2D>(reused.PortraitPath)&&reused.BigPortrait!=null,"Native artwork reuse requires no downloaded file");
            }
            Portraits(false);
            using(var battle=new RoleMechanismSmoke.Battle(seed,"Ironclad",mode)){int hp=battle.Enemy.CurrentHp;await battle.Play("StrikeIronclad");Check(hp-battle.Enemy.CurrentHp==37,"Host damage resolves without image files "+mode);}
            Check(ModularRuntime.Profiles.SelectedId==clientId&&ConfigurationJson.Write(ModularRuntime.Draft)==localDraft&&System.IO.File.ReadAllText(ModularRuntime.ProfilesPath)==library,"Leaving new run restores local selection and never writes host profile");
            foreach(var availability in new[]{"missing","corrupt","present"}){
                WorkshopStorage.DirectoryOverride=System.IO.Path.Combine(root,"loaded-client",mode.ToString(),availability,"BetterCards");
                CardArtStore.Save(blue); // Local same-card image must never override the host's reference.
                if(availability=="corrupt")System.IO.File.WriteAllText(CardArtStore.FilePath(hostAsset),"broken local PNG");
                if(availability=="present")System.IO.File.WriteAllBytes(CardArtStore.FilePath(hostAsset),hostBytes);
                var beforeFiles=System.IO.Directory.GetFiles(CardArtStore.DirectoryPath).Order().ToArray();
                var response=new ClientLoadJoinResponseMessage{serializableRun=save,playersAlreadyConnected=[]};writer=new PacketWriter{WarnOnGrow=false};response.Serialize(writer);reader=new PacketReader();reader.Reset(writer.Buffer);var loadedMessage=new ClientLoadJoinResponseMessage();loadedMessage.Deserialize(reader);
                Check(reader.BitPosition==writer.BitPosition,"Native saved-lobby packet roundtrip "+mode+availability);
                Check(ModularRuntime.SaveBlockReason(save)!=null,"Offline mismatch remains guarded");
                var transport=System.Reflection.DispatchProxy.Create<INetGameService,HostLoadSmoke.ClientTransport>();
                var lobby=new LoadRunLobby(transport,new Listener(),loadedMessage);
                Check(ModularRuntime.Active!.Fingerprint==fingerprint&&ModularRuntime.LoadedLobbyBlockReason(lobby)==null,"Loaded host lobby accepts local art state "+mode+availability);
                var restored=RunState.FromSerializable(lobby.Run);
                Check(restored.Players.Count==2&&restored.GameMode==mode&&restored.Players[0].Deck.Cards.Any(c=>c.Id.ToString()==custom.Id),"Full run restores host custom card and game mode");
                Portraits(availability=="present");
                if(availability=="present"){
                    System.IO.File.WriteAllText(CardArtStore.FilePath(hostAsset),"corrupted after cache");Portraits(false);
                    System.IO.File.WriteAllBytes(CardArtStore.FilePath(hostAsset),hostBytes);Portraits(true);
                    Check(ModularRuntime.Active.Fingerprint==fingerprint,"Local image changes cannot alter run configuration");
                }
                Check(beforeFiles.SequenceEqual(System.IO.Directory.GetFiles(CardArtStore.DirectoryPath).Order()),"Load does not download or create artwork files");
                lobby.CleanUp(true);
                Check(ModularRuntime.Active==null&&ModularRuntime.Profiles.SelectedId==clientId&&ConfigurationJson.Write(ModularRuntime.Draft)==localDraft&&System.IO.File.ReadAllText(ModularRuntime.ProfilesPath)==library,"Loaded lobby cleanup restores untouched local configuration");
            }
        }
        WorkshopStorage.DirectoryOverride=originalMod;ModularRuntime.SelectProfile(originalProfile);ModularRuntime.DeleteProfile(hostId);ModularRuntime.DeleteProfile(clientId);
        GD.Print($"PASS: {checks} local multiplayer artwork checks (native start/load packets, standard/Blitz saves, missing/corrupt/present art, fallback portraits, gameplay and local profile isolation).");
    }
}
