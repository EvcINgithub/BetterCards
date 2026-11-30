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
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Refract_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Refract").Damage.BaseValue).WithHitCount(RoleVars("Refract").HitCount.IntValue).FromCard(this, cardPlay)
			.OnlyPlayAnimOnce()
			.Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_Refract_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
for (int i = 0; i < RoleVars("Refract").Repeat.IntValue; i++)
		{
			await OrbCmd.Channel<GlassOrb>(choiceContext, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_Refract_Vars => new DynamicVar[3]
	{
		new RepeatVar(2),
		new DamageVar(10m, ValueProp.Move),
		new HitCountVar(2)
	};
}
public sealed class BetterCardsRole_114_Refract():FoolPrototypeCard(RoleCatalog.Card("Refract")) {  }