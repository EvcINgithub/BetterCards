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
internal async Task R_MyShinies_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int hitCount = (int)((CalculatedVar)RoleVars("MyShinies")["CalculatedHits"]).Calculate(cardPlay.Target);
await DamageCmd.Attack(RoleVars("MyShinies").Damage.BaseValue).WithHitCount(hitCount).FromCard(this, cardPlay)

			.Targeting(cardPlay.Target)

			.WithHitFx("vfx/vfx_coin_explosion_regular", null, "blunt_attack.mp3")

			.Execute(choiceContext);
}
private const string R_MyShinies__calculatedHitsKey = "CalculatedHits";
private IEnumerable<DynamicVar> R_MyShinies_Vars => new DynamicVar[5]

	{

		new DamageVar(2m, ValueProp.Move),

		new CalculationBaseVar(1m),

		new GoldVar(25),

		new CalculationExtraVar(1m),

		new CalculatedHitCountVar("CalculatedHits").WithMultiplier((CardModel card, Creature? _) => (decimal)card.Owner.Gold / ((FoolPrototypeCard)card).RoleVars("MyShinies").Gold.BaseValue)

	};
}
public sealed class BetterCardsRole_114_MyShinies():FoolPrototypeCard(RoleCatalog.Card("MyShinies")) { public override bool IsAllowedInBlitz => false; }