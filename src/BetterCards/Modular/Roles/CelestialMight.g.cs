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
internal async Task R_CelestialMight_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("CelestialMight").Damage.BaseValue).WithHitCount(RoleVars("CelestialMight").HitCount.IntValue).FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_starry_impact", null, "blunt_attack.mp3")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_CelestialMight_Vars => new DynamicVar[2]
	{
		new DamageVar(6m, ValueProp.Move),
		new HitCountVar(3)
	};
}
public sealed class BetterCardsRole_114_CelestialMight():FoolPrototypeCard(RoleCatalog.Card("CelestialMight")) {  }