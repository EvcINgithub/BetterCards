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
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_LegSweep_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("LegSweep").Block, cardPlay);
}
internal async Task R_LegSweep_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, RoleVars("LegSweep").Weak.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_LegSweep_Vars => new DynamicVar[2]
	{
		new BlockVar(11m, ValueProp.Move),
		new PowerVar<WeakPower>(2m)
	};
}
public sealed class BetterCardsRole_114_LegSweep():FoolPrototypeCard(RoleCatalog.Card("LegSweep")) {  }