// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Flatten_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (!Osty.CheckMissingWithAnim(base.Owner))
		{
			await DamageCmd.Attack(RoleVars("Flatten").OstyDamage.BaseValue).FromOsty(base.Owner.Osty, this, cardPlay).Targeting(cardPlay.Target)
				.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
				.Execute(choiceContext);
		}
}
private IEnumerable<DynamicVar> R_Flatten_Vars => new DynamicVar[]{new OstyDamageVar(12m, ValueProp.Move)};
private bool R_Flatten_HasOstyAttackedThisTurn => CombatManager.Instance.History.Entries.OfType<CreatureAttackedEntry>().Any((CreatureAttackedEntry e) => e.Actor == base.Owner.Osty && e.HappenedThisTurn(base.CombatState));
public Task R_Flatten_AfterCardEnteredCombat(CardModel card)
	{
		if (card != this)
		{
			return Task.CompletedTask;
		}
		if (!R_Flatten_HasOstyAttackedThisTurn)
		{
			return Task.CompletedTask;
		}
		R_Flatten_ReduceCost();
		return Task.CompletedTask;
	}
public Task R_Flatten_AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
	{
		if (command.Attacker == null)
		{
			return Task.CompletedTask;
		}
		if (command.Attacker != base.Owner.Osty)
		{
			return Task.CompletedTask;
		}
		R_Flatten_ReduceCost();
		return Task.CompletedTask;
	}
private void R_Flatten_ReduceCost()
	{
		base.EnergyCost.SetThisTurn(0);
	}
}
public sealed class BetterCardsRole_114_Flatten():FoolPrototypeCard(RoleCatalog.Card("Flatten")) {  }