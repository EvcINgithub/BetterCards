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
internal async Task R_FeedingFrenzy_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
decimal baseValue = RoleVars("FeedingFrenzy").Strength.BaseValue;
await PowerCmd.Apply<FeedingFrenzyPower>(choiceContext, base.Owner.Creature, baseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_FeedingFrenzy_Vars => new DynamicVar[]{new PowerVar<StrengthPower>(5m)};
}
public sealed class BetterCardsRole_114_FeedingFrenzy():FoolPrototypeCard(RoleCatalog.Card("FeedingFrenzy")) {  }