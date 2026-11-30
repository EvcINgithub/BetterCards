// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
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
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_SovereignBlade_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
string animName = ((base.Owner.Character is Regent) ? "sovereignBladeTrigger" : "Cast");
float delay = ((base.Owner.Character is Regent) ? 0.25f : base.Owner.Character.CastAnimDelay);
AttackCommand attackCommand = DamageCmd.Attack(RoleVars("SovereignBlade").Damage.BaseValue).FromCard(this, cardPlay).WithHitCount(RoleVars("SovereignBlade").HitCount.IntValue)

			.WithAttackerAnim(animName, delay)

			.WithAttackerFx(null, "event:/sfx/characters/regent/regent_sovereign_blade");
if (R_SovereignBlade_HasSeekingEdge)

		{

			attackCommand = attackCommand.TargetingAllOpponents(base.CombatState).BeforeDamage(delegate

			{

				IReadOnlyList<Creature> hittableEnemies = base.CombatState.HittableEnemies;

				if (hittableEnemies.Count <= 0)

				{

					return Task.CompletedTask;

				}

				NSovereignBladeVfx vfxNode = R_SovereignBlade_GetVfxNode(base.Owner, this);

				NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(hittableEnemies[0]);

				if (vfxNode != null && nCreature != null)

				{

					vfxNode.Attack(nCreature.VfxSpawnPosition);

				}

				return Task.CompletedTask;

			}).WithHitFx("vfx/vfx_giant_horizontal_slash", null, "slash_attack.mp3");

		}

		else

		{

			ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

			attackCommand = attackCommand.Targeting(cardPlay.Target).BeforeDamage(delegate

			{

				NSovereignBladeVfx vfxNode = R_SovereignBlade_GetVfxNode(base.Owner, this);

				NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Target);

				if (vfxNode != null && nCreature != null)

				{

					vfxNode.Attack(nCreature.VfxSpawnPosition);

				}

				return Task.CompletedTask;

			}).WithHitVfxNode(NBigSlashVfx.Create)

				.WithHitVfxNode(NBigSlashImpactVfx.Create);

		}
await attackCommand.Execute(choiceContext);
if(base.Owner.Creature.GetPower<BetterCardsRoles_099_ParryPower>() is {} legacyParry)await legacyParry.AfterBladeAttack();
if (R_SovereignBlade_GetOwnerParryAmount(this) > 0m)

		{

			await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("SovereignBlade").CalculatedBlock.Calculate(cardPlay.Target), RoleVars("SovereignBlade").CalculatedBlock.Props, cardPlay);

		}
}
private const int R_SovereignBlade__baseDamage = 10;
private const string R_SovereignBlade__sovereignBladeSfx = "event:/sfx/characters/regent/regent_sovereign_blade";
private decimal R_SovereignBlade__currentDamage {get=>(decimal)RoleState("SovereignBlade","_currentDamage",10m);set=>SetRoleState("SovereignBlade","_currentDamage",value);}
private decimal R_SovereignBlade__currentRepeats {get=>(decimal)RoleState("SovereignBlade","_currentRepeats",1m);set=>SetRoleState("SovereignBlade","_currentRepeats",value);}
private bool R_SovereignBlade__createdThroughForge {get=>RoleState("SovereignBlade","_createdThroughForge",0)!=0;set=>SetRoleState("SovereignBlade","_createdThroughForge",value?1:0);}
private decimal R_SovereignBlade_CurrentDamage

	{

		get

		{

			return R_SovereignBlade__currentDamage;

		}

		set

		{

			AssertMutable();

			R_SovereignBlade__currentDamage = value;

		}

	}
private decimal R_SovereignBlade_CurrentRepeats

	{

		get

		{

			return R_SovereignBlade__currentRepeats;

		}

		set

		{

			AssertMutable();

			R_SovereignBlade__currentRepeats = value;

		}

	}
public bool R_SovereignBlade_CreatedThroughForge

	{

		get

		{

			return R_SovereignBlade__createdThroughForge;

		}

		set

		{

			AssertMutable();

			R_SovereignBlade__createdThroughForge = value;

		}

	}
private IEnumerable<DynamicVar> R_SovereignBlade_Vars => new DynamicVar[5]

	{

		new DamageVar(10m, ValueProp.Move),

		new CalculationBaseVar(0m),

		new CalculationExtraVar(1m),

		new CalculatedBlockVar(ValueProp.Move).WithMultiplier((CardModel card, Creature? _) => R_SovereignBlade_GetOwnerParryAmount(card)),

		new HitCountVar(1)

	};
private bool R_SovereignBlade_HasSeekingEdge

	{

		get

		{

			if (base.IsMutable && base.Owner != null)

			{

				return base.Owner.Creature.HasPower<SeekingEdgePower>();

			}

			return false;

		}

	}
protected void R_SovereignBlade_AfterCloned()

	{

		

		R_SovereignBlade_CreatedThroughForge = false;

	}
protected void R_SovereignBlade_AfterDowngraded()

	{

		

		RoleVars("SovereignBlade").Damage.BaseValue = R_SovereignBlade_CurrentDamage;

		RoleVars("SovereignBlade").HitCount.BaseValue = R_SovereignBlade_CurrentRepeats;

	}
protected void R_SovereignBlade_AfterThisWasTransformedIntoInternal(CardModel _)

	{

		R_SovereignBlade_RemoveSovereignBladeNode();

	}
public Task R_SovereignBlade_AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)

	{

		if (card != this)

		{

			return Task.CompletedTask;

		}

		if ((!R_SovereignBlade_CreatedThroughForge && oldPileType == PileType.None) || oldPileType == PileType.Exhaust)

		{

			RoleForge.PlayVfx(base.Owner, this);

		}

		if (card.Pile.Type == PileType.Exhaust)

		{

			R_SovereignBlade_RemoveSovereignBladeNode();

		}

		return Task.CompletedTask;

	}
public void R_SovereignBlade_AddDamage(decimal amount)

	{

		RoleVars("SovereignBlade").Damage.BaseValue += amount;

		R_SovereignBlade_CurrentDamage = RoleVars("SovereignBlade").Damage.BaseValue;

	}
public void R_SovereignBlade_SetRepeats(decimal amount)

	{

		RoleVars("SovereignBlade").HitCount.BaseValue = amount;

		R_SovereignBlade_CurrentRepeats = RoleVars("SovereignBlade").HitCount.BaseValue;

	}
public static NSovereignBladeVfx? R_SovereignBlade_GetVfxNode(Player player, CardModel card)

	{

		CardModel originalCard = card.DupeOf ?? card;

		return (NCombatRoom.Instance?.GetCreatureNode(player.Creature))?.GetChildren().OfType<NSovereignBladeVfx>().FirstOrDefault((NSovereignBladeVfx b) => b.Card == originalCard);

	}
private void R_SovereignBlade_RemoveSovereignBladeNode()

	{

		R_SovereignBlade_GetVfxNode(base.Owner, this)?.RemoveSovereignBlade();

	}
private static decimal R_SovereignBlade_GetOwnerParryAmount(CardModel card)

	{

		if (!card.IsMutable)

		{

			return 0m;

		}

		if (card.Owner == null)

		{

			return 0m;

		}

		if (card.Pile == null)

		{

			return 0m;

		}

		if (!card.Pile.IsCombatPile)

		{

			return 0m;

		}

		return card.Owner.Creature.GetPowerAmount<ParryPower>();

	}
}
public sealed class BetterCardsRole_114_SovereignBlade():FoolPrototypeCard(RoleCatalog.Card("SovereignBlade")) {  }
