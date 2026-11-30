using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Modding;
namespace BetterCards.Modular;

internal static class CardArtStore
{
    internal const int MaxBytes=16*1024*1024, MaxDimension=4096;
    internal static string? ModDirectoryOverride;
    internal static string ModDirectory {
        get {
            var assembly=typeof(CardArtStore).Assembly;
            var directory=ModDirectoryOverride??ModManager.Mods.FirstOrDefault(m=>m.assemblies.Contains(assembly))?.path??Path.GetDirectoryName(assembly.Location)
                ??throw new InvalidOperationException("无法定位 BetterCards 安装目录。");
            return Path.GetFullPath(directory.StartsWith("res://")||directory.StartsWith("user://")?ProjectSettings.GlobalizePath(directory):directory);
        }
    }
    internal static string DirectoryPath=>Path.Combine(WorkshopStorage.DirectoryPath,"CardArt");
    internal static string LegacyDirectoryPath=>Path.Combine(Path.GetDirectoryName(ModularRuntime.LegacyConfigPath)!,"CardArt");
    internal sealed record Migration(int Copied,int Existing,int Skipped);
    internal static Migration MigrateLegacy()
    {
        Directory.CreateDirectory(DirectoryPath);
        if(!Directory.Exists(LegacyDirectoryPath)||Path.GetFullPath(LegacyDirectoryPath).Equals(DirectoryPath,StringComparison.OrdinalIgnoreCase))return new(0,0,0);
        int copied=0,existing=0,skipped=0;
        foreach(var source in Directory.EnumerateFiles(LegacyDirectoryPath,"*.png")){
            var name=Path.GetFileName(source);
            if(!CardArtwork.ValidAsset(name)){skipped++;continue;}
            var target=FilePath(name);
            if(File.Exists(target)){existing++;continue;}
            var temporary=target+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{
                if(new FileInfo(source).Length>MaxBytes){skipped++;continue;}
                var bytes=File.ReadAllBytes(source);ValidatePng(bytes,name);
                File.WriteAllBytes(temporary,bytes);File.Move(temporary,target,false);copied++;
            }catch(InvalidDataException){skipped++;}
            finally{if(File.Exists(temporary))File.Delete(temporary);}
        }
        return new(copied,existing,skipped);
    }
    internal static void InitializeDirectory()
    {
        try{Directory.CreateDirectory(DirectoryPath);}
        catch(Exception ex){GD.Print("[BetterCards] Cannot create artwork directory: "+ex.Message);}
    }
    private sealed record CachedTexture(ImageTexture Texture,long Length,long Modified);
    private static readonly Dictionary<string,CachedTexture> Cache=new();
    private static readonly Dictionary<string,(long Length,long Modified)> Unavailable=new();
    internal static string FilePath(string asset)
    {
        if(!CardArtwork.ValidAsset(asset))throw new InvalidDataException("无效的卡图文件名。");
        return Path.Combine(DirectoryPath,asset);
    }
    internal static string HashName(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()+".png";
    internal static string Save(Image source)
    {
        if(source.IsEmpty()||source.GetWidth()>MaxDimension||source.GetHeight()>MaxDimension)throw new InvalidDataException("卡图尺寸须在 1～4096 像素之间。");
        using var image=(Image)source.Duplicate();
        image.Convert(Image.Format.Rgba8);
        var scale=Math.Min(1f,2048f/Math.Max(image.GetWidth(),image.GetHeight()));
        if(scale<1)image.Resize(Math.Max(1,(int)(image.GetWidth()*scale)),Math.Max(1,(int)(image.GetHeight()*scale)),Image.Interpolation.Lanczos);
        var bytes=image.SavePngToBuffer();var name=HashName(bytes);ValidatePng(bytes,name);Install(name,bytes);return name;
    }
    internal static string ImportImage(string path)
    {
        if(new FileInfo(path).Length>MaxBytes)throw new InvalidDataException("单张卡图不能超过 16 MB。");
        var ext=Path.GetExtension(path).ToLowerInvariant();
        if(ext is not (".png" or ".jpg" or ".jpeg" or ".webp"))throw new InvalidDataException("请选择 PNG、JPG 或 WebP 图片。");
        if(ext==".png")CheckPngSize(File.ReadAllBytes(path));
        using var image=Image.LoadFromFile(path);
        if(image==null||image.IsEmpty())throw new InvalidDataException("图片无法读取。");
        return Save(image);
    }
    private static void CheckPngSize(byte[] bytes)
    {
        if(bytes.Length<33||bytes.Length>MaxBytes||!bytes.AsSpan(0,8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10})||!bytes.AsSpan(12,4).SequenceEqual("IHDR"u8))throw new InvalidDataException("卡图必须是有效的 PNG 图片。");
        var w=BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(16,4));var h=BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(20,4));
        if(w is 0 or >MaxDimension || h is 0 or >MaxDimension)throw new InvalidDataException("卡图尺寸须在 1～4096 像素之间。");
    }
    internal static void ValidatePng(byte[] bytes,string name)
    {
        CheckPngSize(bytes);
        if(HashName(bytes)!=name)throw new InvalidDataException("卡图校验不匹配："+name);
        using var image=new Image();
        if(image.LoadPngFromBuffer(bytes)!=Error.Ok||image.IsEmpty())throw new InvalidDataException("PNG 图片已损坏。");
    }
    internal static void Install(string name,byte[] bytes)
    {
        var path=FilePath(name);Directory.CreateDirectory(DirectoryPath);
        if(File.Exists(path)&&new FileInfo(path).Length<=MaxBytes&&HashName(File.ReadAllBytes(path))==name)return;
        var temporary=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{File.WriteAllBytes(temporary,bytes);File.Move(temporary,path,true);Cache.Remove(path);Unavailable.Remove(path);}
        finally{if(File.Exists(temporary))File.Delete(temporary);}
    }
    internal static Texture2D? Texture(string? asset)
    {
        if(asset==null)return null;
        string? path=null; (long Length,long Modified)? stamp=null;
        try{
            path=FilePath(asset);var file=new FileInfo(path);
            if(!file.Exists){Cache.Remove(path);Unavailable.Remove(path);return null;}
            stamp=(file.Length,file.LastWriteTimeUtc.Ticks);
            if(Cache.TryGetValue(path,out var cached)&&cached.Length==stamp.Value.Length&&cached.Modified==stamp.Value.Modified)return cached.Texture;
            Cache.Remove(path);
            if(Unavailable.TryGetValue(path,out var failed)&&failed==stamp.Value)return null;
            if(file.Length>MaxBytes)throw new InvalidDataException("卡图过大。");
            var bytes=File.ReadAllBytes(path);ValidatePng(bytes,asset);
            using var image=new Image();image.LoadPngFromBuffer(bytes);
            // Bound retained textures; live card controls hold their own texture references.
            long pixels=(long)image.GetWidth()*image.GetHeight();
            while(Cache.Count>0&&Cache.Values.Sum(t=>(long)t.Texture.GetWidth()*t.Texture.GetHeight())+pixels>16L*1024*1024)Cache.Remove(Cache.Keys.First());
            var texture=ImageTexture.CreateFromImage(image);Cache[path]=new(texture,stamp.Value.Length,stamp.Value.Modified);Unavailable.Remove(path);return texture;
        }catch{
            if(path!=null&&stamp!=null){if(Unavailable.Count>=128)Unavailable.Remove(Unavailable.Keys.First());Unavailable[path]=stamp.Value;}
            return null;
        }
    }
    internal static string[] Assets(CardConfiguration config)=>config.Cards.Select(c=>c.Artwork?.Asset).OfType<string>().Distinct().Order().ToArray();
    internal static int Missing(CardConfiguration config)=>Assets(config).Count(a=>!File.Exists(FilePath(a)));
    internal sealed record Manifest(string Format,int Version,string[] Assets);
    internal static int ExportPack(CardConfiguration config,string path)
    {
        var assets=Assets(config);var files=new List<(string Name,byte[] Bytes)>();long total=0;
        foreach(var asset in assets){
            var file=FilePath(asset);
            if(!File.Exists(file))throw new InvalidDataException("卡图缺失，无法完整导出。请先导入配套卡图包："+asset);
            if(new FileInfo(file).Length>MaxBytes)throw new InvalidDataException("卡图过大。");
            var bytes=File.ReadAllBytes(file);ValidatePng(bytes,asset);total+=bytes.Length;
            if(total>128L*1024*1024)throw new InvalidDataException("卡图包超过 128 MB，请分成较小的方案导出。");
            files.Add((asset,bytes));
        }
        if(assets.Length>2048)throw new InvalidDataException("单个卡图包最多包含 2048 张图片。");
        var temporary=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            using(var zip=ZipFile.Open(temporary,ZipArchiveMode.Create)){
                using(var writer=new StreamWriter(zip.CreateEntry("manifest.json").Open()))writer.Write(ConfigurationJson.Write(new Manifest("BetterCards.CardArt",1,assets)));
                foreach(var file in files){using var entry=zip.CreateEntry(file.Name,CompressionLevel.Fastest).Open();entry.Write(file.Bytes);}
            }
            File.Move(temporary,path,true);
        }finally{if(File.Exists(temporary))File.Delete(temporary);}
        return assets.Length;
    }
    internal static int ImportPack(string path)
    {
        if(new FileInfo(path).Length>144L*1024*1024)throw new InvalidDataException("卡图包过大。");
        using var zip=ZipFile.OpenRead(path);
        if(zip.Entries.Count>2049||zip.Entries.Select(e=>e.FullName).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=zip.Entries.Count)throw new InvalidDataException("卡图包条目数量或重复文件无效。");
        var manifest=zip.GetEntry("manifest.json")??throw new InvalidDataException("不是 BetterCards 卡图包。");
        if(manifest.Length>256*1024)throw new InvalidDataException("卡图目录过大。");
        Manifest list;using(var input=manifest.Open()){
            var bytes=new byte[checked((int)manifest.Length)];input.ReadExactly(bytes);if(input.ReadByte()!=-1)throw new InvalidDataException("卡图目录长度无效。");
            list=ConfigurationJson.Read<Manifest>(System.Text.Encoding.UTF8.GetString(bytes));
        }
        if(list.Format!="BetterCards.CardArt"||list.Version!=1||list.Assets==null||list.Assets.Any(a=>a==null||!CardArtwork.ValidAsset(a))||list.Assets.Distinct().Count()!=list.Assets.Length||zip.Entries.Count!=list.Assets.Length+1)throw new InvalidDataException("卡图包目录无效。");
        var validated=new List<(string Name,byte[] Bytes)>();long total=0;
        foreach(var name in list.Assets){
            var entry=zip.GetEntry(name)??throw new InvalidDataException("卡图包缺少图片："+name);total+=entry.Length;
            if(entry.Length>MaxBytes||total>128L*1024*1024)throw new InvalidDataException("卡图包解压大小超出限制。");
            using var input=entry.Open();var bytes=new byte[checked((int)entry.Length)];input.ReadExactly(bytes);
            if(input.ReadByte()!=-1)throw new InvalidDataException("卡图大小与目录不符。");
            ValidatePng(bytes,name);validated.Add((name,bytes));
        }
        // Validate the whole archive first. Never extract paths supplied by the archive.
        foreach(var item in validated)Install(item.Name,item.Bytes);
        return validated.Count;
    }
}
