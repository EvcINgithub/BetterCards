// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Restlessness_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (R_Restlessness_IsOnlyCardInHand)
		{
			for (int i = 0; i < RoleVars("Restlessness").Cards.IntValue; i++)
			{
				await CardPileCmd.Draw(choiceContext, base.Owner);
			}
			await PlayerCmd.GainEnergy(RoleVars("Restlessness").Energy.IntValue, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_Restlessness_Vars => new DynamicVar[2]
	{
		new CardsVar(2),
		new EnergyVar(2)
	};
private bool R_Restlessness_IsOnlyCardInHand => !PileType.Hand.GetPile(base.Owner).Cards.Except(new CardModel[]{this}).Any();
}
public sealed class BetterCardsRole_114_Restlessness():FoolPrototypeCard(RoleCatalog.Card("Restlessness")) {  }