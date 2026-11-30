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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_MinionDiveBomb_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("MinionDiveBomb").Damage.BaseValue).FromCard(this, cardPlay).WithAttackerAnim("Cast", 1f)
			.Targeting(cardPlay.Target)
			.WithAttackerFx(() => NMinionDiveBombVfx.Create(base.Owner.Creature, cardPlay.Target))
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_MinionDiveBomb_Vars => new DynamicVar[]{new DamageVar(11m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_MinionDiveBomb():FoolPrototypeCard(RoleCatalog.Card("MinionDiveBomb")) {  }