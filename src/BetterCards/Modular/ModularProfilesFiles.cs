using Godot;
namespace BetterCards.Modular;

internal sealed partial class ModularProfilesOverlay
{
    private void ChooseProfileFile(bool importing)
    {
        var dialog=new FileDialog{Title=importing?"导入为新方案":"导出所选方案",Access=FileDialog.AccessEnum.Filesystem,
            FileMode=importing?FileDialog.FileModeEnum.OpenFile:FileDialog.FileModeEnum.SaveFile,
            Filters=["*.json ; BetterCards 配置方案"],UseNativeDialog=true,CurrentFile=importing?"":"BetterCards方案.json"};
        AddChild(dialog);dialog.Canceled+=()=>dialog.QueueFree();
        dialog.FileSelected+=path=>{
            try{if(importing)ImportProfileFile(path);else ExportProfileFile(path);}
            catch(Exception ex){_status.Text="文件操作失败："+ex.Message;}
            finally{dialog.QueueFree();}
        };
        dialog.PopupCenteredRatio(.7f);
    }
    internal void ImportProfileFile(string path)
    {
        var profile=ModularRuntime.ImportProfile(System.IO.File.ReadAllText(path),System.IO.Path.GetFileNameWithoutExtension(path));
        ShowImportedProfile(profile);
    }
    private void ShowImportedProfile(BetterCards.Core.ConfigurationProfile profile)
    {
        _entries.Add((profile.Id,profile.Name,profile.Description));FilterProfiles();
        // Keep the selection and unsaved metadata fields exactly as they were.
        _status.Text="已导入为新方案「"+profile.Name+"」。当前已加载方案不变，如需使用请选中并点击「加载此方案」。";
        var missing=CardArtStore.Missing(profile.Configuration);if(missing>0)_status.Text+=$"缺少 {missing} 张自定义卡图，请另行导入配套卡图包（缺图暂显示默认图）。";
    }
    internal void ExportProfileFile(string path)
    {
        System.IO.File.WriteAllText(path,ExportSelectedProfile());_status.Text="已导出方案规则与卡图引用（不含图片文件）。如需分享自定义卡图，请另外导出卡图包。";
    }
    private string ExportSelectedProfile()
    {
        if(_selected==null)throw new InvalidOperationException("请先选择方案。");
        var draft=_selected==ModularRuntime.Profiles.SelectedId&&GodotObject.IsInstanceValid(_editor)?_editor!.CaptureProfileDraft():null;
        return ModularRuntime.ExportProfile(_selected,draft,_name.Text,_description.Text);
    }
}
