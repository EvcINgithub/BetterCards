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
internal async Task R_Darkness_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await OrbCmd.Channel<DarkOrb>(choiceContext, base.Owner);
}
internal async Task R_Darkness_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<OrbModel> enumerable = base.Owner.PlayerCombatState.OrbQueue.Orbs.Where((OrbModel orb) => orb is DarkOrb);
int triggerCount = ((!(RoleVars("Darkness")["upgradeMode"].BaseValue>0)) ? 1 : 2);
foreach (OrbModel darknessOrb in enumerable)
		{
			for (int i = 0; i < triggerCount; i++)
			{
				await OrbCmd.Passive(choiceContext, darknessOrb, null);
			}
		}
}
}
public sealed class BetterCardsRole_114_Darkness():FoolPrototypeCard(RoleCatalog.Card("Darkness")) {  }