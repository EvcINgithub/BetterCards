// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
internal async Task R_Normality_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
private const int R_Normality__numOfCardsPerTurn = 3;
private const string R_Normality__calculatedCardsKey = "CalculatedCards";
private bool R_Normality_ShouldPreventCardPlay => R_Normality_CardsPlayedThisTurn >= RoleVars("Normality")["CalculationBase"].BaseValue;
private IEnumerable<DynamicVar> R_Normality_Vars => new DynamicVar[3]

	{

		new CalculationBaseVar(3m),

		new CalculationExtraVar(-1m),

		new CalculatedVar("CalculatedCards").WithMultiplier((CardModel card, Creature? _) => Math.Min(((FoolPrototypeCard)card).RoleVars("Normality")["CalculationBase"].BaseValue, ((FoolPrototypeCard)card).R_Normality_CardsPlayedThisTurn))

	};
private int R_Normality_CardsPlayedThisTurn => CombatManager.Instance.History.CardPlaysStarted.Count((CardPlayStartedEntry e) => e.HappenedThisTurn(base.CombatState) && e.CardPlay.Player == base.Owner);
public bool R_Normality_ShouldPlay(CardModel card, AutoPlayType _)

	{

		if (card.Owner != base.Owner)

		{

			return true;

		}

		CardPile? pile = base.Pile;

		if (pile == null || pile.Type != PileType.Hand)

		{

			return true;

		}

		return !R_Normality_ShouldPreventCardPlay;

	}
}
public sealed class BetterCardsRole_114_Normality():FoolPrototypeCard(RoleCatalog.Card("Normality")) {  }