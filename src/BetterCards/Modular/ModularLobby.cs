using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
namespace BetterCards.Modular;

[HarmonyPatch(typeof(StartRunLobby),"BeginRunForAllPlayers")]
internal static class ShareHostConfigurationPatch
{
    [HarmonyPrefix]internal static void Prefix(string seed,ref List<ModifierModel> modifiers,bool ____isBeginningRun)
    {
        if(____isBeginningRun)return;
        ModularRuntime.Start(seed);
        var marker=(BetterCardsFool_113_RunSnapshot)ModelDb.GetById<ModifierModel>(ModelDb.GetId<BetterCardsFool_113_RunSnapshot>()).ToMutable();
        marker.Payload=ModularRuntime.ExportActiveSnapshot();
        modifiers=modifiers.Where(m=>m is not BetterCardsFool_113_RunSnapshot).Append(marker).ToList();
    }
}
[HarmonyPatch(typeof(StartRunLobby),"BeginRunLocally")]
internal static class ReceiveHostConfigurationPatch
{
    [HarmonyPrefix]internal static void Prefix(string seed,ref List<ModifierModel> modifiers)
    {
        var marker=modifiers.OfType<BetterCardsFool_113_RunSnapshot>().SingleOrDefault()
            ??throw new InvalidDataException("开局消息缺少 BetterCards 配置，不能开始可能发生分歧的联机战斗。");
        ModularRuntime.Restore(marker.Payload,seed,newLobby:true);
        modifiers=modifiers.Where(m=>m is not BetterCardsFool_113_RunSnapshot).ToList();
    }
}
