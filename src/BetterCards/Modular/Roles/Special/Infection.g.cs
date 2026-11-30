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
internal async Task R_Infection_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
private IEnumerable<DynamicVar> R_Infection_Vars => new DynamicVar[]{new DamageVar(3m, ValueProp.Unpowered | ValueProp.Move)};
protected async Task R_Infection_OnTurnEndInHand(PlayerChoiceContext choiceContext)

	{

		VfxCmd.PlayOnCreatureCenter(base.Owner.Creature, "vfx/vfx_bloody_impact");

		NWormyImpactVfx nWormyImpactVfx = NWormyImpactVfx.Create(base.Owner.Creature);

		if (nWormyImpactVfx != null)

		{

			NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(nWormyImpactVfx);

		}

		await CreatureCmd.Damage(choiceContext, base.Owner.Creature, RoleVars("Infection").Damage, this, null);

	}
}
public sealed class BetterCardsRole_114_Infection():FoolPrototypeCard(RoleCatalog.Card("Infection")) { public override bool HasBuiltInOverlay => true; }