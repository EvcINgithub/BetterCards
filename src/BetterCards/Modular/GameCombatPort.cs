using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

/// <summary>Uses the actual play and captured combat identity, never fabricates a replacement CardPlay.</summary>
internal sealed partial class GameCombatPort(CardModel card, PlayerChoiceContext context, CardPlay play) : ICombatPort
{
    public void SetExecutingEffect(EffectDefinition? effect) { if(card is FoolPrototypeCard modular)modular.ExecutingEffect=effect; }
    private readonly CombatId? _combat = CombatManager.Instance.CurrentCombatId;
    public bool CanContinue => card.Owner.Creature.IsAlive && CombatManager.Instance.IsCurrentLiveCombat(_combat)
        && !CombatManager.Instance.IsOverOrEnding;

    public bool HasLegalTarget(EffectTarget target) => target switch
    {
        EffectTarget.Self => card.Owner.Creature.IsAlive,
        EffectTarget.SelectedEnemy => play.Target is { IsAlive: true } t && t.Side != card.Owner.Creature.Side || card.TargetType==TargetType.AllEnemies && State.HittableEnemies.Any(),
        EffectTarget.SelectedAlly => play.Target is { IsAlive: true, IsPlayer: true } t && t.Side == card.Owner.Creature.Side,
        EffectTarget.AllEnemies or EffectTarget.RandomEnemy => card.CombatState?.HittableEnemies.Any() == true,
        EffectTarget.AllAllies => Allies().Any(),
        _ => false
    };

    private ICombatState State => card.CombatState ?? throw new InvalidOperationException("Card is outside combat.");
    private IEnumerable<Creature> Allies() => State.GetTeammatesOf(card.Owner.Creature)
        .Where(x => x.IsAlive && x.IsPlayer);

    public async Task<DamageOutcome> Damage(EffectTarget target, decimal amount, int hits, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var attack = DamageCmd.Attack(amount).FromCard(card, play).WithHitCount(hits).WithHitFx("vfx/vfx_attack_slash");
        attack = target switch
        {
            EffectTarget.SelectedEnemy => attack.Targeting(play.Target!),
            EffectTarget.AllEnemies => attack.TargetingAllOpponents(State),
            EffectTarget.RandomEnemy => attack.TargetingRandomOpponents(State),
            _ => throw new InvalidDataException("Unsupported damage target.")
        };
        var result = await attack.Execute(context);
        return new(result.Results.SelectMany(x => x).Any(x => x.WasTargetKilled));
    }

    public async Task GainBlock(EffectTarget target, decimal amount, CancellationToken cancellation)
    {
        IEnumerable<Creature> recipients = target switch
        {
            EffectTarget.Self => [card.Owner.Creature],
            EffectTarget.SelectedAlly => [play.Target!],
            EffectTarget.AllAllies => Allies().ToArray(),
            _ => throw new InvalidDataException("Unsupported block target.")
        };
        foreach (var creature in recipients)
        {
            cancellation.ThrowIfCancellationRequested();
            if (!CanContinue) break;
            await CreatureCmd.GainBlock(creature, amount, ValueProp.Move, play);
        }
    }

    internal async Task ApplySelfPower<T>(decimal amount, CancellationToken cancellation) where T : PowerModel, new()
    {
        cancellation.ThrowIfCancellationRequested();
        await PowerCmd.Apply<T>(context, card.Owner.Creature, amount, card.Owner.Creature, card);
    }
    private MegaCrit.Sts2.Core.Commands.Builders.AttackCommand ArrowAttack(decimal amount,int hits=1)=>DamageCmd.Attack(amount).FromArrow().FromCard(card,play).WithHitCount(hits).OnlyPlayAnimOnce()
        .WithAttackerAnim(MegaCrit.Sts2.Core.Models.Characters.Fool.GetShootBowAnimIfApplicable(card.Owner.Character),MegaCrit.Sts2.Core.Models.Characters.Fool.GetShootBowDelayIfApplicable(card.Owner.Character))
        .WithAttackerFx(null,"event:/sfx/characters/fool/fool_shot").WithHitFx("vfx/vfx_attack_slash");
    internal async Task Shoot(decimal amount,int hits,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if(play.Target is not {IsAlive:true} target) return;
        var attack=ArrowAttack(amount,hits).Targeting(target);
        await ArrowCmd.ShootArrowAtTarget(target,card.Owner,attack,context);
    }
    internal async Task GenerateEmotion(bool joy,int count,CancellationToken cancellation)
    {
        var generated=new List<CardModel>();
        for(var i=0;i<count;i++)
        {
            cancellation.ThrowIfCancellationRequested();
            generated.Add(joy ? State.CreateCard<BetterCardsFool_113_Joy>(card.Owner) : SadnessToken.Create(State, card.Owner));
        }
        await CardPileCmd.AddGeneratedCardsToCombat(generated,PileType.Hand,card.Owner);
    }
    internal async Task ExhaustSadnessForStretch(decimal perCard,CancellationToken cancellation)
    {
        var selected=PileType.Hand.GetPile(card.Owner).Cards.Where(SadnessToken.Is).ToArray();
        foreach(var sadness in selected)
        {
            cancellation.ThrowIfCancellationRequested();
            if(!CanContinue) return;
            await CardCmd.Exhaust(context,sadness);
        }
        if(CanContinue) await ApplySelfPower<MegaCrit.Sts2.Core.Models.Powers.StretchPower>(perCard*selected.Length,cancellation);
    }
    public async Task Draw(int count, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if(VisualSource=="CARD.SLIMED" && Modular.ExecutingEffect?.Template=="Draw" &&
            NGoopyImpactVfx.Create(card.Owner.Creature) is {} impact)
            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(impact);
        await CardPileCmd.Draw(context, count, card.Owner);
    }

    public async Task GainEnergy(int count, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if(VisualSource=="CARD.ADRENALINE" && Modular.ExecutingEffect?.Template=="GainEnergy" && LocalContext.IsMe(card.Owner))
            VfxCmd.PlayFullScreenInCombat("vfx/vfx_adrenaline",card.Owner.Creature);
        await PlayerCmd.GainEnergy(count, card.Owner);
    }
}






