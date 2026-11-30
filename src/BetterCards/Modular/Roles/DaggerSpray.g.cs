// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using Godot;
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
internal async Task R_DaggerSpray_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
SfxCmd.Play("event:/sfx/characters/silent/silent_dagger_spray");
await DamageCmd.Attack(RoleVars("DaggerSpray").Damage.BaseValue).WithHitCount(RoleVars("DaggerSpray").HitCount.IntValue).FromCard(this, cardPlay)
			.TargetingAllOpponents(base.CombatState)
			.WithAttackerFx(() => NDaggerSprayFlurryVfx.Create(base.Owner.Creature, new Color("#b1ccca"), goingRight: true))
			.BeforeDamage(delegate
			{
				IReadOnlyList<Creature> hittableEnemies = base.CombatState.HittableEnemies;
				foreach (Creature item in hittableEnemies)
				{
					NDaggerSprayImpactVfx child = NDaggerSprayImpactVfx.Create(item, new Color("#b1ccca"), goingRight: true);
					NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
				}
				return Task.CompletedTask;
			})
			.Execute(choiceContext);
}
private const string R_DaggerSpray__daggerSpraySfx = "event:/sfx/characters/silent/silent_dagger_spray";
private IEnumerable<DynamicVar> R_DaggerSpray_Vars => new DynamicVar[2]
	{
		new DamageVar(4m, ValueProp.Move),
		new HitCountVar(2)
	};
}
public sealed class BetterCardsRole_114_DaggerSpray():FoolPrototypeCard(RoleCatalog.Card("DaggerSpray")) {  }