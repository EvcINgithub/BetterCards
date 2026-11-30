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
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_BelieveInYou_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PlayerCmd.GainEnergy(RoleVars("BelieveInYou").Energy.IntValue, cardPlay.Target.Player);
}
private IEnumerable<DynamicVar> R_BelieveInYou_Vars => new DynamicVar[]{new EnergyVar(2)};
}
public sealed class BetterCardsRole_114_BelieveInYou():FoolPrototypeCard(RoleCatalog.Card("BelieveInYou")) { public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly; }