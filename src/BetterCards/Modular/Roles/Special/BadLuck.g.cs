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
internal async Task R_BadLuck_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
private IEnumerable<DynamicVar> R_BadLuck_Vars => new DynamicVar[]{new HpLossVar(13m)};
protected async Task R_BadLuck_OnTurnEndInHand(PlayerChoiceContext choiceContext)

	{

		await Cmd.Wait(0.25f);

		await CreatureCmd.Damage(choiceContext, base.Owner.Creature, RoleVars("BadLuck").HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, null);

	}
}
public sealed class BetterCardsRole_114_BadLuck():FoolPrototypeCard(RoleCatalog.Card("BadLuck")) { public override bool CanBeGeneratedByModifiers => false; }