using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;

internal sealed partial class ModularProfilesOverlay
{
    private CardConfiguration SelectedArtConfiguration()
    {
        if(_selected==null)throw new InvalidOperationException("请先选择方案。");
        return _selected==ModularRuntime.Profiles.SelectedId&&GodotObject.IsInstanceValid(_editor)?_editor!.CaptureProfileDraft():ModularRuntime.Profiles.Profiles.Single(p=>p.Id==_selected).Configuration;
    }
    private void ChooseArtPack(bool importing)
    {
        var dialog=new FileDialog{Title=importing?"导入卡图包（仅导入图片，不改动方案）":"导出所选方案的自定义卡图包（不含规则）",Access=FileDialog.AccessEnum.Filesystem,FileMode=importing?FileDialog.FileModeEnum.OpenFile:FileDialog.FileModeEnum.SaveFile,Filters=["*.zip ; BetterCards 卡图包"],UseNativeDialog=true,CurrentFile=importing?"":"BetterCards卡图.zip"};
        AddChild(dialog);dialog.Canceled+=dialog.QueueFree;
        dialog.FileSelected+=path=>{try{if(importing)ImportArtPack(path);else ExportArtPack(path);}catch(Exception ex){_status.Text="卡图操作失败："+ex.Message;}finally{dialog.QueueFree();}};dialog.PopupCenteredRatio(.8f);
    }
    internal void ImportArtPack(string path)
    {
        int count=CardArtStore.ImportPack(path);
        _status.Text=$"已导入 {count} 张卡图至本地卡图库，所有方案规则与当前加载保持不变。";
        if(_selected!=null){int missing=CardArtStore.Missing(SelectedArtConfiguration());if(missing>0)_status.Text+=$"所选方案仍缺少 {missing} 张卡图。";}
    }
    internal void ExportArtPack(string path)
    {
        if(!path.EndsWith(".zip",StringComparison.OrdinalIgnoreCase))path+=".zip";
        var count=CardArtStore.ExportPack(SelectedArtConfiguration(),path);
        _status.Text=$"已导出 {count} 张自定义卡图。方案规则请另外导出；复用原版的卡图无需打包。";
    }
}
