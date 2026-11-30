// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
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
internal async Task R_BeatIntoShape_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
AttackCommand attackCommand = await DamageCmd.Attack(RoleVars("BeatIntoShape").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
			.Execute(choiceContext);
decimal amount = ((CalculatedVar)RoleVars("BeatIntoShape")["CalculatedForge"]).Calculate(cardPlay.Target);
amount -= (decimal)attackCommand.Results.Count() * RoleVars("BeatIntoShape").CalculationExtra.BaseValue;
await RoleForge.Forge(amount, base.Owner, this);
}
private const string R_BeatIntoShape__calculatedForgeKey = "CalculatedForge";
private IEnumerable<DynamicVar> R_BeatIntoShape_Vars => new DynamicVar[4]
	{
		new DamageVar(5m, ValueProp.Move),
		new CalculationBaseVar(5m),
		new CalculationExtraVar(5m),
		new CalculatedVar("CalculatedForge").WithMultiplier((CardModel card, Creature? target) => CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>().Count((DamageReceivedEntry e) => e.Receiver == target && e.Dealer == card.Owner.Creature && e.Result.Props.IsPoweredAttack() && e.HappenedThisTurn(card.CombatState)))
	};
}
public sealed class BetterCardsRole_114_BeatIntoShape():FoolPrototypeCard(RoleCatalog.Card("BeatIntoShape")) {  }