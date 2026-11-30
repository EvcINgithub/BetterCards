// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_DyingStar_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
IReadOnlyList<Creature> enemies = base.CombatState.HittableEnemies;
await DamageCmd.Attack(RoleVars("DyingStar").Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_starry_impact")
			.SpawningHitVfxOnEachCreature()
			.Execute(choiceContext);
foreach (Creature enemy in enemies)
		{
			await PowerCmd.Apply<DyingStarPower>(choiceContext, enemy, RoleVars("DyingStar")["StrengthLoss"].BaseValue, base.Owner.Creature, this);
			VfxCmd.PlayOnCreature(enemy, "vfx/vfx_attack_slash");
		}
}
private const string R_DyingStar__strengthLossKey = "StrengthLoss";
private IEnumerable<DynamicVar> R_DyingStar_Vars => new DynamicVar[2]
	{
		new DamageVar(9m, ValueProp.Move),
		new DynamicVar("StrengthLoss", 9m)
	};
}
public sealed class BetterCardsRole_114_DyingStar():FoolPrototypeCard(RoleCatalog.Card("DyingStar")) {  }