using BetterCards.Core;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BetterCards.Modular;

// Each template names its state explicitly: current native states and isolated legacy states
// coexist without dispatching whole native cards. Emotion-linked states use modular identities.
internal static class FoolPowerTemplates
{
    internal static readonly Dictionary<string,Type> PowerTypes=new();
    internal static void Register(ModuleRegistry registry, EffectExecutor executor)
    {
        Add<BetterCardsFool_114_TunePower>("TunePower",registry,executor);
        Add<TunePower>("Tune115",registry,executor);
        Add<BetterCardsFool_114_KiVersePower>("KiVersePower",registry,executor);
        Add<KiVersePower>("KiVerse115",registry,executor);
        Add<MythicFormPower>("MythicFormPower",registry,executor);
        Add<QuietusPower>("QuietusPower",registry,executor);
        Add<EnsemblePower>("EnsemblePower",registry,executor);
        Add<ArcheryPower>("ArcheryPower",registry,executor);
        Add<HiddenRootsPower>("HiddenRootsPower",registry,executor);
        Add<SongPathPower>("SongPathPower",registry,executor);
        Add<BetterCardsFool_114_ViolentChordPower>("ViolentChordPower",registry,executor);
        Add<ViolentChordPower>("ViolentChord115",registry,executor);
        Add<SimpletonPower>("SimpletonPower",registry,executor);
        Add<BetterCardsFool_114_YahPower>("YahPower",registry,executor);
        Add<YahPower>("Yah115",registry,executor);
        Add<SerratedArrowsPower>("SerratedArrowsPower",registry,executor);
        Add<MotifPower>("MotifPower",registry,executor);
        Add<LostLutePower>("LostLutePower",registry,executor);
        Add<HoningPower>("HoningPower",registry,executor);
        Add<CoveringFirePower>("CoveringFirePower",registry,executor);
        Add<AimPower>("AimPower",registry,executor);
        Add<StretchPower>("StretchPower",registry,executor);
        Add<ChoBarbsPower>("ChoBarbsPower",registry,executor);
        Add<CompostPower>("CompostPower",registry,executor);
        Add<EncorePower>("EncorePower",registry,executor);
        Add<ExplosiveArrowsPower>("ExplosiveArrowsPower",registry,executor);
        Add<EnergyNextTurnPower>("EnergyNextTurnPower",registry,executor);
        Add<DrawCardsNextTurnPower>("DrawCardsNextTurnPower",registry,executor);
        Add<LullabyPower>("LullabyPower",registry,executor);
        Add<BetterCardsFool_113_AllIsWellPower>("LegacyAllIsWell",registry,executor);
        Add<BetterCardsFool_113_EcstasyPower>("LegacyEcstasy",registry,executor);
        Add<BetterCardsFool_113_KiVersePower>("LegacyKiVerse",registry,executor);
        Add<BetterCardsFool_113_QuietusPower>("LegacyQuietus",registry,executor);
        AddTarget<WeakPower>("WeakPower",registry,executor);
        AddTarget<VulnerablePower>("VulnerablePower",registry,executor);
        AddTarget<DislikeYouPower>("DislikeYouPower",registry,executor);
        AddTarget<VigorPower>("VigorPower",registry,executor);
        AddTarget<StretchPower>("StretchPower",registry,executor);
        Add<BetterCardsFool_113_TunePower>("LegacyTune",registry,executor);
        Add<BetterCardsFool_113_EnsemblePower>("LegacyEnsemble",registry,executor);
    }

    private static void AddTarget<T>(string name,ModuleRegistry registry,EffectExecutor executor) where T:PowerModel,new()
    {
        var id="Apply."+name;
        PowerTypes[id]=typeof(T);
        registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.SelectedEnemy,EffectTarget.SelectedAlly,EffectTarget.AllAllies,EffectTarget.Self},[new("amount",0,int.MaxValue)],(e,l)=>$"使{e.Target}获得 {e.Numbers["amount"].At(l)} 层 {name}。"));
        executor.Register(id,(e,l,p,c)=>p is GameCombatPort game?game.ApplyPower<T>(e.Target,e.Numbers["amount"].At(l),c):throw new InvalidOperationException("Game adapter required."));
    }
    private static void Add<T>(string name, ModuleRegistry registry, EffectExecutor executor) where T : PowerModel,new()
    {
        var id="ApplySelf."+name;
        PowerTypes[id]=typeof(T);
        registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self},[new("amount",0,int.MaxValue)],
            (e,l)=>$"获得 {e.Numbers["amount"].At(l)} 层 {name}。"));
        executor.Register(id,(e,l,p,c)=>p is GameCombatPort game
            ? game.ApplySelfPower<T>(e.Numbers["amount"].At(l),c)
            : throw new InvalidOperationException("This original power template requires the game combat adapter."));
    }
}



