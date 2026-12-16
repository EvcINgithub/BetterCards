using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
namespace BetterCards.Modular;

/// <summary>Independent card identity backed entirely by the run's immutable module definition.</summary>
public interface IModularCard { string DefinitionId { get; } }
public abstract partial class FoolPrototypeCard : CardModel, IModularCard
{
    private readonly ModularCardDefinition _definition;
    private int? _workshopPreviewLevel;
    protected override int CanonicalEnergyCost=>_workshopPreviewLevel is int level?(int)_definition.Cost.At(level):base.CanonicalEnergyCost;
    // Detached, read-only models only. Evaluate directly, never run N upgrade hooks for a large level.
    internal void SetWorkshopPreviewLevel(int level)
    {
        _definition.CheckLevel(level);
        _workshopPreviewLevel=level;
        AccessTools.Property(typeof(CardEnergyCost),nameof(CardEnergyCost.WasJustUpgraded)).SetValue(EnergyCost,level>0 && _definition.Cost.At(level)!=_definition.Cost.At(0));
        AccessTools.Field(typeof(CardModel),"_wasStarCostJustUpgraded").SetValue(this,level>0 && _definition.StarCost?.At(level)!=_definition.StarCost?.At(0));
        AccessTools.Field(typeof(CardModel),"_currentUpgradeLevel").SetValue(this,level);
        AccessTools.Field(typeof(CardModel),"<TargetType>k__BackingField").SetValue(this,ResolveTarget(_definition,level));
        foreach(var effect in _definition.Effects)
            foreach(var (key,number) in effect.Numbers){
                var variable=DynamicVars[effect.InstanceId+"_"+key];
                variable.BaseValue=number.At(level);
                if(level>0 && number.At(level)!=number.At(0))variable.UpgradeValueBy(0);
            }
    }
    protected FoolPrototypeCard(ModularCardDefinition definition):this(ModularRuntime.Resolve(definition),true){}
    private FoolPrototypeCard(ModularCardDefinition definition,bool resolved):base((int)definition.Cost.At(0),
        Enum.Parse<CardType>(definition.CardType),Enum.Parse<CardRarity>(definition.Rarity),ResolveTarget(definition,0))
    {
        _definition=definition;
        var errors=FoolPrototypeCatalog.Modules.Registry.Validate(new(){Cards=[definition]});
        if(errors.Count!=0)throw new InvalidDataException(string.Join("\n",errors));
    }
    private static TargetType ResolveTarget(ModularCardDefinition definition,int level)
    {
        if(definition.KeywordsAt(level).Contains("Unplayable"))return TargetType.None;
        var targets=definition.Effects.Where(e=>e.ActiveAt(level)&&e.Timing==EffectTiming.OnPlay).Select(e=>e.Target).ToHashSet();
        if(targets.Contains(EffectTarget.SelectedEnemy))return TargetType.AnyEnemy;
        if(targets.Contains(EffectTarget.SelectedAlly))return TargetType.AnyAlly;
        if(targets.Contains(EffectTarget.AllAllies))return TargetType.AllAllies;
        if(targets.Contains(EffectTarget.AllEnemies))return TargetType.AllEnemies;
        if(targets.Contains(EffectTarget.RandomEnemy))return TargetType.RandomEnemy;
        return TargetType.Self;
    }
    protected override HashSet<CardTag> CanonicalTags=>_definition.Tags.Where(t=>t is not ("Hang" or "Soul" or "SovereignBlade" or "Sadness")).Select(Enum.Parse<CardTag>).ToHashSet();
    public override IEnumerable<CardKeyword> CanonicalKeywords=>_definition.KeywordsAt(_workshopPreviewLevel??0).Select(Enum.Parse<CardKeyword>);
    internal ModularCardDefinition Definition=>_definition;
    public override int CanonicalStarCost=>(int)(_definition.StarCost?.At(_workshopPreviewLevel??0)??-1);
    public override bool HasStarCostX=>_definition.StarXCost;
    public override CardPoolModel Pool=>ModularRuntime.Pool(_definition.RewardPool);
    public override CardPoolModel VisualCardPool=>ModularRuntime.Pool(_definition.VisualPool);
    internal string? NativeOverlayPath =>
        CardArtPresentation.Native(_definition.SourceCard??_definition.Replaces) is { HasBuiltInOverlay: true } source
            ? source.OverlayPath : null;
    public override bool HasBuiltInOverlay => NativeOverlayPath is {} path && Godot.ResourceLoader.Exists(path,"PackedScene");
    public override string PortraitPath {
        get {if(CardArtPresentation.NativePath(_definition.Artwork?.NativeCard) is {} chosen)return chosen;if(HasScience)return R_MadScience_GetPortraitPath(Type);var original=Original?.PortraitPath??RemovedPortraitPath;
            return Godot.ResourceLoader.Exists(original)?original:Godot.ResourceLoader.Exists(Original?.BetaPortraitPath??"")?Original!.BetaPortraitPath:MissingPortraitPath;}
    }
    protected override string PortraitPngPath=>CardArtPresentation.NativePath(_definition.Artwork?.NativeCard)??Original?.PortraitPath??MissingPortraitPath;
    public override string BetaPortraitPath=>_definition.Artwork!=null?PortraitPath:Original is {} original && Godot.ResourceLoader.Exists(original.BetaPortraitPath)?original.BetaPortraitPath:PortraitPath;
    private string RemovedPortraitPath { get { var id=_definition.SourceCard??_definition.Replaces; if(id==null)return MissingPortraitPath; var path="res://images/atlases/card_atlas.sprites/"+_definition.VisualPool.ToLowerInvariant()+"/"+ModelId.Deserialize(id).Entry.ToLowerInvariant()+".tres"; return Godot.ResourceLoader.Exists(path)?path:MissingPortraitPath; } }
    internal CardModel? Original=>(_definition.SourceCard??_definition.Replaces) is {} id?ModelDb.GetByIdOrNull<CardModel>(ModelId.Deserialize(id)):null;
    public override int MaxUpgradeLevel=>_definition.MaximumUpgradeLevel??int.MaxValue;
    public override bool GainsBlock=>HasScience && Type==CardType.Skill || ActiveEffects.Any(e=>ModularPresentation.IsBlock(e.Template)||e.Template is "BlockPerMelody" or "Legacy099.Sacrifice") || RoleGainsBlock || ActiveEffects.Any(e=>BetterCards.Extensions.ActionExtensions.Get(e.Template)?.Module.Values.Any(v=>v.Kind==BetterCards.Extensions.ActionValueKind.Block)==true);
    public string DefinitionId=>_definition.Id;
    public string GeneratedDescription=>string.Join("\n",_definition.KeywordsAt(CurrentUpgradeLevel))+"\n"+ModularPresentation.LocalizeDescription(FoolPrototypeCatalog.Modules.Registry.Describe(_definition,CurrentUpgradeLevel));
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get{
            foreach(var effect in _definition.Effects){
                if(effect.Template.StartsWith("Role.")){foreach(var variable in RoleCanonicalVars(effect))yield return variable;continue;}
                foreach(var (parameter,number) in effect.Numbers){
                    var key=effect.InstanceId+"_"+parameter;
                    var calculatedBase=ModularPresentation.IsCalculated(effect.Template)&&effect.Template is not ("ShootPerMelody" or "DamagePerMelodyHits");
                    if(effect.Template.StartsWith("Hit.",StringComparison.Ordinal) && parameter=="Damage")
                        yield return new DamageVar(key,number.At(0),ValueProp.Move);
                    else if(!calculatedBase && (parameter is "amount" or "fatalAmount") && ModularPresentation.IsDamage(effect.Template))
                        yield return new ModuleDamageVar(key,number.At(0),ValueProp.Move|(ModularPresentation.IsArrowDamage(effect.Template)?ValueProp.FromArrow:0),effect);
                    else if(parameter=="amount" && ModularPresentation.IsBlock(effect.Template))yield return new BlockVar(key,number.At(0),ValueProp.Move);
                    else if(effect.Template=="DiscountPerEtherealPlayed" && parameter=="Energy")yield return new EnergyVar(key,(int)number.At(0));
                    else yield return new DynamicVar(key,number.At(0));
                }
                if(ModularPresentation.IsCalculated(effect.Template))yield return new ModuleResultVar(effect);
                if(BetterCards.Extensions.ActionExtensions.Get(effect.Template) is {} extension)
                    foreach(var value in extension.Module.Values)yield return new ExtensionResultVar(effect,extension.Module,value);
                if(effect.Template is "GrowingAimOnKill" or "GrowingAimOnShotKill")yield return new ModuleGrowthDisplayVar(effect);
            }
        }
    }
    protected override IEnumerable<string> ExtraRunAssetPaths=>
        MegaCrit.Sts2.Core.Nodes.Vfx.NWahVfx.AssetPaths
        .Concat(MegaCrit.Sts2.Core.Nodes.Vfx.NChoVfx.AssetPaths)
        .Concat(MegaCrit.Sts2.Core.Nodes.Vfx.NKiVfx.AssetPaths).Concat(RoleAssetPaths).Distinct();
    protected override void AfterDowngraded(){AccessTools.Field(typeof(CardModel),"<TargetType>k__BackingField").SetValue(this,ResolveTarget(_definition,CurrentUpgradeLevel));RoleAfterDowngraded();RestoreSpecialAdjustments();}
    protected override void OnUpgrade()
    {
        foreach(var k in _definition.KeywordsAt(CurrentUpgradeLevel-1).Except(_definition.KeywordsAt(CurrentUpgradeLevel)))RemoveKeyword(Enum.Parse<CardKeyword>(k));
        foreach(var k in _definition.KeywordsAt(CurrentUpgradeLevel).Except(_definition.KeywordsAt(CurrentUpgradeLevel-1)))AddKeyword(Enum.Parse<CardKeyword>(k));
        // The game marks a value as upgraded even when UpgradeValueBy receives zero.
        decimal Delta(LevelNumber n)=>n.At(CurrentUpgradeLevel)-n.At(CurrentUpgradeLevel-1);
        if(_definition.StarCost is {} stars && !HasStarCostX && Delta(stars)!=0)UpgradeStarCostBy((int)Delta(stars));
        var costDelta=(int)Delta(_definition.Cost);
        if(costDelta!=0)EnergyCost.UpgradeBy(costDelta);
        foreach(var effect in _definition.Effects)
        foreach(var (parameter,number) in effect.Numbers){
            var delta=Delta(number);
            if(delta!=0)DynamicVars[effect.InstanceId+"_"+parameter].UpgradeValueBy(delta);
        }
        AccessTools.Field(typeof(CardModel),"<TargetType>k__BackingField").SetValue(this,ResolveTarget(_definition,CurrentUpgradeLevel));
        RestoreSpecialAdjustments();
    }
    protected override async Task OnPlay(PlayerChoiceContext context,CardPlay play)
    {
        foreach(var tag in Tags.Where(t=>t is CardTag.Wah or CardTag.Cho or CardTag.Ki))await MegaCrit.Sts2.Core.Commands.MelodyCmd.PlayMelodyVfx(Owner.Creature,tag);
        var current=_definition with{Effects=_definition.Effects.Select(effect=>effect with{
            Numbers=effect.Numbers.ToDictionary(x=>x.Key,x=>new LevelNumber(DynamicVars[effect.InstanceId+"_"+x.Key].BaseValue))}).ToList()};
        await FoolPrototypeCatalog.Modules.Executor.Play(current,CurrentUpgradeLevel,new GameCombatPort(this,context,play));
    }
}
public sealed class BetterCardsFool_113_StrikeFool():FoolPrototypeCard(FoolPrototypeCatalog.Strike() with{Tags=["Strike"]});
public sealed class BetterCardsFool_113_DefendFool():FoolPrototypeCard(FoolPrototypeCatalog.Defend() with{Tags=["Defend"]});
public sealed class BetterCardsFool_113_Timber():FoolPrototypeCard(FoolPrototypeCatalog.Timber());

