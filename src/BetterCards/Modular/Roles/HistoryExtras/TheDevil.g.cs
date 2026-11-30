// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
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
internal async Task R_TheDevil_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<CardModel> cards = PileType.Hand.GetPile(base.Owner).Cards.ToList();
foreach (CardModel item in cards)

		{

			await CardCmd.Exhaust(choiceContext, item);

		}
await CardPileCmd.AutoPlayFromDrawPile(choiceContext, base.Owner, cards.Count, CardPilePosition.Top, forceExhaust: false, delegate(CardModel c)

		{

			if ((RoleVars("TheDevil")["upgradeMode"].BaseValue>0))

			{

				CardCmd.Upgrade(c);

			}

		});
}
}
public sealed class BetterCardsRole_114_TheDevil():FoolPrototypeCard(RoleCatalog.Card("TheDevil")) {  }