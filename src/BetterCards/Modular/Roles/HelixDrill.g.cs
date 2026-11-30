// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_HelixDrill_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("HelixDrill").Damage.BaseValue).WithHitCount((int)((CalculatedVar)RoleVars("HelixDrill")["CalculatedHits"]).Calculate(cardPlay.Target)).FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
private const string R_HelixDrill__calculatedHitsKey = "CalculatedHits";
private IEnumerable<DynamicVar> R_HelixDrill_Vars => new DynamicVar[4]
	{
		new DamageVar(3m, ValueProp.Move),
		new CalculationBaseVar(0m),
		new CalculationExtraVar(1m),
		new CalculatedHitCountVar("CalculatedHits").WithMultiplier(delegate(CardModel card, Creature? _)
		{
			if (card.Pile == null)
			{
				return 0m;
			}
			int num = (from e in CombatManager.Instance.History.Entries.OfType<EnergySpentEntry>()
				where e.HappenedThisTurn(card.CombatState) && e.Actor.Player == card.Owner
				select e).Sum((EnergySpentEntry c) => c.Amount);
			CardPlay currentCardPlay = CombatManager.Instance.History.Entries.OfType<CardPlayStartedEntry>().LastOrDefault((CardPlayStartedEntry e) => e.HappenedThisTurn(card.CombatState) && e.Actor.Player == card.Owner && e.CardPlay.Card == card)?.CardPlay;
			if (currentCardPlay != null && !CombatManager.Instance.History.Entries.OfType<CardPlayFinishedEntry>().Any((CardPlayFinishedEntry e) => e.HappenedThisTurn(card.CombatState) && e.Actor.Player == card.Owner && e.CardPlay == currentCardPlay))
			{
				num -= currentCardPlay.Resources.EnergySpent;
			}
			return num;
		})
	};
}
public sealed class BetterCardsRole_114_HelixDrill():FoolPrototypeCard(RoleCatalog.Card("HelixDrill")) {  }