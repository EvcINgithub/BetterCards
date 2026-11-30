using System.Text.Json;

namespace BetterCards.Core;

// A portable document deliberately excludes local profile IDs and library selection.
public sealed record ConfigurationProfileDocument(string Format,int Version,string Name,string Description,CardConfiguration Configuration);

public sealed partial class ConfigurationProfiles
{
    public string Export(string id,CardConfiguration? draft=null,string? name=null,string? description=null)
    {
        var profile=_library.Profiles.SingleOrDefault(p=>p.Id==id)??throw new InvalidDataException("方案不存在。");
        var document=new ConfigurationProfileDocument("BetterCards.Profile",1,Name(name??profile.Name),description??profile.Description,Clone(draft??profile.Configuration));
        if(document.Description.Length>8000)throw new InvalidDataException("方案描述最多为 8000 个字符。");
        _validate(document.Configuration);
        return ConfigurationJson.Write(document);
    }
    public string Import(string json,string legacyName="导入方案")
    {
        ConfigurationProfileDocument document;
        try{
            using var parsed=JsonDocument.Parse(json);var root=parsed.RootElement;
            if(root.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("请选择单个配置方案文件。");
            if(root.TryGetProperty("format",out _)){
                document=ConfigurationJson.Read<ConfigurationProfileDocument>(json);
                if(document.Format!="BetterCards.Profile" || document.Version!=1)throw new InvalidDataException("不支持此方案文件格式或版本。");
                if(document.Name==null || document.Description==null || document.Configuration==null)throw new InvalidDataException("方案缺少名称、描述或卡牌规则。");
            }else if(root.TryGetProperty("schemaVersion",out _) && root.TryGetProperty("cards",out _)){
                var stem=new string(legacyName.Where(c=>!char.IsControl(c)).ToArray()).Trim();
                document=new("BetterCards.Profile",1,TrimName(stem.Length==0?"导入方案":stem,40),"",ConfigurationJson.Read<CardConfiguration>(json));
            }else throw new InvalidDataException("请选择导出的单个方案或旧版卡牌配置 JSON；方案库文件不能在这里导入。");
        }catch(JsonException ex){throw new InvalidDataException("方案文件内容无效："+ex.Message,ex);}
        var name=Name(document.Name);var unique=name;var n=2;
        while(_library.Profiles.Any(p=>p.Name.Equals(unique,StringComparison.OrdinalIgnoreCase))){var suffix="（导入 "+n++ +"）";unique=TrimName(name,40-suffix.Length)+suffix;}
        // Create validates everything before the atomic commit. Selection and existing entries stay intact.
        return Create(unique,document.Configuration,document.Description);
    }
    private static string TrimName(string name,int limit)
    {if(name.Length<=limit)return name;return name[..(char.IsHighSurrogate(name[limit-1])?limit-1:limit)];}
}
