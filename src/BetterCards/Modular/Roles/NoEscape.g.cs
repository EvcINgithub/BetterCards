// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_NoEscape_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PowerCmd.Apply<DoomPower>(choiceContext, cardPlay.Target, ((CalculatedVar)RoleVars("NoEscape")["CalculatedDoom"]).Calculate(cardPlay.Target), base.Owner.Creature, this);
}
private const string R_NoEscape__calculatedDoomKey = "CalculatedDoom";
private const string R_NoEscape__doomThresholdKey = "DoomThreshold";
private IEnumerable<DynamicVar> R_NoEscape_Vars => new DynamicVar[4]
	{
		new DynamicVar("DoomThreshold", 10m),
		new CalculationBaseVar(10m),
		new CalculationExtraVar(5m),
		new CalculatedVar("CalculatedDoom").WithMultiplier(delegate(CardModel card, Creature? target)
		{
			int num = target?.GetPowerAmount<DoomPower>() ?? 0;
			decimal baseValue = ((FoolPrototypeCard)card).RoleVars("NoEscape")["DoomThreshold"].BaseValue;
			return Math.Floor((decimal)num / baseValue);
		})
	};
}
public sealed class BetterCardsRole_114_NoEscape():FoolPrototypeCard(RoleCatalog.Card("NoEscape")) {  }