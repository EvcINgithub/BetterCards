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
internal async Task R_Equilibrium_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("Equilibrium").Block, cardPlay);
}
internal async Task R_Equilibrium_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<RetainHandPower>(choiceContext, base.Owner.Creature, RoleVars("Equilibrium")["Equilibrium"].BaseValue, base.Owner.Creature, this);
}
private const string R_Equilibrium__equilibriumKey = "Equilibrium";
private IEnumerable<DynamicVar> R_Equilibrium_Vars => new DynamicVar[2]
	{
		new BlockVar(13m, ValueProp.Move),
		new DynamicVar("Equilibrium", 1m)
	};
}
public sealed class BetterCardsRole_114_Equilibrium():FoolPrototypeCard(RoleCatalog.Card("Equilibrium")) {  }