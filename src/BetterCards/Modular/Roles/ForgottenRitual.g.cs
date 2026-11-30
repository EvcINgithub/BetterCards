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
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_ForgottenRitual_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (R_ForgottenRitual_WasCardExhaustedThisTurn)
		{
			NGroundFireVfx child = NGroundFireVfx.Create(base.Owner.Creature, VfxColor.Purple);
			NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
			await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
			await PlayerCmd.GainEnergy(RoleVars("ForgottenRitual").Energy.IntValue, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_ForgottenRitual_Vars => new DynamicVar[]{new EnergyVar(3)};
private bool R_ForgottenRitual_WasCardExhaustedThisTurn => CombatManager.Instance.History.Entries.OfType<CardExhaustedEntry>().Any((CardExhaustedEntry e) => e.HappenedThisTurn(base.CombatState) && e.Actor == base.Owner.Creature);
}
public sealed class BetterCardsRole_114_ForgottenRitual():FoolPrototypeCard(RoleCatalog.Card("ForgottenRitual")) {  }