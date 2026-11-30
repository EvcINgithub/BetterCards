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
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_DecisionsDecisions_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await CardPileCmd.Draw(choiceContext, RoleVars("DecisionsDecisions").Cards.IntValue, base.Owner);
}
internal async Task R_DecisionsDecisions_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardSelectorPrefs cardSelectorPrefs = new CardSelectorPrefs(base.SelectionScreenPrompt, 1) {PretendCardsCanBePlayed = true};
CardSelectorPrefs prefs = cardSelectorPrefs;
CardModel card = (await CardSelectCmd.FromHand(choiceContext, base.Owner, prefs, (CardModel c) => c.Type == CardType.Skill && !c.Keywords.Contains(CardKeyword.Unplayable), this)).FirstOrDefault();
if (card != null)
		{
			for (int i = 0; i < RoleVars("DecisionsDecisions").Repeat.IntValue; i++)
			{
				await CardCmd.AutoPlay(choiceContext, card, null);
			}
		}
}
private IEnumerable<DynamicVar> R_DecisionsDecisions_Vars => new DynamicVar[2]
	{
		new CardsVar(3),
		new RepeatVar(3)
	};
}
public sealed class BetterCardsRole_114_DecisionsDecisions():FoolPrototypeCard(RoleCatalog.Card("DecisionsDecisions")) {  }