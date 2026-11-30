using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;
internal sealed partial class ModularProfilesOverlay
{
    private void ReviewUnusedArt()
    {
        try{
            var configs=ModularRuntime.Profiles.Profiles.Select(p=>p.Configuration).ToList();
            if(ModularRuntime.Active!=null)configs.Add(ModularRuntime.Active.Read());
            if(GodotObject.IsInstanceValid(_editor))configs.Add(_editor!.CaptureProfileDraft());
            var used=configs.SelectMany(CardArtStore.Assets).ToHashSet();
            var files=Directory.Exists(CardArtStore.DirectoryPath)?Directory.GetFiles(CardArtStore.DirectoryPath,"*.png").Where(f=>CardArtwork.ValidAsset(Path.GetFileName(f))&&!used.Contains(Path.GetFileName(f))).ToArray():[];
            if(files.Length==0){_status.Text="没有发现闲置卡图。";return;}
            var dialog=new ConfirmationDialog{Title="整理闲置卡图",DialogText=$"发现 {files.Length} 张未被方案库、当前草稿及本局引用的闲置卡图。\n提示：旧对局存档仍可能用到它们。整理仅会将文件移至 CardArt/Unused 可恢复目录，不会永久删除。\n"+string.Join("\n",files.Take(5).Select(Path.GetFileName)),OkButtonText="移至可恢复目录",CancelButtonText="取消"};AddChild(dialog);
            dialog.Canceled+=dialog.QueueFree;dialog.Confirmed+=()=>{
                try{var folder=Path.Combine(CardArtStore.DirectoryPath,"Unused",DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N")[..6]);Directory.CreateDirectory(folder);foreach(var file in files)File.Move(file,Path.Combine(folder,Path.GetFileName(file)),false);_status.Text="已移入："+folder+"；如需恢复，将 PNG 移回 CardArt 目录即可。";}catch(Exception ex){_status.Text="整理未完成："+ex.Message;}dialog.QueueFree();
            };dialog.PopupCenteredClamped(new Vector2I(900,430),.9f);
        }catch(Exception ex){_status.Text="整理已取消："+ex.Message;}
    }
}
