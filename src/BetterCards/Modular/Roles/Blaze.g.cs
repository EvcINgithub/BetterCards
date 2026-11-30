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
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Blaze_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<StrengthPower>(choiceContext, cardPlay.Target, RoleVars("Blaze").Strength.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Blaze_Vars => new DynamicVar[]{new PowerVar<StrengthPower>(5m)};
}
public sealed class BetterCardsRole_114_Blaze():FoolPrototypeCard(RoleCatalog.Card("Blaze")) { public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly; }