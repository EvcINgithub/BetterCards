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
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_TheScythe_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("TheScythe").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
int intValue = RoleVars("TheScythe")["Increase"].IntValue;
R_TheScythe_BuffFromPlay(intValue);
if(base.DeckVersion is FoolPrototypeCard deck)deck.ForRoleEffects("TheScythe",()=>deck.R_TheScythe_BuffFromPlay(intValue),RoleEffect("TheScythe").InstanceId);
}
private const string R_TheScythe__increaseKey = "Increase";
private const int R_TheScythe__baseDamage = 13;
private int R_TheScythe__currentDamage {get=>(int)RoleState("TheScythe","_currentDamage",13);set=>SetRoleState("TheScythe","_currentDamage",value);}
private int R_TheScythe__increasedDamage {get=>(int)RoleState("TheScythe","_increasedDamage",0);set=>SetRoleState("TheScythe","_increasedDamage",value);}
public int R_TheScythe_CurrentDamage
	{
		get
		{
			return R_TheScythe__currentDamage;
		}
		set
		{
			AssertMutable();
			R_TheScythe__currentDamage = value;
			RoleVars("TheScythe").Damage.BaseValue = R_TheScythe__currentDamage;
		}
	}
public int R_TheScythe_IncreasedDamage
	{
		get
		{
			return R_TheScythe__increasedDamage;
		}
		set
		{
			AssertMutable();
			R_TheScythe__increasedDamage = value;
		}
	}
private IEnumerable<DynamicVar> R_TheScythe_Vars => new DynamicVar[2]
	{
		new DamageVar(R_TheScythe_CurrentDamage, ValueProp.Move),
		new IntVar("Increase", 5m)
	};
protected void R_TheScythe_AfterDowngraded()
	{
		R_TheScythe_UpdateDamage();
	}
private void R_TheScythe_BuffFromPlay(int extraDamage)
	{
		R_TheScythe_IncreasedDamage += extraDamage;
		R_TheScythe_UpdateDamage();
	}
private void R_TheScythe_UpdateDamage()
	{
		R_TheScythe_CurrentDamage = (int)RoleConfiguredValue("TheScythe","Damage") + R_TheScythe_IncreasedDamage;
	}
}
public sealed class BetterCardsRole_114_TheScythe():FoolPrototypeCard(RoleCatalog.Card("TheScythe")) {  }