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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Sunder_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if ((await DamageCmd.Attack(RoleVars("Sunder").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash", null, "slash_attack.mp3")
			.Execute(choiceContext)).Results.SelectMany((List<DamageResult> r) => r).Any((DamageResult r) => r.WasTargetKilled))
		{
			await PlayerCmd.GainEnergy(RoleVars("Sunder").Energy.IntValue, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_Sunder_Vars => new DynamicVar[2]
	{
		new DamageVar(26m, ValueProp.Move),
		new EnergyVar(3)
	};
}
public sealed class BetterCardsRole_114_Sunder():FoolPrototypeCard(RoleCatalog.Card("Sunder")) {  }