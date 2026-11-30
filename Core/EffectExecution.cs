namespace BetterCards.Core;

public sealed record DamageOutcome(bool CausedEligibleFatal);

/// <summary>Adapter boundary. The game implementation must retain the real CardPlay and game RNG.</summary>
public interface ICombatPort
{
    void SetExecutingEffect(EffectDefinition? effect) {}
    bool CanContinue { get; }
    bool HasLegalTarget(EffectTarget target);
    Task<DamageOutcome> Damage(EffectTarget target, decimal amount, int hits, CancellationToken cancellation);
    Task GainBlock(EffectTarget target, decimal amount, CancellationToken cancellation);
    Task Draw(int count, CancellationToken cancellation);
    Task GainEnergy(int count, CancellationToken cancellation);
}

public sealed class EffectExecutor
{
    private readonly Dictionary<string, Func<EffectDefinition, int, ICombatPort, CancellationToken, Task>> _handlers = new(StringComparer.Ordinal);
    public void Register(string template, Func<EffectDefinition, int, ICombatPort, CancellationToken, Task> handler)
    {
        if (!_handlers.TryAdd(template, handler)) throw new InvalidOperationException($"Duplicate executor {template}.");
    }
    public bool Supports(string template) => _handlers.ContainsKey(template);

    public async Task Play(ModularCardDefinition card, int level, ICombatPort port, CancellationToken cancellation = default)
    {
        card.CheckLevel(level);
        // Resolve all handlers before the first side effect, never fail halfway because a later template is unknown.
        var steps = card.Effects.Where(x => x.Timing == EffectTiming.OnPlay && x.ActiveAt(level)).Select(x =>
            (Effect: x, Handler: _handlers.TryGetValue(x.Template, out var handler) ? handler :
                throw new InvalidDataException($"No executor for {x.Template}."))).ToArray();
        foreach (var (effect, handler) in steps)
        {
            cancellation.ThrowIfCancellationRequested();
            if (!port.CanContinue) break;
            if (!port.HasLegalTarget(effect.Target)) continue;
            port.SetExecutingEffect(effect);
            try { await handler(effect, level, port, cancellation); }
            finally { port.SetExecutingEffect(null); }
        }
    }
}

public static class BasicTemplates
{
    public static (ModuleRegistry Registry, EffectExecutor Executor) Create()
    {
        var registry = new ModuleRegistry();
        var executor = new EffectExecutor();
        var enemy = new HashSet<EffectTarget> { EffectTarget.SelectedEnemy, EffectTarget.AllEnemies, EffectTarget.RandomEnemy };
        var friendly = new HashSet<EffectTarget> { EffectTarget.Self, EffectTarget.SelectedAlly, EffectTarget.AllAllies };
        var self = new HashSet<EffectTarget> { EffectTarget.Self };
        decimal N(EffectDefinition e, int level, string key) => e.Numbers[key].At(level);
        registry.Register(new("Damage", EffectTiming.OnPlay, enemy,
            [new("amount",0,int.MaxValue),new("hits",1,999)],
            (e,l) => $"对{Target(e.Target)}造成 {N(e,l,"amount")} 点伤害，共 {N(e,l,"hits")} 次。"));
        executor.Register("Damage", async (e,l,p,c) => { await p.Damage(e.Target,N(e,l,"amount"),checked((int)N(e,l,"hits")),c); });
        registry.Register(new("GainBlock", EffectTiming.OnPlay, friendly, [new("amount",0,int.MaxValue)],
            (e,l) => $"使{Target(e.Target)}获得 {N(e,l,"amount")} 点格挡。"));
        executor.Register("GainBlock", (e,l,p,c) => p.GainBlock(e.Target,N(e,l,"amount"),c));
        registry.Register(new("Draw", EffectTiming.OnPlay, self,[new("count",0,999)],
            (e,l) => $"抽 {N(e,l,"count")} 张牌。"));
        executor.Register("Draw", (e,l,p,c) => p.Draw(checked((int)N(e,l,"count")),c));
        registry.Register(new("GainEnergy", EffectTiming.OnPlay, self,[new("amount",0,999)],
            (e,l) => $"获得 {N(e,l,"amount")} 点能量。"));
        executor.Register("GainEnergy", (e,l,p,c) => p.GainEnergy(checked((int)N(e,l,"amount")),c));
        // Timber is a closed original template, not a generic condition containing arbitrary nested effects.
        registry.Register(new("TimberFatalSweep", EffectTiming.OnPlay,
            new HashSet<EffectTarget> { EffectTarget.SelectedEnemy },[new("amount",0,int.MaxValue),new("fatalAmount",0,int.MaxValue)],
            (e,l) => $"造成 {N(e,l,"amount")} 点伤害。如果这次伤害击杀目标，对所有敌人造成 {N(e,l,"fatalAmount")} 点伤害。"));
        executor.Register("TimberFatalSweep", async (e,l,p,c) =>
        {
            var outcome = await p.Damage(e.Target,N(e,l,"amount"),1,c);
            if (outcome.CausedEligibleFatal && p.CanContinue && p.HasLegalTarget(EffectTarget.AllEnemies))
                await p.Damage(EffectTarget.AllEnemies,N(e,l,"fatalAmount"),1,c);
        });
        return (registry,executor);
    }
    private static string Target(EffectTarget t) => t switch
    {
        EffectTarget.Self => "自身", EffectTarget.SelectedEnemy => "选定敌人", EffectTarget.AllEnemies => "所有敌人",
        EffectTarget.RandomEnemy => "随机敌人", EffectTarget.SelectedAlly => "选定队友", EffectTarget.AllAllies => "所有队友",
        _ => throw new ArgumentOutOfRangeException(nameof(t))
    };
}

