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
internal async Task R_FeelNoPain_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<FeelNoPainPower>(choiceContext, base.Owner.Creature, RoleVars("FeelNoPain")["Power"].BaseValue, base.Owner.Creature, this);
}
private const string R_FeelNoPain__powerVarName = "Power";
private IEnumerable<DynamicVar> R_FeelNoPain_Vars => new DynamicVar[]{new DynamicVar("Power", 3m)};
}
public sealed class BetterCardsRole_114_FeelNoPain():FoolPrototypeCard(RoleCatalog.Card("FeelNoPain")) {  }