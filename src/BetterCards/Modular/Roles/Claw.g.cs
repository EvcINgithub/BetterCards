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
internal async Task R_Claw_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Claw").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitVfxNode((Creature t) => NScratchVfx.Create(t, goingRight: true))
			.Execute(choiceContext);
IEnumerable<FoolPrototypeCard> enumerable = base.Owner.PlayerCombatState.AllCards.OfType<FoolPrototypeCard>().Where(c=>c.ActiveEffects.Any(e=>e.Template.StartsWith("Role.Claw.")));
decimal baseValue = RoleVars("Claw")["Increase"].BaseValue;
foreach (FoolPrototypeCard item in enumerable)
		{
			item.ForRoleEffects("Claw",()=>item.R_Claw_BuffFromClawPlay(baseValue));
		}
}
private const string R_Claw__increaseKey = "Increase";
private decimal R_Claw__extraDamageFromClawPlays {get=>(decimal)RoleState("Claw","_extraDamageFromClawPlays",0);set=>SetRoleState("Claw","_extraDamageFromClawPlays",value);}
private decimal R_Claw_ExtraDamageFromClawPlays
	{
		get
		{
			return R_Claw__extraDamageFromClawPlays;
		}
		set
		{
			AssertMutable();
			R_Claw__extraDamageFromClawPlays = value;
		}
	}
private IEnumerable<DynamicVar> R_Claw_Vars => new DynamicVar[2]
	{
		new DamageVar(3m, ValueProp.Move),
		new DynamicVar("Increase", 2m)
	};
protected void R_Claw_AfterDowngraded()
	{
		
		RoleVars("Claw").Damage.BaseValue += R_Claw_ExtraDamageFromClawPlays;
	}
private void R_Claw_BuffFromClawPlay(decimal extraDamage)
	{
		RoleVars("Claw").Damage.BaseValue += extraDamage;
		R_Claw_ExtraDamageFromClawPlays += extraDamage;
	}
}
public sealed class BetterCardsRole_114_Claw():FoolPrototypeCard(RoleCatalog.Card("Claw")) {  }