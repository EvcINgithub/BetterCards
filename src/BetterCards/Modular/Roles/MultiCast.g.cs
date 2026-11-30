// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_MultiCast_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
int evokeCount = ResolveEnergyXValue();
if ((RoleVars("MultiCast")["upgradeMode"].BaseValue>0))
		{
			evokeCount++;
		}
for (int i = 0; i < evokeCount; i++)
		{
			await OrbCmd.EvokeNext(choiceContext, base.Owner, i == evokeCount - 1);
			await Cmd.Wait(0.25f);
		}
}
}
public sealed class BetterCardsRole_114_MultiCast():FoolPrototypeCard(RoleCatalog.Card("MultiCast")) {  }