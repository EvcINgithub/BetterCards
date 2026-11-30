// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_DualWield_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel selection = (await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, 1), context: choiceContext, player: base.Owner, filter: delegate(CardModel c)

		{

			CardType type = c.Type;

			return (type == CardType.Attack || type == CardType.Power) ? true : false;

		}, source: this)).FirstOrDefault();
if (selection != null)

		{

			for (int i = 0; i < RoleVars("DualWield").Cards.IntValue; i++)

			{

				CardModel card = selection.CreateClone();

				await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, base.Owner);

			}

		}
}
private IEnumerable<DynamicVar> R_DualWield_Vars => new DynamicVar[]{new CardsVar(1)};
}
public sealed class BetterCardsRole_114_DualWield():FoolPrototypeCard(RoleCatalog.Card("DualWield")) {  }