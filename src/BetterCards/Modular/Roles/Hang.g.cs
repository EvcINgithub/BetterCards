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
internal async Task R_Hang_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Hang").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_Hang_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int powerAmount = cardPlay.Target.GetPowerAmount<HangPower>();
int num = Math.Max(2, powerAmount);
if (powerAmount + num > 999999999)
		{
			num = Math.Max(0, 999999999 - powerAmount);
		}
await PowerCmd.Apply<HangPower>(choiceContext, cardPlay.Target, num, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Hang_Vars => new DynamicVar[]{new DamageVar(10m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Hang():FoolPrototypeCard(RoleCatalog.Card("Hang")) {  }