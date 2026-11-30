#nullable enable
// Adapted finite 0.113 state. Independent identity; modular emotion cards only.
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;

namespace BetterCards.Modular;

public sealed class BetterCardsFool_113_EcstasyPower : PowerModel
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[2]
	{
		HoverTipFactory.FromCard<BetterCardsFool_113_Sadness>(),
		HoverTipFactory.FromCard<BetterCardsFool_113_Joy>()
	};

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		if (player != base.Owner.Player)
		{
			return;
		}
		List<BetterCardsFool_113_Sadness> list = PileType.Hand.GetPile(base.Owner.Player).Cards.OfType<BetterCardsFool_113_Sadness>().ToList();
		if (list.Count == 0)
		{
			return;
		}
		list.StableShuffle(base.Owner.Player.RunState.Rng.CombatCardSelection);
		List<BetterCardsFool_113_Sadness> list2 = list.Take(base.Amount).ToList();
		Flash();
		List<CardTransformation> list3 = new List<CardTransformation>();
		foreach (BetterCardsFool_113_Sadness item in list2)
		{
			CardModel replacement = base.CombatState.CreateCard<BetterCardsFool_113_Joy>(base.Owner.Player);
			list3.Add(new CardTransformation(item, replacement));
		}
		await CardCmd.Transform(list3, null);
	}
}
