// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_TheLovers_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<CardPoolModel> list = base.Owner.UnlockState.CharacterCardPools.ToList();
if (list.Count > 1)

		{

			list.Remove(base.Owner.Character.CardPool);

		}
IEnumerable<CardModel> cards = list.SelectMany((CardPoolModel c) => c.GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint));
int count = CardPile.MaxCardsInHand - CardPile.GetCards(base.Owner, PileType.Hand).Count();
IEnumerable<CardModel> forCombat = CardFactory.GetForCombat(base.Owner, cards, count, base.Owner.RunState.Rng.CombatCardGeneration);
if ((RoleVars("TheLovers")["upgradeMode"].BaseValue>0))

		{

			foreach (CardModel item in forCombat)

			{

				if ((RoleVars("TheLovers")["upgradeMode"].BaseValue>0))

				{

					CardCmd.Upgrade(item);

				}

			}

		}
await CardPileCmd.AddGeneratedCardsToCombat(forCombat, PileType.Hand, base.Owner);
}
}
public sealed class BetterCardsRole_114_TheLovers():FoolPrototypeCard(RoleCatalog.Card("TheLovers")) {  }