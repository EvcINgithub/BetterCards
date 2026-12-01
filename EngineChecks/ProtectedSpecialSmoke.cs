using BetterCards.Core;
using BetterCards.Modular;
using Godot;

internal static class ProtectedSpecialSmoke
{
    internal static void Run()
    {
        void Check(bool result,string message){if(!result)throw new Exception(message);}
        void Reject(Action action,string message)
        {
            try { action(); }
            catch(InvalidDataException) { return; }
            throw new Exception(message);
        }
        foreach(var profile in BundledProfileCatalog.Current())
            ModularRuntime.ValidateComplete(CardDependencies.PinSpecials(profile.Configuration));

        ModularRuntime.SelectProfile("builtin-history-114");
        var config=ModularRuntime.Draft;
        foreach(var id in new[]{"WITHER","AMNESIA","MAD_SCIENCE","WRITHE","WOUND","BURN","DISINTEGRATION","MIGHTY_SHIELD","GUILTY"}){
            var card=config.Cards.Single(c=>c.Replaces=="CARD."+id);
            Check(CardDependencies.DeletionReason(config,card)!=null,"Delete allowed: "+id);
            Reject(()=>CustomCards.Copy(card),"Copy allowed: "+id);
            var missing=config with{Cards=config.Cards.Where(c=>c.Id!=card.Id).ToList()};
            Reject(()=>ModularRuntime.ValidateComplete(missing),"Missing accepted: "+id);
        }
        var wither=config.Cards.Single(c=>c.Replaces=="CARD.WITHER");
        var badCopy=CustomCards.New() with{SourceCard=wither.Replaces,Name="改名后的凋萎"};
        var invalid=config with{Cards=[..config.Cards,badCopy]};
        Reject(()=>ModularRuntime.ImportProfile(ConfigurationJson.Write(invalid),"重复身份"),"Imported protected copy");
        var allowed=badCopy with{SourceCard=null,Artwork=new(NativeCard:wither.Replaces),Effects=wither.Effects};
        ModularRuntime.ValidateComplete(config with{Cards=[..config.Cards,allowed]});
        var ids=new HashSet<string>{wither.Id};
        Reject(()=>SelectedCardTransfer.Build(config,config,ids,true),"Independent transfer allowed");
        var edited=wither with{Name="改名凋萎",RewardPool="Colorless",Effects=[]};
        var source=config with{Cards=config.Cards.Select(c=>c.Id==wither.Id?edited:c).ToList()};
        var transfer=SelectedCardTransfer.Build(config,source,ids,false);
        Check(transfer.Replaced==1&&transfer.Added==0&&transfer.Configuration.Cards.Single(c=>c.Replaces==wither.Replaces).Name==edited.Name,"Cannot edit or replace");
        var partial=SelectedCardTransfer.Build(ModularRuntime.Defaults,source,ids,false).Configuration;
        Reject(()=>ModularRuntime.ValidateComplete(partial with{Cards=partial.Cards.Where(c=>c.Id!=edited.Id).ToList()}),"Lost partial scope protection");
        var old=BundledProfileCatalog.Current().Single(p=>p.Id=="builtin-history-100").Configuration;
        var renamed=config with{Cards=config.Cards.Select(c=>c.Id==wither.Id?c with{Name="保留当前凋萎"}:c).ToList()};
        var combined=ProfileComposition.Compose(renamed,old,new HashSet<string>{"Status"});
        Check(combined.Cards.Single(c=>c.Replaces==wither.Replaces).Name=="保留当前凋萎","Historical section erased protected target");
        string export=ModularRuntime.ExportProfile("builtin-history-114");
        var document=ConfigurationJson.Read<ConfigurationProfileDocument>(export);
        var incomplete=document.Configuration with{Cards=document.Configuration.Cards.Where(c=>c.Id!=wither.Id).ToList()};
        Reject(()=>ModularRuntime.ImportProfile(ConfigurationJson.Write(document with{Configuration=incomplete}),"缺牌"),"Missing imported Wither");
        Check(RunConfiguration.GameplayFingerprint(config)==RunConfiguration.GameplayFingerprint(config with{RequiredSpecialCards=null}),"Protection changed save fingerprint");
        GD.Print("PASS: protected special card identities, all 15 presets, imports, copies, matching transfer, partial profiles and artwork reuse.");
    }
}
