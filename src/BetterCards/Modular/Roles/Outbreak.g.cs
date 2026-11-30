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
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Outbreak_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
foreach (Creature hittableEnemy in base.CombatState.HittableEnemies)
		{
			NPoisonImpactVfx child = NPoisonImpactVfx.Create(hittableEnemy);
			NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
			await PowerCmd.Apply<PoisonPower>(choiceContext, hittableEnemy, RoleVars("Outbreak").Poison.BaseValue, base.Owner.Creature, this);
		}
}
internal async Task R_Outbreak_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
foreach (Creature hittableEnemy2 in base.CombatState.HittableEnemies)
		{
			PoisonPower power = hittableEnemy2.GetPower<PoisonPower>();
			if (power != null)
			{
				await power.Trigger();
			}
		}
}
private IEnumerable<DynamicVar> R_Outbreak_Vars => new DynamicVar[]{new PowerVar<PoisonPower>(9m)};
}
public sealed class BetterCardsRole_114_Outbreak():FoolPrototypeCard(RoleCatalog.Card("Outbreak")) {  }