// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Shiv_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
AttackCommand attackCommand = DamageCmd.Attack(RoleVars("Shiv").Damage.BaseValue).FromCard(this, cardPlay);
if (R_Shiv_HasFanOfKnives)
		{
			Creature lastEnemy = base.CombatState.HittableEnemies.LastOrDefault();
			attackCommand = attackCommand.TargetingAllOpponents(base.CombatState).WithHitVfxNode((Creature _) => NShivThrowVfx.Create(base.Owner.Creature, lastEnemy, Colors.Green));
		}
		else
		{
			ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
			attackCommand = attackCommand.Targeting(cardPlay.Target).WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Green));
		}
if (base.Owner.Character is Silent)
		{
			attackCommand.WithAttackerAnim("Shiv", 0.2f);
		}
await attackCommand.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_Shiv_Vars => new DynamicVar[]{new DamageVar(4m, ValueProp.Move)};
private bool R_Shiv_HasFanOfKnives
	{
		get
		{
			if (base.IsMutable && base.Owner != null)
			{
				return base.Owner.Creature.HasPower<FanOfKnivesPower>();
			}
			return false;
		}
	}
public static async Task<CardModel?> R_Shiv_CreateInHand(Player owner, ICombatState combatState, Player? creator = null)
	{
		return (await R_Shiv_CreateInHand(owner, 1, combatState, creator)).FirstOrDefault();
	}
public static async Task<IEnumerable<CardModel>> R_Shiv_CreateInHand(Player owner, int count, ICombatState combatState, Player? creator = null)
	{
		if (count == 0)
		{
			return Array.Empty<CardModel>();
		}
		if (CombatManager.Instance.IsOverOrEnding)
		{
			return Array.Empty<CardModel>();
		}
		List<CardModel> shivs = new List<CardModel>();
		for (int i = 0; i < count; i++)
		{
			shivs.Add(combatState.CreateCard<BetterCardsRole_114_Shiv>(owner));
		}
		await CardPileCmd.AddGeneratedCardsToCombat(shivs, PileType.Hand, creator ?? owner);
		return shivs;
	}
}
public sealed class BetterCardsRole_114_Shiv():FoolPrototypeCard(RoleCatalog.Card("Shiv")) {  }