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
internal async Task R_Feed_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
bool shouldTriggerFatal = cardPlay.Target.Powers.All((PowerModel p) => p.ShouldOwnerDeathTriggerFatal());
AttackCommand attackCommand = await DamageCmd.Attack(RoleVars("Feed").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_bite", null, "blunt_attack.mp3")
			.Execute(choiceContext);
if (shouldTriggerFatal && attackCommand.Results.SelectMany((List<DamageResult> r) => r).Any((DamageResult r) => r.WasTargetKilled))
		{
			await CreatureCmd.GainMaxHp(base.Owner.Creature, RoleVars("Feed").MaxHp.IntValue);
		}
}
private IEnumerable<DynamicVar> R_Feed_Vars => new DynamicVar[2]
	{
		new DamageVar(10m, ValueProp.Move),
		new MaxHpVar(3m)
	};
}
public sealed class BetterCardsRole_114_Feed():FoolPrototypeCard(RoleCatalog.Card("Feed")) { public override bool CanBeGeneratedInCombat => false; }