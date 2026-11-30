// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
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
internal async Task R_FlameBarrier_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NFireBurningVfx child = NFireBurningVfx.Create(base.Owner.Creature, 0.75f, goingRight: false);
NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("FlameBarrier").Block, cardPlay);
}
internal async Task R_FlameBarrier_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<FlameBarrierPower>(choiceContext, base.Owner.Creature, RoleVars("FlameBarrier")["DamageBack"].BaseValue, base.Owner.Creature, this);
}
private const string R_FlameBarrier__damageBackKey = "DamageBack";
private IEnumerable<DynamicVar> R_FlameBarrier_Vars => new DynamicVar[2]
	{
		new BlockVar(12m, ValueProp.Move),
		new DynamicVar("DamageBack", 4m)
	};
}
public sealed class BetterCardsRole_114_FlameBarrier():FoolPrototypeCard(RoleCatalog.Card("FlameBarrier")) {  }