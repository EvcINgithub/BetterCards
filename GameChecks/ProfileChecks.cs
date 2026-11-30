using BetterCards.Core;
using BetterCards.Modular;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

static class ProfileChecks
{
    internal static void Run()
    {
        var count=0;void Check(bool value,string name){if(!value)throw new Exception(name);count++;}
        void Fails(Action action,string name){var failed=false;try{action();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException){failed=true;}Check(failed,name);}
        var directory=Path.Combine(Path.GetTempPath(),"BetterCardsProfileChecks",Guid.NewGuid().ToString("N"));
        var file=Path.Combine(directory,"profiles.json");
        var initial=ModularRuntime.DefaultsFor("0.113");
        var index=initial.Cards.FindIndex(c=>c.Id.EndsWith("STRIKE_FOOL"));initial.Cards[index]=initial.Cards[index] with{Cost=new(2)};
        var store=new ConfigurationProfiles(file,initial,ModularRuntime.ValidateComplete);
        Check(store.Selected.Configuration.Cards[index].Cost.Base==2,"Legacy custom configuration not preserved");
        initial.Cards.Clear();Check(store.Selected.Configuration.Cards.Count==93,"Store shared caller graph");
        var defaults=ModularRuntime.DefaultsFor("0.113");var id=store.Create("测试方案",defaults);store.Select(id);
        Check(new ConfigurationProfiles(file,defaults,ModularRuntime.ValidateComplete).Selected.Id==id,"Selection not persistent after restart");
        var legacyJson=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file))!;
        foreach(var entry in legacyJson["profiles"]!.AsArray())entry!.AsObject().Remove("description");
        File.WriteAllText(file,legacyJson.ToJsonString());
        store=new ConfigurationProfiles(file,defaults,ModularRuntime.ValidateComplete);
        Check(store.Selected.Description=="","Old profile without description was not readable");
        var originalConfig=ConfigurationJson.Write(store.Selected.Configuration);
        store.UpdateDetails(id,"测试方案","第一行：保留原版效果。\n第二行：测试中文描述。");
        Check(new ConfigurationProfiles(file,defaults,ModularRuntime.ValidateComplete).Selected.Description.Contains("\n第二行"),"Multiline description did not persist");
        Check(ConfigurationJson.Write(store.Selected.Configuration)==originalConfig,"Description changed card configuration");
        var before=File.ReadAllText(file);
        Fails(()=>store.UpdateDetails(id,"测试方案",new string('x',8001)),"Oversized description accepted");
        Fails(()=>store.Create("测试方案",defaults),"Duplicate name accepted");
        var duplicate=ModularRuntime.DefaultsFor("0.113");duplicate.Cards.Add(duplicate.Cards[0]);
        Fails(()=>store.Save(duplicate),"Duplicate card identity accepted");
        Fails(()=>store.Select("missing"),"Missing profile selected");
        Fails(()=>store.Delete(id),"Current profile deleted");
        Check(File.ReadAllText(file)==before,"Failed mutation changed disk");
        store.Rename(id,"另一个名字");Check(store.Selected.Name=="另一个名字","Rename failed");
        store.Delete("default");Check(store.Read().Profiles.Count==1,"Delete failed");
        store.Selected.Configuration.Cards.Clear();Check(store.Selected.Configuration.Cards.Count==93,"Read leaked mutable graph");
        // Actual canonical card pools and snapshots, rather than only checking store values.
        var original=ModularRuntime.Profiles.SelectedId;
        var custom=ModularRuntime.Draft;custom.Cards[index]=custom.Cards[index] with{Cost=new(2)};
        var customId=ModularRuntime.CreateProfile("费用测试",custom);ModularRuntime.SelectProfile(customId);
        Check(ModelDb.Card<BetterCardsFool_113_StrikeFool>().EnergyCost.Canonical==2,"Switch did not rebuild canonical models");
        Check(ModelDb.CardPool<IroncladCardPool>().AllCards.All(c=>c is not FoolPrototypeCard),"Other character pool unexpectedly replaced");
        ModularRuntime.Start("profile-run");var payload=ModularRuntime.Active!.Save();var fingerprint=ModularRuntime.Active.Fingerprint;
        Fails(()=>ModularRuntime.SelectProfile(original),"In-run selection accepted");
        Fails(()=>ModularRuntime.Start("another-run"),"In-run new start replaced snapshot");
        ModularRuntime.SaveDraft(defaults);Check(ModularRuntime.Active.Fingerprint==fingerprint,"Saving edited profile changed active run");
        ModularRuntime.UpdateProfileDetails(customId,"费用测试","局内也能记录说明");
        Check(ModularRuntime.Active.Fingerprint==fingerprint,"Metadata edit affected active run fingerprint");
        ModularRuntime.End();Fails(()=>ModularRuntime.Restore(payload),"Modified profile resumed old run");
        Check(ModularRuntime.Active==null&&ModelDb.Card<BetterCardsFool_113_StrikeFool>().EnergyCost.Canonical==1,"Rejected load changed models");
        var equivalent=ModularRuntime.CreateProfile("等价方案",custom);ModularRuntime.SelectProfile(equivalent);ModularRuntime.Restore(payload);
        Check(ModularRuntime.Active!.Fingerprint==fingerprint,"Equivalent differently named profile rejected");
        ModularRuntime.End();ModularRuntime.SelectProfile(original);
        // New lobby snapshots are host-authoritative; old save restoration is not.
        ModularRuntime.Restore(payload,"profile-run",newLobby:true);
        Check(ModularRuntime.Active!.Fingerprint==fingerprint,"New host config rejected due to local selection");
        ModularRuntime.End();ModularRuntime.DeleteProfile(customId);ModularRuntime.DeleteProfile(equivalent);
        Console.WriteLine($"PASS: {count} profile checks (migration, atomic persistence, switching, run lock, save mismatch, other characters).");
    }
}
