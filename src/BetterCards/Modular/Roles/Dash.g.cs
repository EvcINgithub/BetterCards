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
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Dash_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("Dash").Block, cardPlay);
}
internal async Task R_Dash_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Dash").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_flying_slash")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_Dash_Vars => new DynamicVar[2]
	{
		new DamageVar(10m, ValueProp.Move),
		new BlockVar(10m, ValueProp.Move)
	};
}
public sealed class BetterCardsRole_114_Dash():FoolPrototypeCard(RoleCatalog.Card("Dash")) {  }