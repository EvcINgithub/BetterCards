using System.Reflection;
using System.Runtime.Loader;
using BetterCards.Modular;
using MegaCrit.Sts2.Core.Models;

AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    var path=Path.Combine(Environment.GetEnvironmentVariable("STS2_INSTALL_DIR")??@"D:\Game\steamapps\common\Slay the Spire 2","data_sts2_windows_x86_64",name.Name+".dll");
    return File.Exists(path)?AssemblyLoadContext.Default.LoadFromAssemblyPath(path):null;
};
GameChecks.Run();
await LegacyPowerChecks.Run();
RuntimeChecks.Run();

static class GameChecks
{
    public static void Run()
    {
        var count=0;
        void Check(bool success,string message){if(!success)throw new Exception(message);count++;}
        foreach(var type in typeof(FoolPrototypeCard).Assembly.GetTypes().Where(t=>t.IsSubclassOf(typeof(FoolPrototypeCard)) && !t.IsAbstract))
        {
            ModelDb.Inject(type);
            var canonical=(FoolPrototypeCard)ModelDb.GetById<CardModel>(ModelDb.GetId(type));
            Check(canonical.Id.ToString()==canonical.DefinitionId,"Runtime identity differs from serialized definition");
            var card=(FoolPrototypeCard)canonical.ToMutable();
            Check(card.IsMutable && !ReferenceEquals(card,canonical),"Mutable creation failed");
            var initialCost=card.EnergyCost.GetWithModifiers(MegaCrit.Sts2.Core.Entities.Cards.CostModifiers.None);
            var initialKeywords=card.Keywords.ToHashSet();
            var before=card.DynamicVars.ToDictionary(x=>x.Key,x=>x.Value.BaseValue);
            var scaledBefore=card.Definition.Effects.Where(e=>e.Template=="History113.ScalingDagger").Sum(e=>ModularPresentation.Calculate(card,e));
            var upgrade=typeof(CardModel).GetMethod("UpgradeInternal",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!;
            if(card.MaxUpgradeLevel==0) {
                Check(!card.IsUpgradable,"Unupgradable token accepted upgrade");
                Check(initialKeywords.SetEquals(canonical.Keywords),"Unupgradable card keywords changed"); continue;
            }
            upgrade.Invoke(card,[true]);
            Check(card.CurrentUpgradeLevel==1,"Upgrade level missing");
            Check(card.DynamicVars.Any(x=>x.Value.BaseValue!=before[x.Key]) || card.Definition.Effects.Where(e=>e.Template=="History113.ScalingDagger").Sum(e=>ModularPresentation.Calculate(card,e))>scaledBefore || card.EnergyCost.GetWithModifiers(MegaCrit.Sts2.Core.Entities.Cards.CostModifiers.None) != initialCost || !initialKeywords.SetEquals(card.Keywords),"Neither module values, calculated damage, keywords nor cost upgraded: "+type.Name);
            Check(canonical.DynamicVars.All(x=>x.Value.BaseValue==before[x.Key]),"Upgrade mutated canonical model");
            Check(!string.IsNullOrWhiteSpace(card.GeneratedDescription),"Module description missing");
        }
        var melody=ModelDb.GetById<CardModel>(ModelDb.GetId(typeof(BetterCardsFool_113_WahChoKi)));
        Check(melody.Tags.ToHashSet().SetEquals(new[]{MegaCrit.Sts2.Core.Entities.Cards.CardTag.Wah,MegaCrit.Sts2.Core.Entities.Cards.CardTag.Cho,MegaCrit.Sts2.Core.Entities.Cards.CardTag.Ki}),"Three-melody card lost its tags");
        var shot=ModelDb.GetById<CardModel>(ModelDb.GetId(typeof(BetterCardsFool_113_RapidShot)));
        Check(shot.Tags.Contains(MegaCrit.Sts2.Core.Entities.Cards.CardTag.Shoot),"Arrow card lost Shoot tag");
        Check(((MegaCrit.Sts2.Core.Localization.DynamicVars.DamageVar)shot.DynamicVars["shot_amount"]).Props.HasFlag(MegaCrit.Sts2.Core.ValueProps.ValueProp.FromArrow),"Arrow preview lost FromArrow modifier");
        Check(ModelDb.GetById<CardModel>(ModelDb.GetId(typeof(BetterCardsFool_113_Sadness))).EnergyCost.Canonical==-1,"Sadness must retain original unplayable cost");
        Check(ModelDb.GetById<CardModel>(ModelDb.GetId(typeof(BetterCardsFool_113_WahSweep))).TargetType==MegaCrit.Sts2.Core.Entities.Cards.TargetType.AllEnemies,"Sweep target must be all enemies");
        Console.WriteLine($"PASS: {count} native 0.114 model checks (registration, isolated identity, clone, upgrade, description). No combat/UI claim.");
    }
}









