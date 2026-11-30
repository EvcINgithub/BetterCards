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
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Spinner_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
if ((RoleVars("Spinner")["upgradeMode"].BaseValue>0))
		{
			await OrbCmd.Channel<GlassOrb>(new ThrowingPlayerChoiceContext(), base.Owner);
		}
}
internal async Task R_Spinner_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<SpinnerPower>(choiceContext, base.Owner.Creature, RoleVars("Spinner")["SpinnerPower"].BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Spinner_Vars => new DynamicVar[]{new PowerVar<SpinnerPower>(1m)};
}
public sealed class BetterCardsRole_114_Spinner():FoolPrototypeCard(RoleCatalog.Card("Spinner")) {  }