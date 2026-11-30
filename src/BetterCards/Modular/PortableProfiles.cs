using BetterCards.Core;
namespace BetterCards.Modular;

internal static class PortableProfiles
{
    // A copied mod folder is authoritative. Never merge the receiving PC's old AppData library into it.
    internal static bool Migrate(string legacyConfig,string targetConfig,string targetProfiles,CardConfiguration defaults,Action<CardConfiguration> validate)
    {
        if(File.Exists(targetProfiles)||File.Exists(targetConfig))return false;
        var legacyProfiles=legacyConfig+".profiles.json";
        bool library=File.Exists(legacyProfiles);
        var source=library?legacyProfiles:legacyConfig;
        var target=library?targetProfiles:targetConfig;
        if(!File.Exists(source)||Path.GetFullPath(source).Equals(Path.GetFullPath(target),StringComparison.OrdinalIgnoreCase))return false;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(target))!);
        var temporary=target+"."+Guid.NewGuid().ToString("N")+".migration.tmp";
        try{
            File.Copy(source,temporary,false);
            // Validate the copied snapshot, then publish its exact bytes without changing IDs or selection.
            if(library)_=new ConfigurationProfiles(temporary,defaults,validate);
            else validate(ConfigurationJson.Read<CardConfiguration>(File.ReadAllText(temporary)));
            if(File.Exists(targetProfiles)||File.Exists(targetConfig))return false;
            File.Move(temporary,target,false);
            return true;
        }catch(Exception ex){throw new InvalidDataException("旧配置迁移失败，原文件已保留；未创建默认方案覆盖它。来源："+source+"。"+ex.Message,ex);}
        finally{if(File.Exists(temporary))File.Delete(temporary);}
    }
}
