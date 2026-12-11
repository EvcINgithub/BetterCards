namespace BetterCards.Core;

public sealed record ConfigurationProfile(string Id, string Name, CardConfiguration Configuration)
{ public string Description {get;init;}=""; }
public sealed record ConfigurationLibrary(int Version, string SelectedId, List<ConfigurationProfile> Profiles);

/// <summary>One atomic file owns both the selected profile and all named configurations.</summary>
public sealed partial class ConfigurationProfiles
{
    private readonly string _path;
    private readonly Action<CardConfiguration> _validate;
    private readonly Action<CardConfiguration> _validateStored;
    private ConfigurationLibrary _library;
    private static T Clone<T>(T value) => ConfigurationJson.Read<T>(ConfigurationJson.Write(value));
    public ConfigurationLibrary Read() => Clone(_library);
    public string[] ImportLibrary(ConfigurationLibrary library)
    {
        Validate(library);
        foreach(var profile in library.Profiles)_validate(profile.Configuration);
        var next=Read();var imported=new List<string>();
        foreach(var profile in library.Profiles){
            var stem=Name(profile.Name);var name=stem;var suffix=2;
            while(next.Profiles.Any(p=>p.Name.Equals(name,StringComparison.OrdinalIgnoreCase))){var tail=" ("+suffix+++")";name=TrimName(stem,40-tail.Length)+tail;}
            var id=Guid.NewGuid().ToString("N");imported.Add(id);
            next.Profiles.Add(Clone(profile with{Id=id,Name=name}));
        }
        Commit(next);return imported.ToArray();
    }
    public ConfigurationProfile Selected => Clone(_library.Profiles.Single(p => p.Id == _library.SelectedId));
    public ConfigurationProfiles(string path, CardConfiguration initial, Action<CardConfiguration> validate, Action<CardConfiguration>? validateStored = null)
    {
        _path=path;_validate=validate;_validateStored=validateStored??validate;
        _library=File.Exists(path)?ConfigurationJson.Read<ConfigurationLibrary>(File.ReadAllText(path)):
            initial.RuleVersion=="0.115" ? new(1,"builtin-history-115",[new("builtin-history-115","0.115 全卡方案",Clone(initial))]) :
            new(1,initial.RuleVersion=="0.114"?"builtin-fool-0114":"default",[new(initial.RuleVersion=="0.114"?"builtin-fool-0114":"default",initial.RuleVersion=="0.114"?"0.114 原版":"默认方案",Clone(initial))]);
        Validate(_library);
        if(!File.Exists(path))Commit(_library);
    }
    private static string Name(string name)
    {
        name=name.Trim();
        if(name.Length is <1 or >40 || name.Any(char.IsControl))throw new InvalidDataException("方案名称需为 1–40 个字符，不能含换行。");
        return name;
    }
    private void Validate(ConfigurationLibrary library)
    {
        if(library.Version!=1 || library.Profiles.Count==0 || library.Profiles.Select(p=>p.Id).Distinct().Count()!=library.Profiles.Count ||
            !library.Profiles.Any(p=>p.Id==library.SelectedId))throw new InvalidDataException("配置方案库结构无效。");
        if(library.Profiles.Select(p=>Name(p.Name)).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=library.Profiles.Count)
            throw new InvalidDataException("方案名称不能重复。");
        foreach(var profile in library.Profiles){if(string.IsNullOrWhiteSpace(profile.Id))throw new InvalidDataException("方案身份缺失。");if(profile.Description is null || profile.Description.Length>8000)throw new InvalidDataException("方案描述最多为 8000 个字符。");_validateStored(profile.Configuration);}
    }
    private void Commit(ConfigurationLibrary next)
    {
        Validate(next);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
        var temporary=_path+".tmp";
        File.WriteAllText(temporary,ConfigurationJson.Write(next));File.Move(temporary,_path,true);
        _library=Clone(next);
    }
    public void Save(CardConfiguration configuration)
    {
        _validate(configuration);
        var next=Read();var index=next.Profiles.FindIndex(p=>p.Id==next.SelectedId);
        next.Profiles[index]=next.Profiles[index] with {Configuration=Clone(configuration)};Commit(next);
    }
    public void EnsureBuiltIn(string id,string name,CardConfiguration configuration,string description="")
    {
        if(_library.Profiles.Any(p=>p.Id==id))return;
        var next=Read();var unique=name;var suffix=2;
        while(next.Profiles.Any(p=>p.Name.Equals(unique,StringComparison.OrdinalIgnoreCase)))unique=name+" ("+(suffix++)+")";
        next.Profiles.Add(new(id,unique,Clone(configuration)){Description=description});Commit(next);
    }
    public void EnsureBuiltIns(IEnumerable<ConfigurationProfile> profiles)
    {
        ConfigurationLibrary? next=null;
        foreach(var profile in profiles){
            if((next??_library).Profiles.Any(p=>p.Id==profile.Id))continue;
            next??=Read();var name=Name(profile.Name);var unique=name;var suffix=2;
            while(next.Profiles.Any(p=>p.Name.Equals(unique,StringComparison.OrdinalIgnoreCase)))unique=name+" ("+(suffix++)+")";
            next.Profiles.Add(Clone(profile with{Name=unique}));
        }
        if(next!=null)Commit(next);
    }
    public string Create(string name,CardConfiguration configuration,string description="")
    {
        _validate(configuration);
        var next=Read();var id=Guid.NewGuid().ToString("N");
        next.Profiles.Add(new(id,Name(name),Clone(configuration)){Description=description});Commit(next);return id;
    }
    public void Select(string id)
    {
        if(!_library.Profiles.Any(p=>p.Id==id))throw new InvalidDataException("方案不存在。");
        _validate(_library.Profiles.Single(p=>p.Id==id).Configuration);
        Commit(Read() with {SelectedId=id});
    }
    public void Rename(string id,string name)
    {
        var next=Read();var index=next.Profiles.FindIndex(p=>p.Id==id);
        if(index<0)throw new InvalidDataException("方案不存在。");
        next.Profiles[index]=next.Profiles[index] with {Name=Name(name)};Commit(next);
    }
    public void UpdateDetails(string id,string name,string description)
    {
        var next=Read();var index=next.Profiles.FindIndex(p=>p.Id==id);
        if(index<0)throw new InvalidDataException("方案不存在。");
        next.Profiles[index]=next.Profiles[index] with {Name=Name(name),Description=description};Commit(next);
    }
    public void Delete(string id)
    {
        if(id==_library.SelectedId)throw new InvalidOperationException("不能删除正在选用的方案；请先切换到另一方案。");
        var next=Read();if(next.Profiles.RemoveAll(p=>p.Id==id)!=1)throw new InvalidDataException("方案不存在。");Commit(next);
    }
}
