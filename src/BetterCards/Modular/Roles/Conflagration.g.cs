// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Conflagration_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IReadOnlyList<Creature> hittableEnemies = base.CombatState.HittableEnemies;
foreach (Creature item in hittableEnemies)
		{
			NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NGroundFireVfx.Create(item));
		}
await DamageCmd.Attack(RoleVars("Conflagration").Damage.BaseValue).WithHitCount(RoleVars("Conflagration").HitCount.IntValue).FromCard(this, cardPlay)
			.TargetingAllOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_attack_blunt", null, "heavy_attack.mp3")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_Conflagration_Vars => new DynamicVar[2]
	{
		new DamageVar(2m, ValueProp.Move),
		new HitCountVar(4)
	};
}
public sealed class BetterCardsRole_114_Conflagration():FoolPrototypeCard(RoleCatalog.Card("Conflagration")) {  }