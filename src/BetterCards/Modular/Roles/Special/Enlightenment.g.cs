// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Enlightenment_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
foreach (CardModel card in PileType.Hand.GetPile(base.Owner).Cards)

		{

			if ((RoleVars("Enlightenment")["upgradeMode"].BaseValue>0))

			{

				card.EnergyCost.SetThisCombat(1, reduceOnly: true);

			}

			else

			{

				card.EnergyCost.SetThisTurnOrUntilPlayed(1, reduceOnly: true);

			}

		}
}
internal async Task R_Enlightenment_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
return;
}
}
public sealed class BetterCardsRole_114_Enlightenment():FoolPrototypeCard(RoleCatalog.Card("Enlightenment")) {  }