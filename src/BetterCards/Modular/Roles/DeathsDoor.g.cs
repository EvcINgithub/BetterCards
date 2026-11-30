// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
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
internal async Task R_DeathsDoor_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
int blockGains = 1;
if (R_DeathsDoor_WasDoomAppliedThisTurn)
		{
			blockGains += RoleVars("DeathsDoor").Repeat.IntValue;
		}
for (int i = 0; i < blockGains; i++)
		{
			await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("DeathsDoor").Block, cardPlay);
		}
}
private IEnumerable<DynamicVar> R_DeathsDoor_Vars => new DynamicVar[2]
	{
		new BlockVar(6m, ValueProp.Move),
		new RepeatVar(2)
	};
private bool R_DeathsDoor_WasDoomAppliedThisTurn => CombatManager.Instance.History.Entries.OfType<PowerReceivedEntry>().Any((PowerReceivedEntry e) => e.HappenedThisTurn(base.CombatState) && e.Power is DoomPower && e.Applier == base.Owner.Creature);
}
public sealed class BetterCardsRole_114_DeathsDoor():FoolPrototypeCard(RoleCatalog.Card("DeathsDoor")) {  }