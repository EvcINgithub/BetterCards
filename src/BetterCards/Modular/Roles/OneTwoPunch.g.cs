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
internal async Task R_OneTwoPunch_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<OneTwoPunchPower>(choiceContext, base.Owner.Creature, RoleVars("OneTwoPunch")["Attacks"].BaseValue, base.Owner.Creature, this);
}
private const string R_OneTwoPunch__attacksKey = "Attacks";
private IEnumerable<DynamicVar> R_OneTwoPunch_Vars => new DynamicVar[]{new DynamicVar("Attacks", 1m)};
}
public sealed class BetterCardsRole_114_OneTwoPunch():FoolPrototypeCard(RoleCatalog.Card("OneTwoPunch")) {  }