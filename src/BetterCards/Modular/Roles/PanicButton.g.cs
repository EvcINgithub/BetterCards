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
internal async Task R_PanicButton_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("PanicButton").Block, cardPlay);
}
internal async Task R_PanicButton_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<NoBlockPower>(choiceContext, base.Owner.Creature, RoleVars("PanicButton")["Turns"].BaseValue, base.Owner.Creature, this);
}
private const string R_PanicButton__turnsKey = "Turns";
private IEnumerable<DynamicVar> R_PanicButton_Vars => new DynamicVar[2]
	{
		new BlockVar(30m, ValueProp.Move),
		new DynamicVar("Turns", 2m)
	};
}
public sealed class BetterCardsRole_114_PanicButton():FoolPrototypeCard(RoleCatalog.Card("PanicButton")) {  }