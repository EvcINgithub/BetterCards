// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_MadScience_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await SpecialScienceBase(choiceContext,cardPlay);
}
internal async Task R_MadScience_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await SpecialScienceRider(choiceContext,cardPlay);
}
public const int R_MadScience_attackDamage = 12;
public const int R_MadScience_skillBlock = 8;
public const string R_MadScience_sappingWeakKey = "SappingWeak";
public const int R_MadScience_sappingWeakValue = 2;
public const string R_MadScience_sappingVulnerableKey = "SappingVulnerable";
public const int R_MadScience_sappingVulnerableValue = 2;
public const string R_MadScience_violenceHitsKey = "ViolenceHits";
public const int R_MadScience_violenceHitsValue = 3;
public const string R_MadScience_chokingDamageKey = "ChokingDamage";
public const int R_MadScience_chokingDamageValue = 6;
public const string R_MadScience_energizedEnergyKey = "EnergizedEnergy";
public const int R_MadScience_energizedEnergyValue = 2;
public const string R_MadScience_wisdomCardsKey = "WisdomCards";
public const int R_MadScience_wisdomCardsValue = 3;
public const string R_MadScience_expertiseStrengthKey = "ExpertiseStrength";
public const int R_MadScience_expertiseStrengthValue = 2;
public const string R_MadScience_expertiseDexterityKey = "ExpertiseDexterity";
public const int R_MadScience_expertiseDexterityValue = 2;
public const string R_MadScience_curiousReductionKey = "CuriousReduction";
public const int R_MadScience_curiousReductionValue = 1;
private CardType R_MadScience__tinkerTimeType {get=>(CardType)SpecialScienceType;set=>SpecialScienceType=(int)value;}
private TinkerTime.RiderEffect R_MadScience__tinkerTimeRider {get=>(TinkerTime.RiderEffect)SpecialScienceRiderChoice;set=>SpecialScienceRiderChoice=(int)value;}
private CardModel? R_MadScience__mockedChaosCard;
public CardType R_MadScience_Type => R_MadScience_TinkerTimeType;
private IEnumerable<DynamicVar> R_MadScience_Vars => new DynamicVar[11]

	{

		new DamageVar(12m, ValueProp.Move),

		new BlockVar(8m, ValueProp.Move),

		new PowerVar<WeakPower>("SappingWeak", 2m),

		new PowerVar<VulnerablePower>("SappingVulnerable", 2m),

		new HitCountVar("ViolenceHits", 3),

		new PowerVar<StranglePower>("ChokingDamage", 6m),

		new EnergyVar("EnergizedEnergy", 2),

		new CardsVar("WisdomCards", 3),

		new PowerVar<StrengthPower>("ExpertiseStrength", 2m),

		new PowerVar<DexterityPower>("ExpertiseDexterity", 2m),

		new DynamicVar("CuriousReduction", 1m)

	};
public CardType R_MadScience_TinkerTimeType

	{

		get

		{

			return R_MadScience__tinkerTimeType;

		}

		set

		{

			AssertMutable();

			R_MadScience__tinkerTimeType = value;

		}

	}
public TinkerTime.RiderEffect R_MadScience_TinkerTimeRider

	{

		get

		{

			return R_MadScience__tinkerTimeRider;

		}

		set

		{

			AssertMutable();

			R_MadScience__tinkerTimeRider = value;

		}

	}
private CardModel? R_MadScience_MockedChaosCard

	{

		get

		{

			return R_MadScience__mockedChaosCard;

		}

		set

		{

			AssertMutable();

			R_MadScience__mockedChaosCard = value;

		}

	}
private string R_MadScience_GetPortraitPath(CardType cardType)

	{

		return ImageHelper.GetImagePath("atlases/card_atlas.sprites/event/" + R_MadScience_GetPortraitFilename(cardType) + ".tres");

	}
private string R_MadScience_GetPortraitFilename(CardType cardType)

	{

		return cardType switch

		{

			CardType.Attack => "mad_science_attack", 

			CardType.Skill => "mad_science_skill", 

			CardType.Power => "mad_science_power", 

			CardType.None => "mad_science_attack", 

			_ => throw new InvalidOperationException($"Mad Science is invalid type {R_MadScience_TinkerTimeType}."), 

		};

	}
private async Task R_MadScience_ExecuteAttack(PlayerChoiceContext choiceContext, Creature target, CardPlay cardPlay)

	{

		int hitCount = ((R_MadScience_TinkerTimeRider != TinkerTime.RiderEffect.Violence) ? 1 : RoleVars("MadScience")["ViolenceHits"].IntValue);

		await DamageCmd.Attack(RoleVars("MadScience").Damage.BaseValue).WithHitCount(hitCount).FromCard(this, cardPlay)

			.Targeting(target)

			.WithHitFx("vfx/vfx_attack_slash")

			.Execute(choiceContext);

	}
private async Task R_MadScience_ExecuteSkill(CardPlay cardPlay)

	{

		await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("MadScience").Block, cardPlay);

	}
private async Task R_MadScience_ExecutePower(PlayerChoiceContext choiceContext)

	{

		await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

		switch (R_MadScience_TinkerTimeRider)

		{

		case TinkerTime.RiderEffect.Expertise:

			await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, RoleVars("MadScience")["ExpertiseStrength"].BaseValue, base.Owner.Creature, this);

			await PowerCmd.Apply<DexterityPower>(choiceContext, base.Owner.Creature, RoleVars("MadScience")["ExpertiseDexterity"].BaseValue, base.Owner.Creature, this);

			break;

		case TinkerTime.RiderEffect.Curious:

			await PowerCmd.Apply<CuriousPower>(choiceContext, base.Owner.Creature, RoleVars("MadScience")["CuriousReduction"].BaseValue, base.Owner.Creature, this);

			break;

		case TinkerTime.RiderEffect.Improvement:

			await PowerCmd.Apply<ImprovementPower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);

			break;

		}

	}
private async Task R_MadScience_ExecuteRider(TinkerTime.RiderEffect rider, Creature? target, PlayerChoiceContext choiceContext)

	{

		switch (rider)

		{

		case TinkerTime.RiderEffect.Sapping:

			await PowerCmd.Apply<WeakPower>(choiceContext, target, RoleVars("MadScience")["SappingWeak"].BaseValue, base.Owner.Creature, this);

			await PowerCmd.Apply<VulnerablePower>(choiceContext, target, RoleVars("MadScience")["SappingVulnerable"].BaseValue, base.Owner.Creature, this);

			break;

		case TinkerTime.RiderEffect.Choking:

			if(RoleVars("MadScience")["legacy099"].BaseValue>0) await PowerCmd.Apply<BetterCardsRoles_099_TeamStranglePower>(choiceContext,target,RoleVars("MadScience")["ChokingDamage"].BaseValue,base.Owner.Creature,this); else await PowerCmd.Apply<StranglePower>(choiceContext,target,RoleVars("MadScience")["ChokingDamage"].BaseValue,base.Owner.Creature,this);

			break;

		case TinkerTime.RiderEffect.Energized:

			await PlayerCmd.GainEnergy(RoleVars("MadScience")["EnergizedEnergy"].IntValue, base.Owner);

			break;

		case TinkerTime.RiderEffect.Wisdom:

			await CardPileCmd.Draw(choiceContext, RoleVars("MadScience")["WisdomCards"].IntValue, base.Owner);

			break;

		case TinkerTime.RiderEffect.Chaos:

		{

			CardModel cardModel = ((R_MadScience_MockedChaosCard == null) ? CardFactory.GetDistinctForCombat(base.Owner, base.Owner.Character.CardPool.GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint), 1, base.Owner.RunState.Rng.CombatCardGeneration).First() : R_MadScience_MockedChaosCard);

			if (RoleVars("MadScience")["legacy099"].BaseValue>0) cardModel.EnergyCost.SetThisTurnOrUntilPlayed(0); else cardModel.SetToFreeThisTurn();

			await CardPileCmd.AddGeneratedCardToCombat(cardModel, PileType.Hand, base.Owner);

			break;

		}

		default:

			throw new ArgumentOutOfRangeException("rider", rider, null);

		}

	}
public void R_MadScience_MockChaosCard(CardModel card)

	{

		AssertMutable();

		card.AssertMutable();

		R_MadScience_MockedChaosCard = card;

	}
}
public sealed class BetterCardsRole_114_MadScience():FoolPrototypeCard(RoleCatalog.Card("MadScience")) {  }