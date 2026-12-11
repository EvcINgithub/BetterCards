using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;

static class HostLoadSmoke
{
 public class ClientTransport:System.Reflection.DispatchProxy
 {
  protected override object? Invoke(System.Reflection.MethodInfo? method,object?[]? args)=>method!.Name switch{
   "get_Type"=>NetGameType.Client,"get_NetId"=>1UL,
   _=>method.ReturnType==typeof(void)?null:method.ReturnType.IsValueType?Activator.CreateInstance(method.ReturnType):null};
 }
 static INetGameService Client()=>System.Reflection.DispatchProxy.Create<INetGameService,ClientTransport>();
 sealed class Listener:ILoadRunLobbyListener
 {
  public void PlayerConnected(LoadRunLobbyPlayer player){}
  public void RemotePlayerDisconnected(ulong id){}
  public Task<bool> ShouldAllowRunToBegin()=>Task.FromResult(true);
  public void BeginRun(){}
  public void PlayerReadyChanged(ulong id){}
  public void LocalPlayerDisconnected(NetErrorInfo info){}
 }
 internal static Task Run()
 {
  int n=0;
  void Check(bool ok,string why){if(!ok)throw new Exception("Host load: "+why);n++;}
  void Refused(Action action,string why){bool failed=false;try{action();}catch{failed=true;}Check(failed,why);}
  SerializableRun Copy(SerializableRun save)=>System.Text.Json.JsonSerializer.Deserialize(JsonSerializationUtility.ToJson(save),JsonSerializationUtility.GetTypeInfo<SerializableRun>())!;
  foreach(var hostId in new[]{"builtin-fool-0113","builtin-all-complete-0099","builtin-history-100","builtin-history-109","builtin-history-111","builtin-history-113","builtin-history-114","builtin-history-115"}){
   ModularRuntime.SelectProfile(hostId);var count=ModularRuntime.Cards.Count;
   SerializableRun save;
   using(var b=new RoleMechanismSmoke.Battle("host-load-"+hostId)){
    var custom=ModularRuntime.Cards.FirstOrDefault(c=>CustomCards.IsCustom(c.Id.ToString()));
    if(custom!=null)b.Player.Deck.AddInternal(b.State.CreateCard(custom,b.Player),silent:true);
    foreach(var act in b.Player.RunState.Acts)act.GenerateRooms((RunState)b.Player.RunState);
    save=RunManager.Instance.ToSave(null);
   }
   ModularRuntime.SelectProfile("builtin-all-0114");
   var disk=System.IO.File.ReadAllText(ModularRuntime.ProfilesPath);
   var draft=ConfigurationJson.Write(ModularRuntime.Draft);
   void LocalUnchanged(){Check(ModularRuntime.Profiles.SelectedId=="builtin-all-0114"&&ConfigurationJson.Write(ModularRuntime.Draft)==draft,"Local selection/draft overwritten");Check(System.IO.File.ReadAllText(ModularRuntime.ProfilesPath)==disk,"Profile library modified");}
   Check(ModularRuntime.SaveBlockReason(save)!=null,"Offline mismatch guard disabled");
   Refused(()=>RunState.FromSerializable(Copy(save)),"Local restore allowed before host lobby");
   var message=new ClientLoadJoinResponseMessage{serializableRun=Copy(save),playersAlreadyConnected=[]};
   var writer=new PacketWriter{WarnOnGrow=false};message.Serialize(writer);var reader=new PacketReader();reader.Reset(writer.Buffer);
   var received=new ClientLoadJoinResponseMessage();received.Deserialize(reader);Check(reader.BitPosition==writer.BitPosition,"Native saved-lobby packet round trip");
   Refused(()=>new LoadRunLobby(new NetClientGameService(default),new Listener(),Copy(save)),"Disconnected transport unexpectedly initialized");
   Check(ModularRuntime.Active==null&&ModularRuntime.Cards.Count==554,"Constructor failure did not roll back snapshot");
   LoadRunLobby Join(SerializableRun value)=>new(Client(),new Listener(),value);
   var lobby=new LoadRunLobby(Client(),new Listener(),received);
   Check(ModularRuntime.Active!=null&&ModularRuntime.Cards.Count==count,"Client did not adopt host snapshot");LocalUnchanged();
   Check(ModularRuntime.LoadedLobbyBlockReason(lobby)==null,"Valid host lobby blocked");
   var run=RunState.FromSerializable(lobby.Run);Check(run.Players.Count>0,"Native full run restore failed");
   if(hostId is "builtin-all-complete-0099" or "builtin-history-100" or "builtin-history-109")Check(run.Players.First().Deck.Cards.Any(c=>CustomCards.IsCustom(c.Id.ToString())),"Host custom card absent from client restored deck");
   Refused(()=>Join(Copy(save)),"Active run overwritten by second lobby");
   lobby.CleanUp(false);Check(ModularRuntime.Active!=null&&ModularRuntime.Cards.Count==count,"Game transfer lost host snapshot");
   ModularRuntime.End();Check(ModularRuntime.Active==null&&ModularRuntime.Cards.Count==554,"Run exit did not restore local cards");LocalUnchanged();
   Refused(()=>RunState.FromSerializable(Copy(save)),"Temporary authority leaked into local restore");
   lobby=Join(Copy(save));lobby.CleanUp(true);Check(ModularRuntime.Active==null&&ModularRuntime.Cards.Count==554,"Cancelled lobby kept host profile");LocalUnchanged();
   lobby=Join(Copy(save));AccessTools.Method(typeof(LoadRunLobby),"OnDisconnected").Invoke(lobby,[new NetErrorInfo(NetError.Quit,false)]);
   Check(ModularRuntime.Active==null&&ModularRuntime.Cards.Count==554,"Disconnected lobby kept host profile");lobby.CleanUp(false);
   var missing=Copy(save);missing.Modifiers.Clear();Refused(()=>Join(missing),"Missing snapshot accepted");Check(ModularRuntime.Active==null,"Rejected join changed active state");
   var envelope=ConfigurationJson.Read<RunConfigurationEnvelope>(SnapshotCodec.Decode(ModularRuntime.SnapshotPayload(save)));
   foreach(var changed in new[]{envelope with{Sha256="corrupt"},envelope with{RuntimeVersion="0.113.0"},envelope with{RunId="another-run"}}){
    var invalid=Copy(save);invalid.Modifiers.Single(m=>m.Id?.ToString()==ModularRuntime.SnapshotId).Props!.strings=[new("Payload",SnapshotCodec.Encode(ConfigurationJson.Write(changed)))];
    Refused(()=>Join(invalid),"Invalid host snapshot accepted");Check(ModularRuntime.Active==null,"Invalid snapshot changed active state");
   }
   lobby=Join(Copy(save));lobby.Run.Modifiers.Clear();Check(ModularRuntime.LoadedLobbyBlockReason(lobby)!=null,"Changed snapshot passed pre-fade check");lobby.CleanUp(true);
   LocalUnchanged();
  }
  GD.Print($"PASS: {n} host-load checks for native lobby packets, cross-profile restore, cleanup and local profile isolation.");
  return Task.CompletedTask;
 }
}
