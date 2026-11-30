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
internal async Task R_Purity_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
foreach (CardModel item in await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, 0, RoleVars("Purity").Cards.IntValue), context: choiceContext, player: base.Owner, filter: null, source: this))
		{
			await CardCmd.Exhaust(choiceContext, item);
		}
}
private IEnumerable<DynamicVar> R_Purity_Vars => new DynamicVar[]{new CardsVar(3)};
}
public sealed class BetterCardsRole_114_Purity():FoolPrototypeCard(RoleCatalog.Card("Purity")) {  }