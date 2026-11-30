using System.IO.Compression;
using System.Text;
namespace BetterCards.Modular;
internal static class SnapshotCodec
{
    private const string Prefix="BCZ1:";
    internal static string Encode(string payload)
    {
        using var output=new MemoryStream();
        using(var zip=new GZipStream(output,CompressionLevel.SmallestSize,true)){var bytes=Encoding.UTF8.GetBytes(payload);zip.Write(bytes);}
        return Prefix+Convert.ToBase64String(output.ToArray());
    }
    internal static string Decode(string payload)
    {
        if(!payload.StartsWith(Prefix,StringComparison.Ordinal))return payload;
        using var input=new MemoryStream(Convert.FromBase64String(payload[Prefix.Length..]));
        using var zip=new GZipStream(input,CompressionMode.Decompress);
        using var output=new MemoryStream();var buffer=new byte[8192];int read;
        while((read=zip.Read(buffer))>0){if(output.Length+read>32*1024*1024)throw new InvalidDataException("配置快照超过支持的大小。");output.Write(buffer,0,read);}
        return Encoding.UTF8.GetString(output.ToArray());
    }
}
