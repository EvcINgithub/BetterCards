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
internal async Task R_ChargeBattery_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("ChargeBattery").Block, cardPlay);
}
internal async Task R_ChargeBattery_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, base.Owner.Creature, RoleVars("ChargeBattery").Energy.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_ChargeBattery_Vars => new DynamicVar[2]
	{
		new BlockVar(7m, ValueProp.Move),
		new EnergyVar(1)
	};
}
public sealed class BetterCardsRole_114_ChargeBattery():FoolPrototypeCard(RoleCatalog.Card("ChargeBattery")) {  }