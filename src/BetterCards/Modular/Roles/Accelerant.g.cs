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
internal async Task R_Accelerant_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
await PowerCmd.Apply<AccelerantPower>(choiceContext, base.Owner.Creature, RoleVars("Accelerant")["Accelerant"].BaseValue, base.Owner.Creature, this);
}
private const string R_Accelerant__powerVarName = "Accelerant";
private IEnumerable<DynamicVar> R_Accelerant_Vars => new DynamicVar[]{new DynamicVar("Accelerant", 1m)};
}
public sealed class BetterCardsRole_114_Accelerant():FoolPrototypeCard(RoleCatalog.Card("Accelerant")) {  }