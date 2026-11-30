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
internal async Task R_Prepared_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int cardCount = RoleVars("Prepared").Cards.IntValue;
await CardPileCmd.Draw(choiceContext, cardCount, base.Owner);
await CardCmd.Discard(choiceContext, await CardSelectCmd.FromHandForDiscard(choiceContext, base.Owner, new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, cardCount), null, this));
}
private IEnumerable<DynamicVar> R_Prepared_Vars => new DynamicVar[]{new CardsVar(1)};
}
public sealed class BetterCardsRole_114_Prepared():FoolPrototypeCard(RoleCatalog.Card("Prepared")) {  }