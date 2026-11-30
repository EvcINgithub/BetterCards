// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Quadcast_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (base.Owner.PlayerCombatState.OrbQueue.Orbs.Count <= 0)
		{
			return;
		}
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
for (int i = 0; i < RoleVars("Quadcast").Repeat.IntValue; i++)
		{
			await OrbCmd.EvokeNext(choiceContext, base.Owner, i == RoleVars("Quadcast").Repeat.IntValue - 1);
			if (i != RoleVars("Quadcast").Repeat.IntValue - 1)
			{
				await Cmd.CustomScaledWait(0.15f, 0.25f);
			}
		}
}
private IEnumerable<DynamicVar> R_Quadcast_Vars => new DynamicVar[]{new RepeatVar(4)};
}
public sealed class BetterCardsRole_114_Quadcast():FoolPrototypeCard(RoleCatalog.Card("Quadcast")) {  }