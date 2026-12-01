using BetterCards.Core;
using MegaCrit.Sts2.Core.Saves;

namespace BetterCards.Modular;

internal static partial class ModularRuntime
{
    private static ConfigurationProfiles _profiles=null!;
    internal static string ProfilesPath=>ConfigPathOverride!=null?ConfigPath+".profiles.json":Path.Combine(WorkshopStorage.DirectoryPath,"Profiles","profiles.json");
    internal static string[] ImportLibrary(ConfigurationLibrary library)=>_profiles.ImportLibrary(library);
    internal static ConfigurationLibrary Profiles=>_profiles.Read();
    internal static string SelectedProfileName=>_profiles.Selected.Name;
    internal static string CreateProfile(string name,CardConfiguration config,string description="")=>_profiles.Create(name,CardDependencies.PinSpecials(config),description);
    internal static string ExportProfile(string id,CardConfiguration? draft=null,string? name=null,string? description=null)=>_profiles.Export(id,CardDependencies.PinSpecials(draft??Profiles.Profiles.Single(p=>p.Id==id).Configuration),name,description);
    internal static ConfigurationProfile ImportProfile(string json,string legacyName)
    {var id=_profiles.Import(json,legacyName);return _profiles.Read().Profiles.Single(p=>p.Id==id);}
    internal static void UpdateProfileDetails(string id,string name,string description)=>_profiles.UpdateDetails(id,name,description);
    internal static void RenameProfile(string id,string name)=>_profiles.Rename(id,name);
    internal static void DeleteProfile(string id)=>_profiles.Delete(id);
    internal static void SelectProfile(string id)
    {
        if(Active!=null)throw new InvalidOperationException("当前局配置已锁定，请先保存并返回主菜单，再切换方案。");
        _profiles.Select(id);_draft=_profiles.Selected.Configuration;Activate(_draft);
    }
    private static string Fingerprint(CardConfiguration config)=>RunConfiguration.GameplayFingerprint(config);
    private static RunConfiguration ReadSnapshot(string payload,string? expectedRunId=null)
    {
        payload=SnapshotCodec.Decode(payload);
        var envelope=ConfigurationJson.Read<RunConfigurationEnvelope>(payload);
        var restored=RunConfiguration.Restore(payload,expectedRunId??envelope.RunId,true,FoolPrototypeCatalog.Modules.Registry);
        ValidateComplete(restored.Read());return restored;
    }
    private static void RequireMatchingProfile(RunConfiguration restored)
    {
        if(restored.Fingerprint==Fingerprint(Draft))return;
        var matches=Profiles.Profiles.Where(p=>Fingerprint(p.Configuration)==restored.Fingerprint).Select(p=>p.Name).ToArray();
        throw new InvalidDataException($"此存档与当前方案「{SelectedProfileName}」不匹配，已禁止继续。\n"+
            (matches.Length>0?"请在设置 → 模块化卡牌工坊切换到："+string.Join("、",matches):"请导入并选用开局时的配置，或另开新局。")+"\n原存档已保留。");
    }
    internal static string SnapshotPayload(SerializableRun save)
    {
        var marker=save.Modifiers.SingleOrDefault(m=>m.Id?.ToString()==SnapshotId)
            ??throw new InvalidDataException("此存档没有 BetterCards 配置快照，不能继续。原存档已保留。");
        return marker.Props?.strings?.SingleOrDefault(p=>p.name=="Payload").value
            ??throw new InvalidDataException("BetterCards 配置快照缺失。");
    }
    internal static string? SaveBlockReason(SerializableRun save)
    {
        try{RequireMatchingProfile(ReadSnapshot(SnapshotPayload(save),save.SerializableRng.Seed));return null;}
        catch(Exception ex){return ex.Message;}
    }
}
