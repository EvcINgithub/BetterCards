using Godot;
namespace BetterCards.Modular;

internal static class WorkshopStorage
{
    internal static string? DirectoryOverride;
    internal static string DirectoryPath=>Path.GetFullPath(DirectoryOverride??ProjectSettings.GlobalizePath("user://BetterCards"));
    internal static void OpenFolder(string path,Action<string> report)
    {
        try{
            Directory.CreateDirectory(path);
            var error=OS.ShellOpen(new Uri(Path.GetFullPath(path)+Path.DirectorySeparatorChar).AbsoluteUri);
            report(error==Error.Ok?"已打开："+path:"无法打开文件管理器，请手动访问："+path);
        }catch(Exception ex){report("打开失败："+ex.Message+"\n目录："+path);}
    }
}
