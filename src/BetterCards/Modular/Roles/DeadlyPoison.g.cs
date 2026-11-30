// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_DeadlyPoison_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NPoisonImpactVfx child = NPoisonImpactVfx.Create(cardPlay.Target);
NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PowerCmd.Apply<PoisonPower>(choiceContext, cardPlay.Target, RoleVars("DeadlyPoison").Poison.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_DeadlyPoison_Vars => new DynamicVar[]{new PowerVar<PoisonPower>(5m)};
}
public sealed class BetterCardsRole_114_DeadlyPoison():FoolPrototypeCard(RoleCatalog.Card("DeadlyPoison")) {  }