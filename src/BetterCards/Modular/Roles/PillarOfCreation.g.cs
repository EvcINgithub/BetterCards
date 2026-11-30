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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_PillarOfCreation_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<PillarOfCreationPower>(choiceContext, base.Owner.Creature, RoleVars("PillarOfCreation").Block.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_PillarOfCreation_Vars => new DynamicVar[]{new BlockVar(2m, ValueProp.Unpowered)};
}
public sealed class BetterCardsRole_114_PillarOfCreation():FoolPrototypeCard(RoleCatalog.Card("PillarOfCreation")) {  }