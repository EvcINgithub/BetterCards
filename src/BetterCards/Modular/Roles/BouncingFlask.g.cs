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
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.TestSupport;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_BouncingFlask_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
Vector2 lastPos = Vector2.Zero;
for (int i = 0; i < RoleVars("BouncingFlask").Repeat.IntValue; i++)
		{
			Creature enemy = base.Owner.RunState.Rng.CombatTargets.NextItem(base.CombatState.HittableEnemies);
			if (enemy == null)
			{
				continue;
			}
			if (TestMode.IsOff)
			{
				if (i == 0)
				{
					lastPos = NCombatRoom.Instance.GetCreatureNode(base.Owner.Creature).VfxSpawnPosition;
				}
				NCreature targetNode = NCombatRoom.Instance.GetCreatureNode(enemy);
				if (targetNode != null)
				{
					NItemThrowVfx child = NItemThrowVfx.Create(lastPos, targetNode.GetBottomOfHitbox(), ModelDb.Potion<PoisonPotion>().Image);
					NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(child);
					lastPos = targetNode.VfxSpawnPosition;
					await Cmd.Wait(0.5f);
					NSplashVfx child2 = NSplashVfx.Create(targetNode.VfxSpawnPosition, R_BouncingFlask__vfxTint);
					NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(child2);
					NLiquidOverlayVfx child3 = NLiquidOverlayVfx.Create(enemy, R_BouncingFlask__vfxTint);
					NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(child3);
					NGaseousImpactVfx child4 = NGaseousImpactVfx.Create(targetNode.VfxSpawnPosition, R_BouncingFlask__vfxTint);
					NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(child4);
				}
			}
			await PowerCmd.Apply<PoisonPower>(choiceContext, enemy, RoleVars("BouncingFlask").Poison.BaseValue, base.Owner.Creature, this);
		}
}
private readonly Color R_BouncingFlask__vfxTint = new Color("83eb85");
private IEnumerable<DynamicVar> R_BouncingFlask_Vars => new DynamicVar[2]
	{
		new PowerVar<PoisonPower>(3m),
		new RepeatVar(3)
	};
}
public sealed class BetterCardsRole_114_BouncingFlask():FoolPrototypeCard(RoleCatalog.Card("BouncingFlask")) {  }