// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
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
internal async Task R_Thrash_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Thrash").Damage.BaseValue).WithHitCount(RoleVars("Thrash").HitCount.IntValue).FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_thrash")
			.Execute(choiceContext);
CardPile pile = PileType.Hand.GetPile(base.Owner);
CardModel cardModel = base.Owner.RunState.Rng.CombatCardSelection.NextItem(pile.Cards.Where((CardModel c) => c.Type == CardType.Attack));
if (cardModel != null)
		{
			decimal damage = default(decimal);
			if (RoleDynamicVarsOf(cardModel).ContainsKey("CalculatedDamage"))
			{
				damage = RoleDynamicVarsOf(cardModel).CalculatedDamage.Calculate(null);
			}
			else if (RoleDynamicVarsOf(cardModel).ContainsKey("Damage"))
			{
				damage = RoleDynamicVarsOf(cardModel).Damage.BaseValue;
			}
			else if (RoleDynamicVarsOf(cardModel).ContainsKey("OstyDamage"))
			{
				damage = RoleDynamicVarsOf(cardModel).OstyDamage.BaseValue;
			}
			else
			{
				Log.Warn(base.Id.Entry + " exhausted attack card " + cardModel.Id.Entry + " that did not have an appropriate damage var!");
			}
			damage = Hook.ModifyDamage(base.Owner.RunState, base.Owner.Creature.CombatState, null, base.Owner.Creature, damage, ValueProp.Move, cardModel, null, ModifyDamageHookType.All, CardPreviewMode.None, out IEnumerable<AbstractModel> _);
			RoleVars("Thrash").Damage.BaseValue += damage;
			R_Thrash_ExtraDamage += damage;
			await CardCmd.Exhaust(choiceContext, cardModel);
		}
}
private decimal R_Thrash__extraDamage {get=>(decimal)RoleState("Thrash","_extraDamage",0);set=>SetRoleState("Thrash","_extraDamage",value);}
private IEnumerable<DynamicVar> R_Thrash_Vars => new DynamicVar[2]
	{
		new DamageVar(4m, ValueProp.Move),
		new HitCountVar(2)
	};
private decimal R_Thrash_ExtraDamage
	{
		get
		{
			return R_Thrash__extraDamage;
		}
		set
		{
			AssertMutable();
			R_Thrash__extraDamage = value;
		}
	}
protected void R_Thrash_AfterDowngraded()
	{
		
		RoleVars("Thrash").Damage.BaseValue += R_Thrash_ExtraDamage;
	}
}
public sealed class BetterCardsRole_114_Thrash():FoolPrototypeCard(RoleCatalog.Card("Thrash")) {  }