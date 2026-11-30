// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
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
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_TheHermit_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
foreach (CardModel item in await CardSelectCmd.FromHandForDiscard(choiceContext, base.Owner, new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1), null, this))

		{

			if (item.Type == CardType.Curse)

			{

				await CardCmd.Exhaust(choiceContext, item);

			}

			else

			{

				await CardCmd.Discard(choiceContext, item);

			}

		}
}
internal async Task R_TheHermit_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("TheHermit").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_TheHermit_Vars => new DynamicVar[]{new CardsVar(3)};
}
public sealed class BetterCardsRole_114_TheHermit():FoolPrototypeCard(RoleCatalog.Card("TheHermit")) {  }