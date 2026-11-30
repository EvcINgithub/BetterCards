// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Anointed_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int count = CardPile.MaxCardsInHand - PileType.Hand.GetPile(base.Owner).Cards.Count;
List<CardModel> cards = PileType.Draw.GetPile(base.Owner).Cards.Where((CardModel c) => c.Rarity == CardRarity.Rare).TakeRandom(count, base.Owner.RunState.Rng.CombatCardSelection).ToList();
await CardPileCmd.Add(cards, PileType.Hand);
}
}
public sealed class BetterCardsRole_114_Anointed():FoolPrototypeCard(RoleCatalog.Card("Anointed")) {  }