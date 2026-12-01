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
internal async Task R_JackOfAllTrades_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> distinctForCombat = CardFactory.GetDistinctForCombat(base.Owner, from c in ModelDb.CardPool<ColorlessCardPool>().GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint)
			where c.Id != Id && c is not JackOfAllTrades && c is not BetterCardsRole_114_JackOfAllTrades

			select c, RoleVars("JackOfAllTrades").Cards.IntValue, base.Owner.RunState.Rng.CombatCardGeneration);
foreach (CardModel item in distinctForCombat.ToList())
		{
			await CardPileCmd.AddGeneratedCardToCombat(item, PileType.Hand, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_JackOfAllTrades_Vars => new DynamicVar[]{new CardsVar(1)};
}
public sealed class BetterCardsRole_114_JackOfAllTrades():FoolPrototypeCard(RoleCatalog.Card("JackOfAllTrades")) {  }
