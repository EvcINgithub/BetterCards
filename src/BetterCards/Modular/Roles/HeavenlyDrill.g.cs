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
internal async Task R_HeavenlyDrill_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int num = ResolveEnergyXValue();
if (num >= RoleVars("HeavenlyDrill").Energy.IntValue)
		{
			num *= 2;
		}
await DamageCmd.Attack(RoleVars("HeavenlyDrill").Damage.BaseValue).WithHitCount(num).FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_giant_horizontal_slash", null, "slash_attack.mp3")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_HeavenlyDrill_Vars => new DynamicVar[2]
	{
		new DamageVar(8m, ValueProp.Move),
		new EnergyVar(4)
	};
}
public sealed class BetterCardsRole_114_HeavenlyDrill():FoolPrototypeCard(RoleCatalog.Card("HeavenlyDrill")) {  }