#nullable enable
// Adapted finite 0.113 state. Independent identity; modular emotion cards only.
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

public sealed class BetterCardsFool_113_AllIsWellPower : PowerModel
{
	public override PowerType Type => PowerType.Buff;

	protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[2]
	{
		HoverTipFactory.FromCard<BetterCardsFool_113_Sadness>(),
		HoverTipFactory.Static(StaticHoverTip.Block)
	};

	public override PowerStackType StackType => PowerStackType.Counter;

	public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
	{
		if (creator != null && creator.Creature == base.Owner && card is BetterCardsFool_113_Sadness)
		{
			Flash();
			await CreatureCmd.GainBlock(base.Owner, base.Amount, ValueProp.Unpowered, null);
		}
	}
}
