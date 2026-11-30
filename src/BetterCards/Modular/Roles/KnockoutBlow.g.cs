// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
internal async Task R_KnockoutBlow_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if ((await DamageCmd.Attack(RoleVars("KnockoutBlow").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
			.Execute(choiceContext)).Results.SelectMany((List<DamageResult> r) => r).Any((DamageResult r) => r.WasTargetKilled))
		{
			await PlayerCmd.GainStars(RoleVars("KnockoutBlow").Stars.BaseValue, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_KnockoutBlow_Vars => new DynamicVar[2]
	{
		new DamageVar(30m, ValueProp.Move),
		new StarsVar(5)
	};
}
public sealed class BetterCardsRole_114_KnockoutBlow():FoolPrototypeCard(RoleCatalog.Card("KnockoutBlow")) {  }