namespace BetterCards.Core;
public sealed partial class ConfigurationProfiles
{
    public void ReconcileCatalog(IReadOnlyList<ConfigurationProfile> desired,IReadOnlyDictionary<string,List<CardConfiguration>> legacy)
    {
        var current=Read();var kept=new List<ConfigurationProfile>();var selected=current.SelectedId;
        string Rules(CardConfiguration c)=>ConfigurationJson.Write(c with{RequiredSpecialCards=null});
        var desiredRules=desired.ToDictionary(p=>p.Id,p=>Rules(p.Configuration));
        foreach(var profile in current.Profiles){
            if(!legacy.ContainsKey(profile.Id)&&!desiredRules.ContainsKey(profile.Id)){kept.Add(profile);continue;}
            var rules=Rules(profile.Configuration);
            if(desiredRules.TryGetValue(profile.Id,out var expected)&&expected==rules)continue;
            bool untouched=legacy.TryGetValue(profile.Id,out var versions)&&versions.Any(c=>Rules(c)==rules);
            var equivalent=desired.FirstOrDefault(p=>desiredRules[p.Id]==rules);
            if(untouched&&(profile.Id!=selected||equivalent!=null)){
                if(profile.Id==selected)selected=equivalent!.Id;
                continue;
            }
            var preservedId="preserved-"+Guid.NewGuid().ToString("N");
            kept.Add(profile with{Id=preservedId,Name="自定义·"+(profile.Name.Length>30?profile.Name[..30]:profile.Name),Description=untouched?"保留原方案的卡牌配置。":profile.Description});
            if(selected==profile.Id)selected=preservedId;
        }
        var nextProfiles=desired.Select(p=>Clone(p)).ToList();
        foreach(var p in kept){var name=p.Name;int n=2;while(nextProfiles.Any(x=>x.Name.Equals(name,StringComparison.OrdinalIgnoreCase)))name=(p.Name.Length>32?p.Name[..32]:p.Name)+"（"+n++ +"）";nextProfiles.Add(p with{Name=name});}
        var next=new ConfigurationLibrary(current.Version,selected,nextProfiles);
        if(ConfigurationJson.Write(next)==ConfigurationJson.Write(current))return;
        Validate(next);
        var backup=_path+".before-catalog-cleanup.json";
        if(!File.Exists(backup))File.WriteAllText(backup,ConfigurationJson.Write(current));
        Commit(next);
    }
}
