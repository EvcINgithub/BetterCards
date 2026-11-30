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
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Tempest_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
int numOfOrbs = ResolveEnergyXValue();
if ((RoleVars("Tempest")["upgradeMode"].BaseValue>0))
		{
			numOfOrbs++;
		}
for (int i = 0; i < numOfOrbs; i++)
		{
			await OrbCmd.Channel<LightningOrb>(choiceContext, base.Owner);
		}
}
}
public sealed class BetterCardsRole_114_Tempest():FoolPrototypeCard(RoleCatalog.Card("Tempest")) {  }