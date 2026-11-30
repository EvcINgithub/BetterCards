// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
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
internal async Task R_KinglyPunch_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("KinglyPunch").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
private const string R_KinglyPunch__increaseKey = "Increase";
private decimal R_KinglyPunch__extraDamage {get=>(decimal)RoleState("KinglyPunch","_extraDamage",0);set=>SetRoleState("KinglyPunch","_extraDamage",value);}
private decimal R_KinglyPunch_ExtraDamage
	{
		get
		{
			return R_KinglyPunch__extraDamage;
		}
		set
		{
			AssertMutable();
			R_KinglyPunch__extraDamage = value;
		}
	}
private IEnumerable<DynamicVar> R_KinglyPunch_Vars => new DynamicVar[2]
	{
		new DamageVar(8m, ValueProp.Move),
		new DynamicVar("Increase", 4m)
	};
public Task R_KinglyPunch_AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
	{
		if (card != this)
		{
			return Task.CompletedTask;
		}
		decimal baseValue = RoleVars("KinglyPunch")["Increase"].BaseValue;
		RoleVars("KinglyPunch").Damage.BaseValue += baseValue;
		R_KinglyPunch_ExtraDamage += baseValue;
		return Task.CompletedTask;
	}
protected void R_KinglyPunch_AfterDowngraded()
	{
		
		RoleVars("KinglyPunch").Damage.BaseValue += R_KinglyPunch_ExtraDamage;
	}
}
public sealed class BetterCardsRole_114_KinglyPunch():FoolPrototypeCard(RoleCatalog.Card("KinglyPunch")) {  }