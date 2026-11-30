using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace BetterCards.Core;

/// <summary>Versioned, self-contained profile transport; importing still uses profile validation.</summary>
public static class ProfileShareCode
{
    private const string Prefix="BC1.";
    public const int MaximumTextLength=16*1024*1024;
    private const int MaximumCompressedBytes=8*1024*1024;
    private const int MaximumJsonBytes=32*1024*1024;
    private static readonly UTF8Encoding Utf8=new(false,true);

    public static string Encode(string json)
    {
        if(Utf8.GetByteCount(json)>MaximumJsonBytes)throw new InvalidDataException("方案过大，请使用 JSON 文件导出。");
        using var output=new MemoryStream();
        using(var gzip=new GZipStream(output,CompressionLevel.SmallestSize,true))gzip.Write(Utf8.GetBytes(json));
        var bytes=output.ToArray();
        if(bytes.Length>MaximumCompressedBytes)throw new InvalidDataException("方案过大，请使用 JSON 文件导出。");
        return Prefix+Convert.ToBase64String(bytes).TrimEnd('=').Replace('+','-').Replace('/','_')
            +"~"+Convert.ToHexString(SHA256.HashData(bytes));
    }

    public static string Decode(string text)
    {
        if(string.IsNullOrWhiteSpace(text))throw new InvalidDataException("请先粘贴方案码。");
        if(text.Length>MaximumTextLength)throw new InvalidDataException("方案码过长，请使用 JSON 文件导入。");
        var code=string.Concat(text.Where(c=>!char.IsWhiteSpace(c)));
        if(!code.StartsWith(Prefix,StringComparison.Ordinal))throw new InvalidDataException("无法识别方案码版本，请使用 BC1. 开头的完整方案码；JSON 文件请使用文件导入。");
        int separator=code.IndexOf('~');
        if(separator<=Prefix.Length||code.Length-separator-1!=64)throw new InvalidDataException("方案码不完整，请重新复制完整内容。");
        string payload=code[Prefix.Length..separator];
        if(payload.Length>(MaximumCompressedBytes+2)/3*4)throw new InvalidDataException("方案码过长，请使用 JSON 文件导入。");
        if(payload.Any(c=>!(c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '_')))
            throw new InvalidDataException("方案码包含无效字符，请只粘贴方案码。");
        try{
            payload=payload.Replace('-','+').Replace('_','/');
            var bytes=Convert.FromBase64String(payload.PadRight((payload.Length+3)/4*4,'='));
            if(bytes.Length>MaximumCompressedBytes)throw new InvalidDataException("方案码过长。");
            var checksum=Convert.FromHexString(code[(separator+1)..]);
            if(!CryptographicOperations.FixedTimeEquals(checksum,SHA256.HashData(bytes)))throw new InvalidDataException("方案码校验失败，内容可能被截断或改动，请重新复制。");
            using var input=new MemoryStream(bytes);
            using var gzip=new GZipStream(input,CompressionMode.Decompress);
            using var output=new MemoryStream();
            var buffer=new byte[8192];int read;
            while((read=gzip.Read(buffer))>0){
                if(output.Length+read>MaximumJsonBytes)throw new InvalidDataException("方案内容过大，请使用 JSON 文件导入。");
                output.Write(buffer,0,read);
            }
            return Utf8.GetString(output.ToArray());
        }catch(Exception ex) when(ex is FormatException or DecoderFallbackException){
            throw new InvalidDataException("方案码内容无效，请重新复制完整内容。",ex);
        }
    }
}
