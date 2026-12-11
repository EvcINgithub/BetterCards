using System.Security.Cryptography;
using System.Text;

namespace BetterCards.Core;

public sealed record RunConfigurationEnvelope(int SchemaVersion, string RunId, string ModId, string RuntimeVersion,
    string ConfigurationJson, string Sha256);

/// <summary>A run owns an immutable serialized definition. Combat state is deliberately not stored here.</summary>
public sealed class RunConfiguration
{
    private readonly RunConfigurationEnvelope _envelope;
    private RunConfiguration(RunConfigurationEnvelope envelope) => _envelope = envelope;
    public string RunId => _envelope.RunId;
    // The envelope checksum still authenticates the entire serialized payload, including artwork.
    // Gameplay matching is deliberately independent of presentation and historical catalog metadata.
    private string? _fingerprint;
    public string Fingerprint => _fingerprint??=GameplayFingerprint(Read());
    public static string GameplayFingerprint(CardConfiguration configuration) => Digest(ConfigurationJson.Write(configuration with {
        RuntimeVersion=CardConfiguration.CurrentRuntime, RuleVersion="0.114", RequiredSpecialCards=null, Cards=configuration.Cards.Select(c=>c with {Artwork=null}).ToList()
    }));
    // Always return a new graph: editors cannot mutate the active run by sharing a List/Dictionary.
    public CardConfiguration Read() => ConfigurationJson.Read<CardConfiguration>(_envelope.ConfigurationJson);
    public string Save() => ConfigurationJson.Write(_envelope);

    public static RunConfiguration Start(string runId, CardConfiguration draft, ModuleRegistry registry)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(runId);
        EnsureValid(draft, registry);
        draft = draft with { RuntimeVersion = CardConfiguration.CurrentRuntime };
        var payload = ConfigurationJson.Write(draft);
        return new(new(1, runId, "BetterCards", draft.RuntimeVersion, payload, Digest(payload)));
    }

    public static RunConfiguration Restore(string saved, string expectedRunId, bool modEnabled, ModuleRegistry registry)
    {
        if (!modEnabled) throw new InvalidDataException("BetterCards is disabled; this mod run is invalid.");
        var e = ConfigurationJson.Read<RunConfigurationEnvelope>(saved);
        if (e.SchemaVersion != 1 || e.ModId != "BetterCards" || e.RuntimeVersion != CardConfiguration.CurrentRuntime || e.RunId != expectedRunId)
            throw new InvalidDataException("Run identity or runtime mismatch.");
        if (e.ConfigurationJson is null || e.Sha256 != Digest(e.ConfigurationJson)) throw new InvalidDataException("Corrupt run configuration.");
        var config = ConfigurationJson.Read<CardConfiguration>(e.ConfigurationJson);
        if (config.RuntimeVersion != e.RuntimeVersion) throw new InvalidDataException("Envelope/configuration mismatch.");
        EnsureValid(config, registry);
        return new(e);
    }

    public void Replace(CardConfiguration _) => throw new InvalidOperationException("The active run configuration cannot be replaced. Start a new run.");
    private static string Digest(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    private static void EnsureValid(CardConfiguration config, ModuleRegistry registry)
    {
        var errors = registry.Validate(config);
        if (errors.Count != 0) throw new InvalidDataException(string.Join("\n", errors));
    }
}
