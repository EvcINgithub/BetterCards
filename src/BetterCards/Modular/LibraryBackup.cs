using System.IO.Compression;
using System.Text;
using BetterCards.Core;
namespace BetterCards.Modular;

internal static class LibraryBackup
{
    internal sealed record Manifest(string Format,int Version,string[] MissingArtwork);
    internal sealed record Contents(ConfigurationLibrary Library,Dictionary<string,byte[]> Images,string[] Missing);
    private const long Limit=256L*1024*1024;
    internal static void Export(string path,CardConfiguration? draft=null)
    {
        var library=ModularRuntime.Profiles;
        if(draft!=null){ModularRuntime.ValidateComplete(draft);int index=library.Profiles.FindIndex(p=>p.Id==library.SelectedId);library.Profiles[index]=library.Profiles[index] with{Configuration=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(draft))};}
        library=library with{Profiles=library.Profiles.Select(p=>p with{Configuration=CardDependencies.PinSpecials(p.Configuration)}).ToList()};
        var images=new Dictionary<string,byte[]>();var missing=new List<string>();long total=0;
        var assets=library.Profiles.SelectMany(p=>CardArtStore.Assets(p.Configuration))
            .Concat(Directory.Exists(CardArtStore.DirectoryPath)?Directory.EnumerateFiles(CardArtStore.DirectoryPath,"*.png").Select(Path.GetFileName).OfType<string>().Where(CardArtwork.ValidAsset):[]).Distinct().ToArray();
        if(assets.Length>2048)throw new InvalidDataException("全库备份最多包含 2048 张卡图。");
        foreach(var asset in assets){
            var file=CardArtStore.FilePath(asset);
            if(!File.Exists(file)){missing.Add(asset);continue;}
            if(new FileInfo(file).Length>CardArtStore.MaxBytes)throw new InvalidDataException("卡图过大："+asset);
            var bytes=File.ReadAllBytes(file);CardArtStore.ValidatePng(bytes,asset);total+=bytes.Length;
            if(total>Limit)throw new InvalidDataException("全库卡图超过 256 MB。");images.Add(asset,bytes);
        }
        var temporary=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            using(var zip=ZipFile.Open(temporary,ZipArchiveMode.Create)){
                Write(zip,"backup.json",Encoding.UTF8.GetBytes(ConfigurationJson.Write(new Manifest("BetterCards.Library",1,missing.ToArray()))));
                Write(zip,"profiles.json",Encoding.UTF8.GetBytes(ConfigurationJson.Write(library)));
                foreach(var image in images)Write(zip,"CardArt/"+image.Key,image.Value);
            }
            File.Move(temporary,path,true);
        }finally{if(File.Exists(temporary))File.Delete(temporary);}
    }
    private static void Write(ZipArchive zip,string name,byte[] bytes){using var output=zip.CreateEntry(name,CompressionLevel.Optimal).Open();output.Write(bytes);}
    private static byte[] Read(ZipArchiveEntry entry,long limit)
    {
        if(entry.Length<0||entry.Length>limit)throw new InvalidDataException("备份条目过大："+entry.FullName);
        using var stream=entry.Open();var bytes=new byte[checked((int)entry.Length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("备份条目长度无效。");return bytes;
    }
    internal static Contents ReadArchive(string path)
    {
        if(new FileInfo(path).Length>Limit+40*1024*1024)throw new InvalidDataException("备份文件过大。");
        using var zip=ZipFile.OpenRead(path);
        if(zip.Entries.Count>2050||zip.Entries.Sum(e=>e.Length)>Limit+32*1024*1024||zip.Entries.Select(e=>e.FullName).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=zip.Entries.Count)throw new InvalidDataException("备份条目重复或超出大小限制。");
        var manifest=ConfigurationJson.Read<Manifest>(Encoding.UTF8.GetString(Read(zip.GetEntry("backup.json")??throw new InvalidDataException("不是全库备份包。"),256*1024)));
        if(manifest.Format!="BetterCards.Library"||manifest.Version!=1)throw new InvalidDataException("不支持此备份版本。");
        var library=ConfigurationJson.Read<ConfigurationLibrary>(Encoding.UTF8.GetString(Read(zip.GetEntry("profiles.json")??throw new InvalidDataException("方案库缺失。"),32*1024*1024)));
        var images=new Dictionary<string,byte[]>();
        foreach(var entry in zip.Entries.Where(e=>e.FullName is not ("backup.json" or "profiles.json"))){
            if(!entry.FullName.StartsWith("CardArt/",StringComparison.Ordinal)||!CardArtwork.ValidAsset(entry.FullName[8..]))throw new InvalidDataException("备份包含不允许的路径。");
            var name=entry.FullName[8..];var bytes=Read(entry,CardArtStore.MaxBytes);CardArtStore.ValidatePng(bytes,name);images.Add(name,bytes);
        }
        return Validate(library,images);
    }
    internal static Contents ReadOldLibrary(string path)
    {
        if(new FileInfo(path).Length>32*1024*1024)throw new InvalidDataException("方案库过大。");
        var library=ConfigurationJson.Read<ConfigurationLibrary>(File.ReadAllText(path));
        var parent=Path.GetDirectoryName(Path.GetFullPath(path))!;
        var art=Path.Combine(Path.GetFileName(parent).Equals("Profiles",StringComparison.OrdinalIgnoreCase)?Path.GetDirectoryName(parent)!:parent,"CardArt");
        var images=new Dictionary<string,byte[]>();long total=0;
        foreach(var asset in library.Profiles.SelectMany(p=>CardArtStore.Assets(p.Configuration)).Distinct()){
            var file=Path.Combine(art,asset);if(!File.Exists(file))continue;
            if(new FileInfo(file).Length>CardArtStore.MaxBytes)throw new InvalidDataException("旧卡图过大。");
            var bytes=File.ReadAllBytes(file);total+=bytes.Length;if(total>Limit)throw new InvalidDataException("旧卡图库过大。");
            CardArtStore.ValidatePng(bytes,asset);images.Add(asset,bytes);
        }
        return Validate(library,images);
    }
    private static Contents Validate(ConfigurationLibrary library,Dictionary<string,byte[]> images)
    {
        if(library.Version!=1||library.Profiles is not {Count:>0}||library.Profiles.Count>2000||library.Profiles.Select(p=>p.Id).Distinct().Count()!=library.Profiles.Count||!library.Profiles.Any(p=>p.Id==library.SelectedId))throw new InvalidDataException("方案库结构无效。");
        foreach(var p in library.Profiles){
            if(string.IsNullOrWhiteSpace(p.Id)||string.IsNullOrWhiteSpace(p.Name)||p.Name.Length>40||p.Name.Any(char.IsControl)||p.Description==null||p.Description.Length>8000)throw new InvalidDataException("方案名称或描述无效。");
            ModularRuntime.ValidateComplete(p.Configuration);
        }
        if(library.Profiles.Select(p=>p.Name.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=library.Profiles.Count)throw new InvalidDataException("备份中的方案名称重复。");
        var missing=library.Profiles.SelectMany(p=>CardArtStore.Assets(p.Configuration)).Distinct().Where(a=>!images.ContainsKey(a)&&CardArtStore.Texture(a)==null).ToArray();
        return new(library,images,missing);
    }
    internal static string[] Import(Contents contents)
    {
        Validate(contents.Library,contents.Images);
        // Content-addressed images cannot overwrite unrelated images. Commit all profiles atomically.
        foreach(var image in contents.Images){CardArtStore.ValidatePng(image.Value,image.Key);}
        foreach(var image in contents.Images)CardArtStore.Install(image.Key,image.Value);
        return ModularRuntime.ImportLibrary(contents.Library);
    }
}
