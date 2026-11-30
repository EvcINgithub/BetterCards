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
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Squeeze_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (!Osty.CheckMissingWithAnim(base.Owner))
		{
			await DamageCmd.Attack(RoleVars("Squeeze").CalculatedDamage).FromOsty(base.Owner.Osty, this, cardPlay).Targeting(cardPlay.Target)
				.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
				.Execute(choiceContext);
		}
}
private IEnumerable<DynamicVar> R_Squeeze_Vars => new DynamicVar[3]
	{
		new CalculationBaseVar(25m),
		new ExtraDamageVar(5m).FromOsty(),
		new CalculatedDamageVar(ValueProp.Move).FromOsty().WithMultiplier((CardModel card, Creature? _) => card.Owner.PlayerCombatState.AllCards.Count((CardModel c) => c.Tags.Contains(CardTag.OstyAttack) && c != card))
	};
}
public sealed class BetterCardsRole_114_Squeeze():FoolPrototypeCard(RoleCatalog.Card("Squeeze")) {  }