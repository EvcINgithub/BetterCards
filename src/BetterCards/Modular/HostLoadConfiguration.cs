using BetterCards.Core;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Saves;

namespace BetterCards.Modular;

internal sealed record HostLoadSession(string RunId,string Fingerprint)
{
    internal LoadRunLobby? Lobby {get;set;}
}

internal static partial class ModularRuntime
{
    private static HostLoadSession? _hostLoadSession;

    // Only the client-side native loaded-lobby entry can establish this exception.
    // Matching a local save or selecting a profile never grants host authority.
    internal static HostLoadSession PrepareHostLoad(SerializableRun save)
    {
        if(Active!=null)throw new InvalidOperationException("已有进行中的对局，不能用联机读档替换本局配置。");
        var restored=ReadSnapshot(SnapshotPayload(save),save.SerializableRng.Seed);
        var session=new HostLoadSession(restored.RunId,restored.Fingerprint);
        try{
            Activate(restored.Read());
            Active=restored;_hostLoadSession=session;
            return session;
        }catch{End();throw;}
    }

    private static bool MatchesHostLoad(RunConfiguration restored)=>_hostLoadSession is {} session &&
        Active is {} active && session.Lobby!=null &&
        session.RunId==restored.RunId && session.Fingerprint==restored.Fingerprint &&
        active.RunId==session.RunId && active.Fingerprint==session.Fingerprint;

    internal static void ReleaseHostLoad(HostLoadSession? session)
    {
        if(session!=null && ReferenceEquals(_hostLoadSession,session))End();
    }
    internal static void ReleaseHostLoad(LoadRunLobby lobby)
    {
        if(ReferenceEquals(_hostLoadSession?.Lobby,lobby))End();
    }
    internal static string? LoadedLobbyBlockReason(LoadRunLobby lobby)
    {
        if(lobby.NetService.Type!=NetGameType.Client)return SaveBlockReason(lobby.Run);
        try{
            var restored=ReadSnapshot(SnapshotPayload(lobby.Run),lobby.Run.SerializableRng.Seed);
            if(!ReferenceEquals(_hostLoadSession?.Lobby,lobby) || !MatchesHostLoad(restored))
                return "房主存档配置与本次接收的快照不一致，请退出房间后重新加入。";
            return null;
        }catch(Exception ex){return ex.Message;}
    }
}

[HarmonyPatch(typeof(LoadRunLobby),MethodType.Constructor,typeof(INetGameService),typeof(ILoadRunLobbyListener),typeof(SerializableRun))]
internal static class ReceiveLoadedHostConfigurationPatch
{
    [HarmonyPrefix] private static void Prefix(INetGameService netService,SerializableRun runSave,out HostLoadSession? __state)
    {
        __state=null;
        if(ModularRuntime.Ready && netService.Type==NetGameType.Client)__state=ModularRuntime.PrepareHostLoad(runSave);
    }
    [HarmonyPostfix] private static void Postfix(LoadRunLobby __instance,HostLoadSession? __state)
    {if(__state!=null)__state.Lobby=__instance;}
    [HarmonyFinalizer] private static void Finally(Exception? __exception,HostLoadSession? __state)
    {if(__exception!=null)ModularRuntime.ReleaseHostLoad(__state);}
}

[HarmonyPatch(typeof(LoadRunLobby),nameof(LoadRunLobby.CleanUp))]
internal static class ReleaseLoadedHostConfigurationPatch
{
    [HarmonyFinalizer] private static void Finally(LoadRunLobby __instance,bool disconnectSession)
    {if(disconnectSession)ModularRuntime.ReleaseHostLoad(__instance);}
}
[HarmonyPatch(typeof(LoadRunLobby),"OnDisconnected")]
internal static class ReleaseDisconnectedHostConfigurationPatch
{
    [HarmonyPrefix] private static void Prefix(LoadRunLobby __instance)=>ModularRuntime.ReleaseHostLoad(__instance);
}
[HarmonyPatch(typeof(NMultiplayerLoadGameScreen),nameof(NMultiplayerLoadGameScreen.InitializeAsClient))]
internal static class ReleaseFailedLoadedLobbyScreenPatch
{
    [HarmonyFinalizer] private static void Finally(Exception? __exception,LoadRunLobby? ____runLobby)
    {if(__exception!=null && ____runLobby!=null)ModularRuntime.ReleaseHostLoad(____runLobby);}
}

// Validate before the native asynchronous method can fade the screen out.
[HarmonyPatch(typeof(NMultiplayerLoadGameScreen),"StartRun")]
internal static class ValidateLoadedLobbyBeforeFadePatch
{
    [HarmonyPrefix] private static bool Prefix(NMultiplayerLoadGameScreen __instance,LoadRunLobby ____runLobby,NBackButton ____backButton,ref Task __result)
    {
        if(!ModularRuntime.Ready)return true;
        var reason=ModularRuntime.LoadedLobbyBlockReason(____runLobby);
        if(reason==null)return true;
        ____backButton.Enable();
        var dialog=new AcceptDialog{Title="BetterCards · 无法载入",DialogText=reason,OkButtonText="知道了"};
        __instance.AddChild(dialog);dialog.Confirmed+=()=>dialog.QueueFree();dialog.Canceled+=()=>dialog.QueueFree();dialog.PopupCentered();
        __result=Task.CompletedTask;return false;
    }
}
