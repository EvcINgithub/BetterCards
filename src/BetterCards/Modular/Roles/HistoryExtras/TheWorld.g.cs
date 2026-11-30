// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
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
internal async Task R_TheWorld_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int val = CardPile.MaxCardsInHand - PileType.Hand.GetPile(base.Owner).Cards.Count;
int count = Math.Max(0, Math.Min(RoleVars("TheWorld").Cards.IntValue, val));
List<CardModel> cards = PileType.Discard.GetPile(base.Owner).Cards.TakeRandom(count, base.Owner.RunState.Rng.CombatCardSelection).ToList();
await CardPileCmd.Add(cards, PileType.Hand);
}
private IEnumerable<DynamicVar> R_TheWorld_Vars => new DynamicVar[]{new CardsVar(5)};
}
public sealed class BetterCardsRole_114_TheWorld():FoolPrototypeCard(RoleCatalog.Card("TheWorld")) {  }