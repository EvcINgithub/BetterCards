// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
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
internal async Task R_Beckon_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
private IEnumerable<DynamicVar> R_Beckon_Vars => new DynamicVar[]{new HpLossVar(6m)};
protected async Task R_Beckon_OnTurnEndInHand(PlayerChoiceContext choiceContext)

	{

		await CreatureCmd.Damage(choiceContext, base.Owner.Creature, RoleVars("Beckon").HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, null);

	}
}
public sealed class BetterCardsRole_114_Beckon():FoolPrototypeCard(RoleCatalog.Card("Beckon")) {  }