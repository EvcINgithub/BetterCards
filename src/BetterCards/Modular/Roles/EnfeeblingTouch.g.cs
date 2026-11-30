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
internal async Task R_EnfeeblingTouch_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PowerCmd.Apply<EnfeeblingTouchPower>(choiceContext, cardPlay.Target, RoleVars("EnfeeblingTouch")["StrengthLoss"].BaseValue, base.Owner.Creature, this);
}
private const string R_EnfeeblingTouch__strengthLossKey = "StrengthLoss";
private IEnumerable<DynamicVar> R_EnfeeblingTouch_Vars => new DynamicVar[]{new DynamicVar("StrengthLoss", 8m)};
}
public sealed class BetterCardsRole_114_EnfeeblingTouch():FoolPrototypeCard(RoleCatalog.Card("EnfeeblingTouch")) {  }