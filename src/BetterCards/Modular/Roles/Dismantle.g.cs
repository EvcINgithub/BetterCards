// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
internal async Task R_Dismantle_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int hitCount = ((!cardPlay.Target.HasPower<VulnerablePower>()) ? 1 : RoleVars("Dismantle").HitCount.IntValue);
await DamageCmd.Attack(RoleVars("Dismantle").Damage.BaseValue).WithHitCount(hitCount).FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_blunt", null, "heavy_attack.mp3")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_Dismantle_Vars => new DynamicVar[2]
	{
		new DamageVar(8m, ValueProp.Move),
		new HitCountVar(2)
	};
}
public sealed class BetterCardsRole_114_Dismantle():FoolPrototypeCard(RoleCatalog.Card("Dismantle")) {  }