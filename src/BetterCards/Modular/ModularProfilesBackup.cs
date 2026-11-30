using Godot;
namespace BetterCards.Modular;

internal sealed partial class ModularProfilesOverlay
{
    private void BackupFile(bool import,bool old=false)
    {
        if(!SaveDetails())return;
        BetterCards.Core.CardConfiguration? draft=null;
        if(!import&&GodotObject.IsInstanceValid(_editor)){
            try{draft=_editor!.CaptureProfileDraft();}catch(Exception ex){_status.Text="当前工坊草稿存在错误，已取消备份："+ex.Message;return;}
        }
        var file=new FileDialog{Title=old?"选择旧目录中的 profiles.json":import?"导入全库备份":"导出全库备份（方案与卡图，不含对局存档）",Access=FileDialog.AccessEnum.Filesystem,FileMode=import?FileDialog.FileModeEnum.OpenFile:FileDialog.FileModeEnum.SaveFile,Filters=old?["*.json ; 旧方案库"]:["*.zip ; BetterCards 全库备份"],CurrentFile=import?"":"BetterCards-backup.zip",UseNativeDialog=true};
        AddChild(file);file.Canceled+=file.QueueFree;file.FileSelected+=path=>{
            file.QueueFree();try{
                if(!import){LibraryBackup.Export(path.EndsWith(".zip",StringComparison.OrdinalIgnoreCase)?path:path+".zip",draft);_status.Text="全库备份已导出（含全部方案、本地卡图库与当前有效草稿，不含对局存档）；原方案保持不变。";return;}
                var contents=old?LibraryBackup.ReadOldLibrary(path):LibraryBackup.ReadArchive(path);
                var confirm=new ConfirmationDialog{Title="确认合并导入",DialogText=$"预计新增 {contents.Library.Profiles.Count} 个方案、导入或复用 {contents.Images.Count} 张卡图；若有 {contents.Missing.Length} 张缺失图片将暂用默认图。\n同名方案会自动重命名，不会改动当前已加载方案、当前对局与原文件。",OkButtonText="合并为新方案",CancelButtonText="取消"};AddChild(confirm);
                confirm.Canceled+=confirm.QueueFree;confirm.Confirmed+=()=>{try{var ids=LibraryBackup.Import(contents);Refresh(ids.FirstOrDefault());_status.Text="全库备份已合并导入，请在列表中手动加载所需方案。";}catch(Exception ex){_status.Text="导入失败："+ex.Message;}confirm.QueueFree();};confirm.PopupCenteredClamped(new Vector2I(780,340),.9f);
            }catch(Exception ex){_status.Text="备份操作失败："+ex.Message;}
        };file.PopupCenteredRatio(.8f);
    }
}
