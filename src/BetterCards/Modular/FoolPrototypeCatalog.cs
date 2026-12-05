using BetterCards.Core;

namespace BetterCards.Modular;

/// <summary>Shared finite module registry and original pilot definitions; complete catalogs are versioned.</summary>
internal static class FoolPrototypeCatalog
{
    internal static readonly (ModuleRegistry Registry, EffectExecutor Executor) Modules = CreateModules();

    private static (ModuleRegistry Registry, EffectExecutor Executor) CreateModules()
    {
        var modules = BasicTemplates.Create();
        FoolPowerTemplates.Register(modules.Registry, modules.Executor);
        EmotionTemplates.Register(modules.Registry, modules.Executor);
        ArrowTemplates.Register(modules.Registry, modules.Executor);
        FoolSpecialTemplates.Register(modules.Registry, modules.Executor);
        Fool114Templates.Register(modules.Registry, modules.Executor);
        RoleCatalog.Register(modules.Registry, modules.Executor);
        SplitCardActions.Register(modules.Registry, modules.Executor);
        Silent099Templates.Register(modules.Registry, modules.Executor);
        Roles099Templates.Register(modules.Registry, modules.Executor);
        HistoryTemplates.Register(modules.Registry, modules.Executor);
        ReviewedModuleText.Register(modules.Registry);
        return modules;
    }
    public static ModularCardDefinition Strike() => Card("STRIKE_FOOL", "打击", "Attack", "Basic", 1,
        new EffectDefinition() { InstanceId="attack",Template="Damage",Target=EffectTarget.SelectedEnemy,
            Numbers=new(){["amount"]=new(6,3),["hits"]=new(1)} });
    public static ModularCardDefinition Defend() => Card("DEFEND_FOOL", "防御", "Skill", "Basic", 1,
        new EffectDefinition() { InstanceId="block",Template="GainBlock",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(5,3)} });
    public static ModularCardDefinition Timber() => Card("TIMBER", "Timber", "Attack", "Uncommon", 3,
        new EffectDefinition() { InstanceId="fatal",Template="TimberFatalSweep",Target=EffectTarget.SelectedEnemy,
            Numbers=new(){["amount"]=new(20,5),["fatalAmount"]=new(30,5)} });

    private static ModularCardDefinition Card(string original, string title, string type, string rarity, int cost, params EffectDefinition[] effects)
    {
        var definition = new ModularCardDefinition
        {
            Id="CARD.BETTER_CARDS_FOOL_113_"+original, Replaces="CARD."+original, Name=title, CardType=type,
            Rarity=rarity, VisualPool="Fool", RewardPool="Fool", Cost=new(cost), Effects=[..effects]
        };
        var errors=Modules.Registry.Validate(new(){Cards=[definition]});
        if(errors.Count!=0) throw new InvalidDataException(string.Join("\n",errors));
        return definition;
    }
}





