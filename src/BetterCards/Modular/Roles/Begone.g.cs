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
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Begone_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel cardModel = (await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1), context: choiceContext, player: base.Owner, filter: null, source: this)).FirstOrDefault();
if (cardModel != null)
		{
			CardModel cardModel2 = base.CombatState.CreateCard<BetterCardsRole_114_MinionStrike>(base.Owner);
			if ((RoleVars("Begone")["upgradeMode"].BaseValue>0))
			{
				CardCmd.Upgrade(cardModel2);
			}
			await CardCmd.Transform(cardModel, cardModel2);
		}
}
}
public sealed class BetterCardsRole_114_Begone():FoolPrototypeCard(RoleCatalog.Card("Begone")) {  }