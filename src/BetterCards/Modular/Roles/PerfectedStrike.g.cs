// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_PerfectedStrike_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
AttackCommand attackCommand = DamageCmd.Attack(RoleVars("PerfectedStrike").CalculatedDamage).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx(null, null, "heavy_attack.mp3")
			.WithHitVfxNode((Creature t) => NBigSlashVfx.Create(t))
			.WithHitVfxNode((Creature t) => NBigSlashImpactVfx.Create(t));
if (RoleVars("PerfectedStrike").CalculatedDamage.Calculate(cardPlay.Target) > 12m)
		{
			attackCommand.WithAttackerAnim(Ironclad.GetHeavyAnimIfApplicable(base.Owner.Character), Ironclad.GetHeavyAttackDelayIfApplicable(base.Owner.Character));
		}
await attackCommand.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_PerfectedStrike_Vars => new DynamicVar[3]
	{
		new CalculationBaseVar(6m),
		new ExtraDamageVar(2m),
		new CalculatedDamageVar(ValueProp.Move).WithMultiplier((CardModel card, Creature? _) => card.Owner.PlayerCombatState.AllCards.Count((CardModel c) => c.Tags.Contains(CardTag.Strike)))
	};
}
public sealed class BetterCardsRole_114_PerfectedStrike():FoolPrototypeCard(RoleCatalog.Card("PerfectedStrike")) {  }