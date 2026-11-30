// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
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
internal async Task R_Malaise_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int powerAmount = ResolveEnergyXValue();
if ((RoleVars("Malaise")["upgradeMode"].BaseValue>0))
		{
			powerAmount++;
		}
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PowerCmd.Apply<StrengthPower>(choiceContext, cardPlay.Target, -powerAmount, base.Owner.Creature, this);
await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, powerAmount, base.Owner.Creature, this);
}
}
public sealed class BetterCardsRole_114_Malaise():FoolPrototypeCard(RoleCatalog.Card("Malaise")) {  }