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
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Dualcast_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (base.Owner.PlayerCombatState.OrbQueue.Orbs.Count > 0)
		{
			await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
			await OrbCmd.EvokeNext(choiceContext, base.Owner, dequeue: false);
			await Cmd.CustomScaledWait(0.1f, 0.25f);
			await OrbCmd.EvokeNext(choiceContext, base.Owner);
		}
}
}
public sealed class BetterCardsRole_114_Dualcast():FoolPrototypeCard(RoleCatalog.Card("Dualcast")) {  }