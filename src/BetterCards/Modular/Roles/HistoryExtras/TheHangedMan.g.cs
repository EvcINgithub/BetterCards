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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_TheHangedMan_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.Damage(choiceContext, base.Owner.Creature, RoleVars("TheHangedMan").HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
}
internal async Task R_TheHangedMan_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<ExtraTurnPower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, null);
}
private IEnumerable<DynamicVar> R_TheHangedMan_Vars => new DynamicVar[]{new HpLossVar(6m)};
}
public sealed class BetterCardsRole_114_TheHangedMan():FoolPrototypeCard(RoleCatalog.Card("TheHangedMan")) {  }