using BetterCards.Core;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

static class ShareCodeChecks
{
    internal static int Run(ConfigurationProfiles library)
    {
        int count=0;
        void Check(bool value,string why){if(!value)throw new Exception("Share code: "+why);count++;}
        void Reject(Action action,string why){try{action();}catch(InvalidDataException){count++;return;}throw new Exception("Share code accepted "+why);}
        var selected=library.Selected.Id;
        var original=ConfigurationJson.Write(library.Read());
        var json=library.Export(selected,name:"分享方案🎴",description:"第一行\n名称、描述与规则完整传递。");
        var code=ProfileShareCode.Encode(json);
        Check(ProfileShareCode.Decode(code)==json,"Unicode round trip");
        Check(ProfileShareCode.Decode(" \n"+string.Join("\r\n",code.Chunk(71).Select(c=>new string(c)))+"\t")==json,"Wrapped copy/paste");
        Check(ConfigurationJson.Write(library.Read())==original,"Export mutated library");
        var id=library.Import(ProfileShareCode.Decode(code));
        var imported=library.Read().Profiles.Single(p=>p.Id==id);
        Check(id!=selected&&library.Selected.Id==selected&&imported.Name=="分享方案🎴"&&imported.Description.Contains('\n'),"New profile with metadata, stable selection");
        Check(ConfigurationJson.Write(imported.Configuration)==ConfigurationJson.Write(library.Selected.Configuration),"Exact card rules");
        var next=library.Import(ProfileShareCode.Decode(code));
        Check(next!=id&&library.Read().Profiles.Single(p=>p.Id==next).Name!=imported.Name,"Repeated import gets distinct ID/name");
        var stable=ConfigurationJson.Write(library.Read());
        foreach(var bad in new[]{"", "json", code.Replace("BC1.","BC2."),code[..^1],code[..^64]+new string('0',64),code.Insert(8,"!")})
            Reject(()=>library.Import(ProfileShareCode.Decode(bad)),"malformed code");
        var invalid=JsonNode.Parse(json)!;invalid["configuration"]!["cards"]=new JsonArray(new JsonObject{["id"]="bad"});
        Reject(()=>library.Import(ProfileShareCode.Decode(ProfileShareCode.Encode(invalid.ToJsonString()))),"invalid card configuration");
        Check(ConfigurationJson.Write(library.Read())==stable,"Rejected import mutated library");
        Reject(()=>ProfileShareCode.Decode(new string('x',ProfileShareCode.MaximumTextLength+1)),"excessive input");
        string Pack(byte[] bytes)=>"BC1."+Convert.ToBase64String(bytes).TrimEnd('=').Replace('+','-').Replace('/','_')+"~"+Convert.ToHexString(SHA256.HashData(bytes));
        Reject(()=>ProfileShareCode.Decode(Pack([1,2,3,4])),"invalid compressed content");
        using var compressed=new MemoryStream();
        using(var gzip=new GZipStream(compressed,CompressionLevel.Fastest,true)){
            var block=new byte[8192];for(int i=0;i<4097;i++)gzip.Write(block);
        }
        Reject(()=>ProfileShareCode.Decode(Pack(compressed.ToArray())),"decompression beyond limit");
        using var invalidUtf8=new MemoryStream();
        using(var gzip=new GZipStream(invalidUtf8,CompressionLevel.Fastest,true))gzip.Write([0xff]);
        Reject(()=>ProfileShareCode.Decode(Pack(invalidUtf8.ToArray())),"invalid UTF8");
        return count;
    }
}
