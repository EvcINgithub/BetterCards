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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_CreativeAi_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
await PowerCmd.Apply<CreativeAiPower>(choiceContext, base.Owner.Creature, RoleVars("CreativeAi")["CreativeAi"].BaseValue, base.Owner.Creature, this);
}
private const string R_CreativeAi__creativeAiKey = "CreativeAi";
private IEnumerable<DynamicVar> R_CreativeAi_Vars => new DynamicVar[]{new DynamicVar("CreativeAi", 1m)};
}
public sealed class BetterCardsRole_114_CreativeAi():FoolPrototypeCard(RoleCatalog.Card("CreativeAi")) {  }