using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace BetterCards.Modular;

// Isolated 0.113 rules. Never patch the vanilla 0.114 powers into old behavior.
public sealed class BetterCardsFool_113_TunePower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy && MelodyCmd.PlayedKiThisTurn(Owner.Player!))
        {
            Flash();
            await LegacyFoolCommands.GrantFreeCards(context,Owner,Amount);
        }
    }
}

public sealed class BetterCardsFool_113_FreeCardPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private bool Applies(CardModel card) => card.Owner.Creature == Owner && card.Pile?.Type is PileType.Hand or PileType.Play;
    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost=originalCost;
        if (!Applies(card)) return false;
        modifiedCost=0;
        return true;
    }
    public override Task BeforeCardPlayed(CardPlay play) => Applies(play.Card) ? PowerCmd.Decrement(this) : Task.CompletedTask;
}

public sealed class BetterCardsFool_113_EnsemblePower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost=originalCost;
        if(card.Owner.Creature==Owner || card.Pile?.Type is not (PileType.Hand or PileType.Play)) return false;
        modifiedCost=0;
        return true;
    }
    // 0.113 decrements on each teammate play, including intermediate repeats.
    // 0.114 changed this to only the last play in a series; do not inherit that change.
    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play) =>
        play.Player.Creature!=Owner ? PowerCmd.Decrement(this) : Task.CompletedTask;
}

internal static class LegacyFoolCommands
{
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    internal static Task<BetterCardsFool_113_FreeCardPower?> GrantFreeCards(PlayerChoiceContext context, Creature target, decimal amount) =>
        PowerCmd.Apply<BetterCardsFool_113_FreeCardPower>(context,target,amount,target,null);
}
