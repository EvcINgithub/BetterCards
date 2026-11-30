// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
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
internal async Task R_Misery_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
Dictionary<PowerModel, int> debuffAmounts = (from p in cardPlay.Target.Powers
			where p.TypeForCurrentAmount == PowerType.Debuff
			select ((PowerModel)p.ClonePreservingMutability(), Amount: p.Amount)).ToDictionary();
foreach (KeyValuePair<PowerModel, int> item in debuffAmounts)
		{
			PowerModel key = item.Key;
			ITemporaryPower temporaryPower = key as ITemporaryPower;
			if (temporaryPower != null)
			{
				KeyValuePair<PowerModel, int> keyValuePair = debuffAmounts.FirstOrDefault<KeyValuePair<PowerModel, int>>((KeyValuePair<PowerModel, int> p) => p.Key.Id == temporaryPower.InternallyAppliedPower.Id);
				if (keyValuePair.Key != null)
				{
					debuffAmounts[keyValuePair.Key] += item.Value;
				}
			}
		}
await DamageCmd.Attack(RoleVars("Misery").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
foreach (Creature enemy in base.CombatState.HittableEnemies)
		{
			if (enemy == cardPlay.Target)
			{
				continue;
			}
			foreach (KeyValuePair<PowerModel, int> item2 in debuffAmounts)
			{
				if (item2.Value != 0)
				{
					PowerModel powerModel = PowerCmd.FindExistingInstanceForStacking(item2.Key, enemy, item2.Key.Applier);
					if (powerModel != null)
					{
						await PowerCmd.ModifyAmount(choiceContext, powerModel, item2.Value, item2.Key.Applier, this);
						continue;
					}
					PowerModel power = (PowerModel)item2.Key.ClonePreservingMutability();
					await PowerCmd.Apply(choiceContext, power, enemy, item2.Value, item2.Key.Applier, this);
				}
			}
		}
}
private IEnumerable<DynamicVar> R_Misery_Vars => new DynamicVar[]{new DamageVar(7m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Misery():FoolPrototypeCard(RoleCatalog.Card("Misery")) {  }