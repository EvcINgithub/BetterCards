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
internal async Task R_BorrowedTime_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PlayerCmd.GainEnergy(RoleVars("BorrowedTime").Energy.BaseValue, base.Owner);
}
internal async Task R_BorrowedTime_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<BorrowedTimePower>(choiceContext, base.Owner.Creature, RoleVars("BorrowedTime")["ExtraCost"].BaseValue, base.Owner.Creature, this);
}
private const string R_BorrowedTime__extraCostKey = "ExtraCost";
private IEnumerable<DynamicVar> R_BorrowedTime_Vars => new DynamicVar[2]
	{
		new EnergyVar(4),
		new EnergyVar("ExtraCost", 1)
	};
}
public sealed class BetterCardsRole_114_BorrowedTime():FoolPrototypeCard(RoleCatalog.Card("BorrowedTime")) {  }