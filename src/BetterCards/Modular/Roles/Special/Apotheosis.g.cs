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
internal async Task R_Apotheosis_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
foreach (CardModel allCard in base.Owner.PlayerCombatState.AllCards)

		{

			if (allCard != this && allCard.IsUpgradable)

			{

				CardCmd.Upgrade(allCard);

			}

		}
}
internal async Task R_Apotheosis_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
return;
}
}
public sealed class BetterCardsRole_114_Apotheosis():FoolPrototypeCard(RoleCatalog.Card("Apotheosis")) {  }