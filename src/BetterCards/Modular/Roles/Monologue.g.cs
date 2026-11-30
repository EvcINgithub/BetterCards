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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Monologue_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
MonologuePower monologuePower = await PowerCmd.Apply<MonologuePower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
if (monologuePower != null)
		{
			monologuePower.DynamicVars.Strength.BaseValue = RoleVars("Monologue")["Power"].BaseValue;
		}
}
private const string R_Monologue__powerKey = "Power";
private IEnumerable<DynamicVar> R_Monologue_Vars => new DynamicVar[]{new DynamicVar("Power", 1m)};
}
public sealed class BetterCardsRole_114_Monologue():FoolPrototypeCard(RoleCatalog.Card("Monologue")) {  }