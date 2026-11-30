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
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_FallingStar_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("FallingStar").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_starry_impact", "blunt_attack.mp3")
			.Execute(choiceContext);
}
internal async Task R_FallingStar_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, RoleVars("FallingStar").Weak.BaseValue, base.Owner.Creature, this);
}
internal async Task R_FallingStar_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, RoleVars("FallingStar").Vulnerable.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_FallingStar_Vars => new DynamicVar[3]
	{
		new DamageVar(8m, ValueProp.Move),
		new PowerVar<VulnerablePower>(1m),
		new PowerVar<WeakPower>(1m)
	};
}
public sealed class BetterCardsRole_114_FallingStar():FoolPrototypeCard(RoleCatalog.Card("FallingStar")) {  }