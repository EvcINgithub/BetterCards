using System.Collections.ObjectModel;
using BetterCards.Core;
using BetterCards.Modular;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace BetterCards.Extensions;

/// <summary>Immutable snapshot, without mutable game objects or RNG. Preview callbacks must be pure.</summary>
public sealed record ActionValueContext
{
    public bool InCombat { get; init; }
    public int UpgradeLevel { get; init; }
    public int HandCount { get; init; }
    public int DrawPileCount { get; init; }
    public int DiscardPileCount { get; init; }
    public int ExhaustPileCount { get; init; }
    public decimal PlayerBlock { get; init; }
    public decimal PlayerHealth { get; init; }
    public bool HasTarget { get; init; }
    public decimal TargetBlock { get; init; }
    public decimal TargetHealth { get; init; }
    public IReadOnlyDictionary<string,decimal> Numbers { get; init; } = new ReadOnlyDictionary<string,decimal>(new Dictionary<string,decimal>());
    public decimal Number(string name)=>Numbers.TryGetValue(name,out var n)?n:throw new ArgumentException("未知参数："+name);

    internal static ActionValueContext Capture(CardModel card,EffectDefinition effect,int level,Creature? target, bool preview)
    {
        var active=card.IsMutable&&card.Owner?.PlayerCombatState!=null;
        int Count(PileType pile)=>active?pile.GetPile(card.Owner!).Cards.Count:0;
        var hand=Count(PileType.Hand);
        // A normal card leaves hand before OnPlay. Preview the count at that same point.
        if(preview&&active&&PileType.Hand.GetPile(card.Owner!).Cards.Contains(card))hand--;
        return new(){InCombat=active,UpgradeLevel=level,HandCount=hand,DrawPileCount=Count(PileType.Draw),DiscardPileCount=Count(PileType.Discard),ExhaustPileCount=Count(PileType.Exhaust),
            PlayerBlock=active?card.Owner!.Creature.Block:0,PlayerHealth=active?card.Owner!.Creature.CurrentHp:0,
            HasTarget=active&&target!=null,TargetBlock=active?target?.Block??0:0,TargetHealth=active?target?.CurrentHp??0:0,
            Numbers=new ReadOnlyDictionary<string,decimal>(effect.Numbers.ToDictionary(p=>p.Key,p=>preview&&card is FoolPrototypeCard modular?modular.Value(effect,p.Key):p.Value.At(level)))};
    }
}

/// <summary>Live execution context. Values and Calculate read fresh state on every access; returned results are raw, before native hooks.</summary>
public sealed class ActionExecutionContext
{
    private readonly ICombatPort _port;
    private readonly ActionModule _module;
    private readonly EffectDefinition _effect;
    private readonly int _level;
    public CardModel SourceCard { get; }
    public PlayerChoiceContext Choices { get; }
    public CardPlay Play { get; }
    public EffectTarget Target=>_effect.Target;
    public bool CanContinue=>_port.CanContinue;
    public ActionValueContext Values=>ActionValueContext.Capture(SourceCard,_effect,_level,Play.Target,false);
    public decimal Number(string name)=>_effect.Numbers[name].At(_level);
    public decimal Calculate(string name)=>ActionExtensions.Calculate(_module,name,Values);
    internal ActionExecutionContext(ActionModule module,EffectDefinition effect,int level,ICombatPort port,CardModel card,PlayerChoiceContext choices,CardPlay play)
    {_module=module;_effect=effect;_level=level;_port=port;SourceCard=card;Choices=choices;Play=play;}
    public Task<DamageOutcome> Damage(decimal amount,int hits=1,CancellationToken cancellation=default)
    {Validate(amount);if(hits is <1 or >999)throw new ArgumentOutOfRangeException(nameof(hits));return _port.Damage(Target,amount,hits,cancellation);}
    public Task GainBlock(decimal amount,CancellationToken cancellation=default)
    {Validate(amount);return _port.GainBlock(Target,amount,cancellation);}
    public Task Draw(int count,CancellationToken cancellation=default)
    {if(count is <0 or >999)throw new ArgumentOutOfRangeException(nameof(count));return _port.Draw(count,cancellation);}
    public Task GainEnergy(int amount,CancellationToken cancellation=default)
    {if(amount is <0 or >999)throw new ArgumentOutOfRangeException(nameof(amount));return _port.GainEnergy(amount,cancellation);}
    private static void Validate(decimal amount){if(amount<0||amount>int.MaxValue||decimal.Truncate(amount)!=amount)throw new ArgumentOutOfRangeException(nameof(amount));}
}
