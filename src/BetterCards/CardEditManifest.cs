using System.Text.Json;
using System.Text.Json.Serialization;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace BetterCards;

public sealed class CardEditManifest
{
    public const int CurrentSchemaVersion = 1;

    public int SchemaVersion { get; init; } = CurrentSchemaVersion;
    public List<CardEdit> Cards { get; init; } = [];
    public List<CustomCardDefinition> CustomCards { get; init; } = [];

    public static CardEditManifest Empty() => new();
}

public sealed class CardEdit
{
    public required string CardId { get; init; }
    public int? Cost { get; init; }
    public string? Name { get; init; }
    public string? Rarity { get; init; }
    public string? ColorPoolId { get; init; }
    public List<string> AddedKeywords { get; init; } = [];
    public List<string> RemovedKeywords { get; init; } = [];
    public List<MechanicParameter> Mechanics { get; init; } = [];
    public List<CardEffectModule> Effects { get; init; } = [];
}

public sealed class CardEffectModule
{
    public const string OnPlayTrigger = "OnPlay";
    public const string CopySelfToDiscardEffect = "CopySelfToDiscard";
    public const string DrawCardsEffect = "DrawCards";
    public const string GainBlockEffect = "GainBlock";
    public const string GainEnergyEffect = "GainEnergy";
    public const string DealDamageEffect = "DealDamage";
    public const string ApplyWeakEffect = "ApplyWeak";
    public const string ApplyVulnerableEffect = "ApplyVulnerable";
    public const string ApplyPoisonEffect = "ApplyPoison";
    public const string HealSelfEffect = "HealSelf";
    public const string LoseHpSelfEffect = "LoseHpSelf";
    public const string ApplyFrailEffect = "ApplyFrail";
    public const string GainStrengthEffect = "GainStrength";
    public const string GainDexterityEffect = "GainDexterity";
    public const string GainFocusEffect = "GainFocus";
    public const string GainMaxHpEffect = "GainMaxHp";

    public required string Trigger { get; init; }
    public required string Effect { get; init; }
    public int Count { get; init; } = 1;
}
public sealed class CustomCardDefinition
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public int Cost { get; init; }
    public List<MechanicParameter> Mechanics { get; init; } = [];
    public List<CardEffectModule> Effects { get; init; } = [];
}

public sealed class MechanicParameter
{
    public required string MechanicId { get; init; }
    public Dictionary<string, decimal> Values { get; init; } = new(StringComparer.Ordinal);
}

public sealed record ManifestIssue(string Path, string Message);

public static class CardEditManifestStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "BetterCards",
        "card-edits.json");

    public static IReadOnlyList<ManifestIssue> Validate(CardEditManifest manifest)
    {
        var issues = new List<ManifestIssue>();
        if (manifest.SchemaVersion != CardEditManifest.CurrentSchemaVersion)
            issues.Add(new("schemaVersion", $"Unsupported schema version {manifest.SchemaVersion}."));

        var seenOriginals = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < manifest.Cards.Count; i++)
        {
            var card = manifest.Cards[i];
            var path = $"cards[{i}]";
            if (string.IsNullOrWhiteSpace(card.CardId))
                issues.Add(new($"{path}.cardId", "Card id is required."));
            else if (!seenOriginals.Add(card.CardId))
                issues.Add(new($"{path}.cardId", $"Duplicate card id '{card.CardId}'."));
            if (card.Cost is < 0 or > 99)
                issues.Add(new($"{path}.cost", "Cost must be between 0 and 99."));
            if (card.Rarity is not null && (!Enum.TryParse<CardRarity>(card.Rarity, out var rarity) || !Enum.IsDefined(rarity)))
                issues.Add(new($"{path}.rarity", $"Unknown rarity '{card.Rarity}'."));
            ValidateMechanics(card.Mechanics, path, issues);
            ValidateKeywords(card, path, issues);
            ValidateEffects(card.Effects, path, issues);
        }

        var seenCustom = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < manifest.CustomCards.Count; i++)
        {
            var card = manifest.CustomCards[i];
            var path = $"customCards[{i}]";
            if (string.IsNullOrWhiteSpace(card.Id))
                issues.Add(new($"{path}.id", "Custom card id is required."));
            else if (!seenCustom.Add(card.Id))
                issues.Add(new($"{path}.id", $"Duplicate custom card id '{card.Id}'."));
            if (string.IsNullOrWhiteSpace(card.Name))
                issues.Add(new($"{path}.name", "Custom card name is required."));
            if (card.Cost is < 0 or > 99)
                issues.Add(new($"{path}.cost", "Cost must be between 0 and 99."));
            ValidateMechanics(card.Mechanics, path, issues);
        }
        return issues;
    }

    public static CardEditManifest Load(string path)
    {
        using var stream = File.OpenRead(path);
        var manifest = JsonSerializer.Deserialize<CardEditManifest>(stream, JsonOptions)
            ?? throw new InvalidDataException("Manifest is empty.");
        var issues = Validate(manifest);
        if (issues.Count > 0)
            throw new InvalidDataException(string.Join(Environment.NewLine, issues.Select(i => $"{i.Path}: {i.Message}")));
        return manifest;
    }

    public static void Save(string path, CardEditManifest manifest)
    {
        var issues = Validate(manifest);
        if (issues.Count > 0)
            throw new InvalidDataException(string.Join(Environment.NewLine, issues.Select(i => $"{i.Path}: {i.Message}")));
        var fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        var temporaryPath = fullPath + ".tmp";
        using (var stream = File.Create(temporaryPath))
            JsonSerializer.Serialize(stream, manifest, JsonOptions);
        File.Move(temporaryPath, fullPath, overwrite: true);
    }


    private static void ValidateEffects(List<CardEffectModule> effects, string path, List<ManifestIssue> issues)
    {
        for (var i = 0; i < effects.Count; i++)
        {
            var effect = effects[i];
            if (effect.Trigger != CardEffectModule.OnPlayTrigger)
                issues.Add(new($"{path}.effects[{i}].trigger", $"Unsupported trigger '{effect.Trigger}'."));
            if (effect.Effect is not (CardEffectModule.CopySelfToDiscardEffect or CardEffectModule.DrawCardsEffect or CardEffectModule.GainBlockEffect or CardEffectModule.GainEnergyEffect or CardEffectModule.DealDamageEffect or CardEffectModule.ApplyWeakEffect or CardEffectModule.ApplyVulnerableEffect or CardEffectModule.ApplyPoisonEffect or CardEffectModule.HealSelfEffect or CardEffectModule.LoseHpSelfEffect or CardEffectModule.ApplyFrailEffect or CardEffectModule.GainStrengthEffect or CardEffectModule.GainDexterityEffect or CardEffectModule.GainFocusEffect or CardEffectModule.GainMaxHpEffect))
                issues.Add(new($"{path}.effects[{i}].effect", $"Unsupported effect module '{effect.Effect}'."));
            if (effect.Count is < 1 or > 99)
                issues.Add(new($"{path}.effects[{i}].count", "Amount must be between 1 and 99."));
        }
    }
    private static void ValidateKeywords(CardEdit card, string path, List<ManifestIssue> issues)
    {
        var added = new HashSet<string>(StringComparer.Ordinal);
        foreach (var keyword in card.AddedKeywords)
        {
            if (!Enum.TryParse<CardKeyword>(keyword, out var parsed) || !Enum.IsDefined(parsed) || parsed == CardKeyword.None)
                issues.Add(new($"{path}.addedKeywords", $"Unknown keyword '{keyword}'."));
            if (!added.Add(keyword))
                issues.Add(new($"{path}.addedKeywords", $"Duplicate keyword '{keyword}'."));
        }
        var removed = new HashSet<string>(StringComparer.Ordinal);
        foreach (var keyword in card.RemovedKeywords)
        {
            if (!Enum.TryParse<CardKeyword>(keyword, out var parsed) || !Enum.IsDefined(parsed) || parsed == CardKeyword.None)
                issues.Add(new($"{path}.removedKeywords", $"Unknown keyword '{keyword}'."));
            if (!removed.Add(keyword))
                issues.Add(new($"{path}.removedKeywords", $"Duplicate keyword '{keyword}'."));
            if (added.Contains(keyword))
                issues.Add(new($"{path}.keywords", $"Keyword '{keyword}' cannot be both added and removed."));
        }
    }
    private static void ValidateMechanics(List<MechanicParameter> mechanics, string path, List<ManifestIssue> issues)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < mechanics.Count; i++)
        {
            var mechanic = mechanics[i];
            if (string.IsNullOrWhiteSpace(mechanic.MechanicId))
                issues.Add(new($"{path}.mechanics[{i}].mechanicId", "Mechanic id is required."));
            else if (!seen.Add(mechanic.MechanicId))
                issues.Add(new($"{path}.mechanics[{i}].mechanicId", $"Duplicate mechanic '{mechanic.MechanicId}'."));
            foreach (var (name, value) in mechanic.Values)
                if (string.IsNullOrWhiteSpace(name) || value is < -9999 or > 9999)
                    issues.Add(new($"{path}.mechanics[{i}].values.{name}", "Parameter name is required and value must be between -9999 and 9999."));
        }
    }
}









