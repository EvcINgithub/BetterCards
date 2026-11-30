// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Enthralled_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
public bool R_Enthralled_ShouldPlay(CardModel card, AutoPlayType autoPlayType)

	{

		if (card.Owner != base.Owner)

		{

			return true;

		}

		CardPile? pile = base.Pile;

		if (pile == null || pile.Type != PileType.Hand)

		{

			return true;

		}

		if (card is Enthralled || card is FoolPrototypeCard f && f.ActiveEffects.Any(e=>e.Template=="Role.Enthralled.0"))

		{

			return true;

		}

		if (autoPlayType != AutoPlayType.None)

		{

			return true;

		}

		return false;

	}
}
public sealed class BetterCardsRole_114_Enthralled():FoolPrototypeCard(RoleCatalog.Card("Enthralled")) { public override bool CanBeGeneratedByModifiers => false; }