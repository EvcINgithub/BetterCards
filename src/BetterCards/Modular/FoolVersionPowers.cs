using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

public sealed class BetterCardsFool_114_TunePower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override Task AfterCardPlayed(PlayerChoiceContext context,CardPlay play)
    {
        if(play.Player!=Owner.Player || !MelodyCmd.IsFirstPlayOfMelody(play,CardTag.Ki))return Task.CompletedTask;
        Flash();
        var hand=PileType.Hand.GetPile(play.Player).Cards;
        foreach(var card in hand.Where(c=>c.IsUpgradable).TakeRandom(Amount,play.Player.RunState.Rng.CombatCardSelection))
            CardCmd.Upgrade(card);
        return Task.CompletedTask;
    }
}

public sealed class BetterCardsFool_114_ViolentChordPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task AfterCardPlayed(PlayerChoiceContext context,CardPlay play)
    {
        if(play.Player!=Owner.Player || !MelodyCmd.IsFirstPlayOfMelody(play,CardTag.Wah))return;
        Flash();
        await CreatureCmd.Damage(context,CombatState!.HittableEnemies,Amount,ValueProp.Unpowered,Owner);
    }
}

public sealed class BetterCardsFool_114_YahPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private bool _paid;
    public override Task BeforeSideTurnStart(PlayerChoiceContext context,CombatSide side,IReadOnlyList<Creature> participants,ICombatState state)
    {
        if(participants.Contains(Owner))_paid=false;
        return Task.CompletedTask;
    }
    public override async Task AfterArrowDislodged(ImpaledPower power,ArrowSlot arrow,PlayerChoiceContext context,CardModel? source)
    {
        if(arrow.owner.Creature!=Owner || _paid)return;
        _paid=true;
        Flash();
        await PlayerCmd.GainEnergy(Amount,arrow.owner);
    }
}

public sealed class BetterCardsFool_114_KiVersePower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override int ModifyCardPlayCount(CardModel card,Creature? target,int count) =>
        card.Owner.Creature==Owner && (card.Tags.Contains(CardTag.Wah) || card.Tags.Contains(CardTag.Cho)) ? count+1 : count;
    public override Task AfterModifyingCardPlayCount(CardModel card)
    {
        Flash();
        return PowerCmd.Decrement(this);
    }
    public override Task AfterSideTurnEnd(PlayerChoiceContext context,CombatSide side,IEnumerable<Creature> participants) =>
        participants.Contains(Owner) ? PowerCmd.Remove(this) : Task.CompletedTask;
}

// A shot consumes the opportunity even on a miss. Other attacks, including queued
// attacks from a different card, cannot grant growth to this card.
public sealed class BetterCardsFool_115_ShowOffPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    internal FoolPrototypeCard? CardInstance {get;set;}
    internal string EffectId {get;set;}="";
    private CardModel? _source;
    private AttackCommand? _attack;

    public override Task AfterArrowShot(Player owner,ArrowSlot? arrow,PlayerChoiceContext context,CardModel? source)
    {
        if(owner.Creature==Owner && arrow!=null)_source??=source;
        return Task.CompletedTask;
    }
    public override Task BeforeAttack(AttackCommand command)
    {
        if(_source!=null && command.Attacker==Owner && command.ModelSource==_source)_attack??=command;
        return Task.CompletedTask;
    }
    public override async Task AfterDeath(PlayerChoiceContext context,Creature target,CardModel? source,bool wasRemovalPrevented,float deathAnimLength)
    {
        if(_attack==null || source!=_source || target.Side==Owner.Side || wasRemovalPrevented || target.HasPower<IllusionPower>())return;
        if(target.Powers.Any(p=>p is not MinionPower && !p.ShouldOwnerDeathTriggerFatal()))return;
        _attack=null;
        _source=null;
        Flash();
        CardInstance?.IncreasePermanentGrowth(EffectId,Amount);
        await PowerCmd.Remove(this);
    }
    public override Task AfterAttack(PlayerChoiceContext context,AttackCommand command) =>
        command==_attack ? PowerCmd.Remove(this) : Task.CompletedTask;
    public override Task AfterCardPlayed(PlayerChoiceContext context,CardPlay play) =>
        play.Card==_source ? PowerCmd.Remove(this) : Task.CompletedTask;
}
