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
internal async Task R_Rampage_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Rampage").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
RoleVars("Rampage").Damage.BaseValue += RoleVars("Rampage")["Increase"].BaseValue;
R_Rampage_ExtraDamageFromPlays += RoleVars("Rampage")["Increase"].BaseValue;
}
private const string R_Rampage__increaseKey = "Increase";
private decimal R_Rampage__extraDamageFromPlays {get=>(decimal)RoleState("Rampage","_extraDamageFromPlays",0);set=>SetRoleState("Rampage","_extraDamageFromPlays",value);}
private IEnumerable<DynamicVar> R_Rampage_Vars => new DynamicVar[2]
	{
		new DamageVar(10m, ValueProp.Move),
		new DynamicVar("Increase", 5m)
	};
private decimal R_Rampage_ExtraDamageFromPlays
	{
		get
		{
			return R_Rampage__extraDamageFromPlays;
		}
		set
		{
			AssertMutable();
			R_Rampage__extraDamageFromPlays = value;
		}
	}
protected void R_Rampage_AfterDowngraded()
	{
		
		RoleVars("Rampage").Damage.BaseValue += R_Rampage_ExtraDamageFromPlays;
	}
}
public sealed class BetterCardsRole_114_Rampage():FoolPrototypeCard(RoleCatalog.Card("Rampage")) {  }