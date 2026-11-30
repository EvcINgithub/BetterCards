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
internal async Task R_Haze_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
R_Haze_SpawnVfx();
await Cmd.CustomScaledWait(0.2f, 0.4f);
await PowerCmd.Apply<PoisonPower>(choiceContext, base.CombatState?.HittableEnemies, RoleVars("Haze").Poison.BaseValue, base.Owner.Creature, this);
}
internal async Task R_Haze_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<WeakPower>(choiceContext, base.CombatState?.HittableEnemies, RoleVars("Haze").Weak.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Haze_Vars => new DynamicVar[2]
	{
		new PowerVar<PoisonPower>(4m),
		new PowerVar<WeakPower>(1m)
	};
private void R_Haze_SpawnVfx()
	{
		Node node = NCombatRoom.Instance?.CombatVfxContainer;
		if (node == null)
		{
			return;
		}
		NSmokyVignetteVfx child = NSmokyVignetteVfx.Create(new Color(0.8f, 0.8f, 0.3f, 0.66f), new Color(0f, 4f, 0f, 0.33f));
		node.AddChildSafely(child);
		foreach (Creature hittableEnemy in base.CombatState.HittableEnemies)
		{
			node.AddChildSafely(NSmokePuffVfx.Create(hittableEnemy, NSmokePuffVfx.SmokePuffColor.Green));
		}
	}
}
public sealed class BetterCardsRole_114_Haze():FoolPrototypeCard(RoleCatalog.Card("Haze")) {  }