// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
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
internal async Task R_TheHierophant_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<CardModel> cards = CardFactory.GetDistinctForCombat(base.Owner, ModelDb.CardPool<ColorlessCardPool>().GetUnlockedCards(base.Owner.UnlockState, base.RunState.CardMultiplayerConstraint), RoleVars("TheHierophant").Cards.IntValue, base.Owner.RunState.Rng.CombatCardGeneration).ToList();
await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, base.Owner);
}
private IEnumerable<DynamicVar> R_TheHierophant_Vars => new DynamicVar[]{new CardsVar(3)};
}
public sealed class BetterCardsRole_114_TheHierophant():FoolPrototypeCard(RoleCatalog.Card("TheHierophant")) {  }