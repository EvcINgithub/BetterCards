// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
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
internal async Task R_Maul_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Maul").Damage.BaseValue).WithHitCount(RoleVars("Maul").HitCount.IntValue).FromCard(this, cardPlay)

			.Targeting(cardPlay.Target)

			.WithHitVfxNode((Creature t) => NScratchVfx.Create(t, goingRight: true))

			.Execute(choiceContext);
IEnumerable<FoolPrototypeCard> enumerable = base.Owner.PlayerCombatState.AllCards.OfType<FoolPrototypeCard>().Where(c=>c.ActiveEffects.Any(e=>e.Template.StartsWith("Role.Maul.")));
decimal baseValue = RoleVars("Maul")["Increase"].BaseValue;
foreach (FoolPrototypeCard item in enumerable)

		{

			item.ForRoleEffects("Maul",()=>item.R_Maul_BuffFromMaulPlay(baseValue));

		}
}
private const string R_Maul__increaseKey = "Increase";
private decimal R_Maul__extraDamageFromMaulPlays {get=>(decimal)RoleState("Maul","_extraDamageFromMaulPlays",0);set=>SetRoleState("Maul","_extraDamageFromMaulPlays",value);}
private decimal R_Maul_ExtraDamageFromMaulPlays

	{

		get

		{

			return R_Maul__extraDamageFromMaulPlays;

		}

		set

		{

			AssertMutable();

			R_Maul__extraDamageFromMaulPlays = value;

		}

	}
private IEnumerable<DynamicVar> R_Maul_Vars => new DynamicVar[3]

	{

		new DamageVar(5m, ValueProp.Move),

		new HitCountVar(2),

		new DynamicVar("Increase", 2m)

	};
protected void R_Maul_AfterDowngraded()

	{

		

		RoleVars("Maul").Damage.BaseValue += R_Maul_ExtraDamageFromMaulPlays;

	}
private void R_Maul_BuffFromMaulPlay(decimal extraDamage)

	{

		RoleVars("Maul").Damage.BaseValue += extraDamage;

		R_Maul_ExtraDamageFromMaulPlays += extraDamage;

	}
}
public sealed class BetterCardsRole_114_Maul():FoolPrototypeCard(RoleCatalog.Card("Maul")) {  }