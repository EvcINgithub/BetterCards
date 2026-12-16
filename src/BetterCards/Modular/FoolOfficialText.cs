using BetterCards.Core;
using MegaCrit.Sts2.Core.Localization;

namespace BetterCards.Modular;

// Bind the installed game's localization to the modular card's live values. No translated
// sentences are stored here. Native formatters handle upgrades, icons and combat-only text.
internal static class FoolOfficialText
{
    private sealed record Binding(ModularCardDefinition Definition,(string Native,string Module)[] Variables);
    private static readonly Dictionary<string,Binding> Originals=new();
    internal static void Initialize(CardConfiguration preset)
    {
        Originals.Clear();
        foreach(var card in preset.Cards)
            if(card.Replaces is {} id && id.StartsWith("CARD.",StringComparison.Ordinal) && Bindings(id[5..]) is {} variables)
                Originals[id]=new(card,variables);
    }

    // A custom card can also use the native Compost action without the rest of the original card.
    internal static string? Compost(string instanceId) =>
        NativeText("COMPOST")?.Replace("{Energy:","{"+instanceId+"_amount_energyIcon:");

    private static string? NativeText(string entry)
    {
        var table=LocManager.Instance?.GetTable("cards");
        var key=entry+".description";
        return table?.HasEntry(key)==true?table.GetRawText(key):null;
    }

    internal static string? Description(FoolPrototypeCard card)
    {
        var definition=card.Definition;
        var source=definition.SourceCard??definition.Replaces;
        if(source==null || !Originals.TryGetValue(source,out var original))return null;
        if(!ModularRuntime.Uses115Rules && source is not ("CARD.DISLIKE_YOU" or "CARD.COMPOST"))return null;
        var entry=source[5..];
        var bindings=original.Variables;
        if(!Matches(definition,original.Definition,bindings))return null;
        if(NativeText(entry) is not {} text)return null;
        foreach(var (native,module) in bindings){
            var variable=module.EndsWith("_energyIcon",StringComparison.Ordinal)?module[..^"_energyIcon".Length]:module;
            if(!card.DynamicVars.ContainsKey(variable))return null;
            text=text.Replace("{"+native+":","{"+module+":").Replace("{"+native+"}","{"+module+"}");
        }
        return text;
    }

    // A native description can include literal counts and conditional clauses. Only parameters
    // represented directly by a native variable can change without invalidating that text.
    private static bool Matches(ModularCardDefinition card,ModularCardDefinition original,(string Native,string Module)[] bindings)
    {
        if(card.Effects.Count!=original.Effects.Count)return false;
        for(int i=0;i<card.Effects.Count;i++){
            var effect=card.Effects[i];
            var expected=original.Effects[i];
            if(effect.Template!=expected.Template || effect.Target!=expected.Target || effect.Timing!=expected.Timing
                || effect.FromLevel!=expected.FromLevel || effect.ThroughLevel!=expected.ThroughLevel
                || effect.InstanceId!=expected.InstanceId || effect.Numbers.Count!=expected.Numbers.Count)return false;
            foreach(var (name,number) in effect.Numbers){
                if(!expected.Numbers.TryGetValue(name,out var baseline))return false;
                if(number==baseline)continue;
                // Cho Limbs has two independently editable block gains but one native token.
                if(original.Replaces=="CARD.CHO_LIMBS")return false;
                var key=effect.InstanceId+"_"+name;
                if(!bindings.Any(pair=>pair.Module==key || pair.Module==key+"_energyIcon"))return false;
            }
        }
        return true;
    }

    private static (string Native,string Module)[]? Bindings(string entry)=>entry switch {
        "ALL_IS_WELL" => [("AllIsWellPower","effect1_amount")],
        "ANGUISH" or "WAH_SYMPHONY" => [("CalculatedDamage","effect1_result"),("ExtraDamage","effect1_perCard")],
        "ARCHERY" or "BRACE" or "NOCK" => [("AimPower","effect1_amount")],
        "ARROW_STAB" => [("Damage","effect1_amount"),("AimPower","effect2_amount")],
        "BLOSSOM_SHOT" or "CODA" or "DIVINE_SHOT" or "FOOLISH_SHOT" or "MOURNING_BLOW" or "QUICK_SHOT" or "RAIN_SHOT" or "REPEAT_SHOT" or "SKY_SHOT" or "STRIKE_FOOL" or "THE_SHOT" or "WAH_BLAST" or "WAH_HAMMER" or "WAH_SWEEP" or "TWIN_SHOT" => [("Damage","effect1_amount")],
        "BLOT_OUT_THE_SKY" or "FLORESCENCE" or "HONING" or "LOCKED_IN" or "LOST_LUTE" or "MYTHIC_FORM" or "QUIETUS" or "RECALL" or "SADNESS" => [],
        "BOUNCE" or "YOGA" => [("StretchPower","effect1_amount")],
        "BOW_SMACK" => [("Damage","effect1_amount"),("Energy","effect1_energy_energyIcon")],
        "BRIGHTEN_UP" or "SELF_DEPRECATE" => [("Sadness","effect1_count"),("Joy","effect2_count")],
        "CHO_BARBS" => [("Block","effect1_amount"),("ChoBarbsPower","effect2_amount")],
        "CHO_CHORUS" or "CHO_FIRM" or "CHO_KI" or "CHO_LIMBS" or "DEFEND_FOOL" or "GROWTH" or "WHISTLING_ARROWS" => [("Block","effect1_amount")],
        "CHO_READY" => [("Block","effect1_amount"),("AimPower","effect2_amount")],
        "COMPOST" or "KI_REST" => [("Energy","effect1_amount_energyIcon")],
        "COVERING_FIRE" => [("CoveringFirePower","effect1_amount")],
        "DEEP_STRETCH" => [("StretchPower","effect1_amount"),("Cards","effect2_count")],
        "DISLIKE_YOU" => [("Damage","effect1_amount"),("DislikeYouPower","effect2_amount")],
        "ECSTASY" or "ENSEMBLE" => [("Cards","effect1_amount")],
        "ENCORE" => [("Energy","effect1_amount_energyIcon"),("Cards","effect2_count"),("EncorePower","effect3_amount")],
        "ENNUI" => [("EnnuiPower","effect1_amount")],
        "ENRAPTURE" => [("VigorPower","effect1_amount"),("StretchPower","effect2_amount")],
        "EPIC_RETRIEVAL" or "KI_WHIP" => [("Damage","effect1_amount"),("Energy","effect2_amount_energyIcon")],
        "EXPLOSIVE_ARROWS" => [("ExplosiveArrowsPower","effect1_amount")],
        "HARMONIC_SHIELD" => [("Block","block_amount"),("CalculatedBlockGains","block_result")],
        "HEAVY_SHOT" => [("Damage","effect1_amount"),("AimMultiplier","effect1_multiplier")],
        "HIDDEN_ROOTS" => [("HiddenRootsPower","effect1_amount")],
        "HOBBLING_SHOT" or "NAIL" => [("Damage","effect1_amount"),("Power","effect1_power")],
        "JEST" => [("Block","effect1_amount"),("Cards","effect2_count")],
        "JOY" => [("Energy","effect1_amount_energyIcon"),("Cards","effect2_count")],
        "KI_CHANT" or "RUMMAGE" or "WREST" => [("Cards","effect1_count")],
        "KI_HOP" or "TRICK_SHOT" => [("Damage","effect1_amount"),("Cards","effect1_count")],
        "KI_VERSE" => [("KiVersePower","power_amount")],
        "LULLABY" => [("LullabyPower","effect1_amount")],
        "MELODIC_SHOT" or "RHYTHM_STRIKE" => [("Damage","effect1_amount"),("CalculatedHits","effect1_result")],
        "MOTIF" => [("MotifPower","effect1_amount")],
        "PUNCH_OF_JOY" or "SORROWFUL_STRIKE" => [("Damage","effect1_amount"),("Cards","effect2_count")],
        "QUIVER" => [("Repeat","effect1_count")],
        "SERRATED_ARROWS" => [("SerratedArrowsPower","effect1_amount")],
        "SHOW_OFF" => [("AimPower","effect1_grownAmount"),("ShowOffPower","effect1_growth")],
        "SIMPLETON" => [("SimpletonPower","effect1_amount")],
        "SONG_PATH" => [("SongPathPower","effect1_amount")],
        "STEADY_CADENCE" => [("CalculatedCards","effect2_result")],
        "TIMBER" => [("Damage","effect1_amount"),("OnKillDamage","effect1_fatalAmount")],
        "TUNE" => [("TunePower","power_amount")],
        "UPROOT" => [("VulnerablePower","effect1_amount")],
        "VIOLENT_CHORD" => [("ViolentChordPower","power_amount")],
        "VITRIOL" => [("WeakPower","effect1_amount"),("Cards","effect2_count")],
        "WAH_CHO" => [("Block","effect1_amount"),("Damage","effect2_amount")],
        "WAH_CHO_KI" => [("Damage","effect1_amount"),("Block","effect2_amount"),("Cards","effect3_count")],
        "WAH_KI" => [("Damage","effect1_amount"),("HitCount","effect1_hits")],
        "WAH_TOUCH" => [("Damage","effect1_amount"),("VulnerablePower","effect2_amount")],
        "YAH" => [("Energy","power_amount_energyIcon")],
        "OPTIMISM" => [("Cards","effect1_perCard")],
        _=>null
    };
}