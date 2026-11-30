// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Bloodletting_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
VfxCmd.PlayOnCreatureCenter(base.Owner.Creature, "vfx/vfx_bloody_impact");
await CreatureCmd.Damage(choiceContext, base.Owner.Creature, RoleVars("Bloodletting").HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
}
internal async Task R_Bloodletting_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PlayerCmd.GainEnergy(RoleVars("Bloodletting").Energy.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_Bloodletting_Vars => new DynamicVar[2]
	{
		new HpLossVar(3m),
		new EnergyVar(2)
	};
}
public sealed class BetterCardsRole_114_Bloodletting():FoolPrototypeCard(RoleCatalog.Card("Bloodletting")) {  }