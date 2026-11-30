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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Convergence_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PowerCmd.Apply<RetainHandPower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
}
internal async Task R_Convergence_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, base.Owner.Creature, RoleVars("Convergence").Energy.BaseValue, base.Owner.Creature, this);
}
internal async Task R_Convergence_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<StarNextTurnPower>(choiceContext, base.Owner.Creature, RoleVars("Convergence").Stars.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Convergence_Vars => new DynamicVar[2]
	{
		new EnergyVar(1),
		new StarsVar(1)
	};
}
public sealed class BetterCardsRole_114_Convergence():FoolPrototypeCard(RoleCatalog.Card("Convergence")) {  }