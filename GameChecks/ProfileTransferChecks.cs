using BetterCards.Core;
using BetterCards.Modular;
using System.Text.Json.Nodes;

static class ProfileTransferChecks
{
    internal static void Run()
    {
        var checks=0;void Check(bool value,string message){if(!value)throw new Exception("Profile transfer: "+message);checks++;}
        var path=Path.Combine(Path.GetTempPath(),"BetterCardsTransfer",Guid.NewGuid().ToString("N"),"profiles.json");
        var config=ModularRuntime.AllDefaults;var store=new ConfigurationProfiles(path,config,ModularRuntime.ValidateComplete);
        var source=store.Selected.Id;store.UpdateDetails(source,new string('名',40),"第一行\n第二行：完整描述。\n");
        var before=ConfigurationJson.Write(store.Read());var json=store.Export(source);
        var document=ConfigurationJson.Read<ConfigurationProfileDocument>(json);
        Check(document.Name==store.Selected.Name&&document.Description==store.Selected.Description,"Metadata export");
        Check(ConfigurationJson.Write(document.Configuration)==ConfigurationJson.Write(config),"Rules export");
        Check(!JsonNode.Parse(json)!.AsObject().ContainsKey("id"),"Export leaked local identity");
        Check(ConfigurationJson.Write(store.Read())==before,"Export mutated library");
        var id=store.Import(json);var imported=store.Read().Profiles.Single(p=>p.Id==id);
        Check(id!=source&&store.Selected.Id==source,"Import reused ID or changed selection");
        Check(imported.Name.Length<=40&&imported.Name!=document.Name&&imported.Description==document.Description,"Collision or description");
        Check(ConfigurationJson.Write(imported.Configuration)==ConfigurationJson.Write(config),"Import changed rules");
        Check(ConfigurationJson.Write(store.Read() with{Profiles=store.Read().Profiles.Where(p=>p.Id!=id).ToList()})==before,"Existing entry overwritten");
        var second=store.Import(json);Check(second!=id&&store.Read().Profiles.Select(p=>p.Name).Distinct().Count()==3,"Repeated imports collided");
        var legacy=store.Import(ConfigurationJson.Write(config),"旧文件名");Check(store.Read().Profiles.Single(p=>p.Id==legacy) is {Name:"旧文件名",Description:""},"Legacy JSON compatibility");
        var reopened=new ConfigurationProfiles(path,config,ModularRuntime.ValidateComplete);Check(reopened.Read().Profiles.Count==4&&reopened.Selected.Id==source,"Import was not immediately persistent");
        var draft=ModularRuntime.AllDefaults;draft.Cards[0]=draft.Cards[0] with{Name="尚未保存的牌名"};
        var pending=ConfigurationJson.Read<ConfigurationProfileDocument>(store.Export(source,draft,"待导出名称","待导出说明"));
        Check(pending.Configuration.Cards[0].Name=="尚未保存的牌名"&&pending.Name=="待导出名称"&&pending.Description=="待导出说明","Export omitted unsaved fields");
        var stable=File.ReadAllText(path);
        var invalid=new List<string>{"{","[]","{}",ConfigurationJson.Write(store.Read())};
        foreach(var field in new[]{"format","version","name","description","configuration"}){
            var node=JsonNode.Parse(json)!;node[field]=field switch{"format"=>JsonValue.Create("other"),"version"=>JsonValue.Create(99),"name"=>JsonValue.Create(""),"description"=>JsonValue.Create(new string('x',8001)),_=>null};invalid.Add(node.ToJsonString());
        }
        var incomplete=JsonNode.Parse(json)!;incomplete["configuration"]!["cards"]=new JsonArray();invalid.Add(incomplete.ToJsonString());
        foreach(var bad in invalid){var rejected=false;try{store.Import(bad);}catch(InvalidDataException){rejected=true;}Check(rejected&&File.ReadAllText(path)==stable,"Invalid file mutated library");}
        var original=ModularRuntime.Profiles.SelectedId;ModularRuntime.Start("transfer-locked");var fingerprint=ModularRuntime.Active!.Fingerprint;var selected=ConfigurationJson.Write(ModularRuntime.Draft);
        var transferred=ModularRuntime.ImportProfile(ModularRuntime.ExportProfile(original),"ignored");
        Check(ModularRuntime.Profiles.SelectedId==original&&ConfigurationJson.Write(ModularRuntime.Draft)==selected&&ModularRuntime.Active.Fingerprint==fingerprint,"Import altered current run or profile");
        ModularRuntime.End();ModularRuntime.DeleteProfile(transferred.Id);
        Console.WriteLine($"PASS: {checks} profile transfer checks (metadata, legacy files, collisions, persistence, validation and active-run isolation).");
    }
}
