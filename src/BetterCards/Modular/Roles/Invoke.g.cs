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
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Invoke_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, Necrobinder.GetSummonAnimIfApplicable(base.Owner.Character), Necrobinder.GetSummonDelayIfApplicable(base.Owner.Character));
await PowerCmd.Apply<SummonNextTurnPower>(choiceContext, base.Owner.Creature, RoleVars("Invoke").Summon.IntValue, base.Owner.Creature, this);
}
internal async Task R_Invoke_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, base.Owner.Creature, RoleVars("Invoke").Energy.IntValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Invoke_Vars => new DynamicVar[2]
	{
		new SummonVar(2m),
		new EnergyVar(2)
	};
}
public sealed class BetterCardsRole_114_Invoke():FoolPrototypeCard(RoleCatalog.Card("Invoke")) {  }