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
internal async Task R_CalculatedGamble_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> cards = PileType.Hand.GetPile(base.Owner).Cards;
int cardsToDraw = cards.Count();
await CardCmd.DiscardAndDraw(choiceContext, cards, cardsToDraw);
}
}
public sealed class BetterCardsRole_114_CalculatedGamble():FoolPrototypeCard(RoleCatalog.Card("CalculatedGamble")) {  }