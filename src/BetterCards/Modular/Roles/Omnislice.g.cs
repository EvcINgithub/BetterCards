// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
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
internal async Task R_Omnislice_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await using AttackContext context = await AttackCommand.CreateContextAsync(base.CombatState, choiceContext, cardPlay);
List<DamageResult> list = (await CreatureCmd.Damage(choiceContext, cardPlay.Target, RoleVars("Omnislice").Damage.BaseValue, ValueProp.Move, this, cardPlay)).ToList();
context.AddHit(list);
DamageResult damageResult = list.FirstOrDefault();
if (damageResult != null)
		{
			List<Creature> list2 = (from e in base.CombatState.GetTeammatesOf(damageResult.Receiver).Except(new Creature[]{cardPlay.Target})
				where e.IsHittable
				select e).ToList();
			if (list2.Count != 0)
			{
				context.AddHit(await CreatureCmd.Damage(choiceContext, list2, damageResult.TotalDamage + damageResult.OverkillDamage, ValueProp.Move, base.Owner.Creature, this, cardPlay, ModifyDamageHookType.Cap));
			}
		}
}
private IEnumerable<DynamicVar> R_Omnislice_Vars => new DynamicVar[]{new DamageVar(8m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Omnislice():FoolPrototypeCard(RoleCatalog.Card("Omnislice")) {  }