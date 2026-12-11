using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Saves;

namespace BetterCards.Modular;

internal sealed partial class ModularEditorOverlay
{
    internal void RefreshScope(){_scope.Text=$"当前已加载：{ModularRuntime.SelectedProfileName} · 游戏 {BetterCards.Core.CardConfiguration.CurrentRuntime} · {_draft.Cards.Count} 张牌 · 全部解锁"+(ModularRuntime.Active!=null?"\n对局中提示：当前编辑的是后续新局方案，保存后不会影响进行中的对局。":"");_scope.AutowrapMode=TextServer.AutowrapMode.WordSmart;_scope.AddThemeColorOverride("font_color",new Color(ModularRuntime.Active!=null?"#F2C94C":"#E1D3AC"));}
    internal BetterCards.Core.CardConfiguration CaptureProfileDraft()
    {
        if(!Capture())throw new InvalidDataException(_status.Text);
        ModularRuntime.ValidateComplete(_draft);return _draft;
    }
    internal void ReloadProfile()
    {
        _selected=null;_deleted.Clear();_listFeedback.Hide();_operationMessage.Text="";_operationMessage.TooltipText="";_cardIndex.Clear();_moduleQuery="";SetTypeFilter("Any");_search.Text="";_poolFilter.Select(0);_draft=ModularRuntime.Draft;RefreshScope();RefreshCards();
        if(_visible.Count>0){_cards.Select(0);Select(0);}else Render();MarkSaved();
    }
}

internal static class ProfileMismatchDialog
{
    internal static bool Allow(Control parent,SerializableRun? save)
    {
        if(save==null)return true;
        var reason=ModularRuntime.SaveBlockReason(save);if(reason==null)return true;
        var dialog=new AcceptDialog{Title="BetterCards · 配置不匹配",DialogText=reason,OkButtonText="知道了"};
        parent.AddChild(dialog);dialog.Confirmed+=()=>dialog.QueueFree();dialog.Canceled+=()=>dialog.QueueFree();dialog.PopupCentered();return false;
    }
}
[HarmonyPatch(typeof(NMainMenu),"OnContinueButtonPressed")]
internal static class CheckContinueProfilePatch
{
    [HarmonyPrefix]private static bool Prefix(NMainMenu __instance,ReadSaveResult<SerializableRun>? ____readRunSaveResult)
        =>ProfileMismatchDialog.Allow(__instance,____readRunSaveResult?.SaveData);
}
[HarmonyPatch(typeof(NMultiplayerSubmenu),"StartLoad")]
internal static class CheckMultiplayerContinueProfilePatch
{
    [HarmonyPrefix]private static bool Prefix(NMultiplayerSubmenu __instance)
        =>ProfileMismatchDialog.Allow(__instance,((MegaCrit.Sts2.Core.Saves.Managers.RunSaveManager)AccessTools.Field(typeof(SaveManager),"_runSaveManager").GetValue(SaveManager.Instance)!).LoadMultiplayerRunSave().SaveData);
}
