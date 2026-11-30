#nullable enable
// Adapted finite 0.113 state. Independent identity; modular emotion cards only.
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;

namespace BetterCards.Modular;

public sealed class BetterCardsFool_113_EnnuiPower : PowerModel
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]{new CardsVar(0)};

	public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
	{
		if (player == base.Owner.Player)
		{
			Flash();
			List<CardModel> list = new List<CardModel>();
			for (int i = 0; (decimal)i < base.DynamicVars.Cards.BaseValue; i++)
			{
				list.Add(base.CombatState.CreateCard<BetterCardsFool_113_Sadness>(base.Owner.Player));
			}
			await CardPileCmd.AddGeneratedCardsToCombat(list, PileType.Hand, player);
		}
	}

	public override decimal ModifyHandDraw(Player player, decimal count)
	{
		if (player != base.Owner.Player)
		{
			return count;
		}
		return count + (decimal)base.Amount;
	}

	public void IncrementSadnessAmount()
	{
		AssertMutable();
		base.DynamicVars.Cards.BaseValue++;
	}
}
