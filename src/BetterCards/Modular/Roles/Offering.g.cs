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
internal async Task R_Offering_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.Damage(choiceContext, base.Owner.Creature, RoleVars("Offering").HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
}
internal async Task R_Offering_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PlayerCmd.GainEnergy(RoleVars("Offering").Energy.IntValue, base.Owner);
}
internal async Task R_Offering_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("Offering").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_Offering_Vars => new DynamicVar[3]
	{
		new HpLossVar(6m),
		new EnergyVar(2),
		new CardsVar(3)
	};
}
public sealed class BetterCardsRole_114_Offering():FoolPrototypeCard(RoleCatalog.Card("Offering")) {  }