using System.Text.Json;
using System.Text.Json.Serialization;

namespace BetterCards.Core;

public enum EffectTarget { Self, SelectedEnemy, AllEnemies, RandomEnemy, SelectedAlly, AllAllies }
public enum EffectTiming { OnPlay, OnDraw, OnDiscard, OnExhaust, OnRetain, Persistent, CardRule }

// Stored on each action so partial card/profile copies retain their exact dependencies.
public sealed record ExtensionDependency(string Id, string Version, int ApiVersion, string Sha256);

public sealed record LevelNumber(decimal Base, decimal PerLevel = 0, decimal? Minimum = null, decimal? Maximum = null)
{
    public decimal At(int level)
    {
        if (level < 0) throw new ArgumentOutOfRangeException(nameof(level));
        var value = checked(Base + PerLevel * level);
        if (Minimum is decimal min) value = Math.Max(min, value);
        if (Maximum is decimal max) value = Math.Min(max, value);
        return value;
    }
}

public sealed record EffectDefinition
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ExtensionDependency? Extension { get; init; }
    public required string InstanceId { get; init; }
    public required string Template { get; init; }
    public EffectTiming Timing { get; init; }
    public EffectTarget Target { get; init; }
    public int FromLevel { get; init; }
    public int? ThroughLevel { get; init; }
    public Dictionary<string, LevelNumber> Numbers { get; init; } = new(StringComparer.Ordinal);
    public bool ActiveAt(int level) => level >= FromLevel && (ThroughLevel is null || level <= ThroughLevel);
}

public sealed record KeywordChange(int FromLevel, string Keyword, bool Add);

// Artwork is presentation only; it must never change SourceCard's gameplay family.
public sealed record CardArtwork(string? Asset = null, string? NativeCard = null)
{
    public static bool ValidAsset(string value)=>System.Text.RegularExpressions.Regex.IsMatch(value,@"\A[a-f0-9]{64}\.png\z");
    public bool IsValid => Asset is {} asset ? NativeCard==null && ValidAsset(asset) :
        NativeCard is {} native && System.Text.RegularExpressions.Regex.IsMatch(native,@"\ACARD\.[A-Z0-9_]+\z") && !native.StartsWith("CARD.BETTER_CARDS_");
}

public sealed record ModularCardDefinition
{
    public required string Id { get; init; }
    public string? Replaces { get; init; }
    // Optional reference for art and intrinsic card-family interactions; never a replacement mapping.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? SourceCard {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CardArtwork? Artwork {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? StartingCopies {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public bool? RewardEligible {get;init;}
    public required string Name { get; init; }
    public required string CardType { get; init; }
    public required string Rarity { get; init; }
    public required string VisualPool { get; init; }
    public required string RewardPool { get; init; }
    public LevelNumber Cost { get; init; } = new(1, Minimum: 0);
    public bool XCost { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LevelNumber? StarCost {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool StarXCost {get;init;}
    // Null means practically unlimited, not a boolean "upgraded" state.
    public int? MaximumUpgradeLevel { get; init; } = 1;
    public List<string> Keywords { get; init; } = [];
    public List<string> Tags { get; init; } = [];
    public List<KeywordChange> KeywordChanges { get; init; } = [];
    public List<EffectDefinition> Effects { get; init; } = [];

    public IReadOnlySet<string> KeywordsAt(int level)
    {
        CheckLevel(level);
        var result = Keywords.ToHashSet(StringComparer.Ordinal);
        foreach (var change in KeywordChanges.OrderBy(x => x.FromLevel).Where(x => x.FromLevel <= level))
            if (change.Add) result.Add(change.Keyword); else result.Remove(change.Keyword);
        return result;
    }

    public void CheckLevel(int level)
    {
        if (level < 0 || MaximumUpgradeLevel is int max && level > max)
            throw new ArgumentOutOfRangeException(nameof(level));
    }
}

public sealed record CardConfiguration
{
    public int SchemaVersion { get; init; } = 2;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Scope {get;init;}
    public string RuleVersion { get; init; } = "0.113";
    public const string CurrentRuntime = "0.115.0";
    public string RuntimeVersion { get; init; } = CurrentRuntime;
    // Explicitly adopted special cards outside this profile's standard coverage.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string[]? RequiredSpecialCards {get;init;}
    public List<ModularCardDefinition> Cards { get; init; } = [];
}

public static class ConfigurationJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);
    public static T Read<T>(string text) => JsonSerializer.Deserialize<T>(text, Options)
        ?? throw new InvalidDataException("Empty configuration.");
}

