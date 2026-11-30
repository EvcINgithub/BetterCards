// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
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
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Radiate_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Radiate").Damage.BaseValue).WithHitCount((int)((CalculatedVar)RoleVars("Radiate")["CalculatedHits"]).Calculate(cardPlay.Target)).FromCard(this, cardPlay)
			.TargetingAllOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_starry_impact", null, "slash_attack.mp3")
			.SpawningHitVfxOnEachCreature()
			.Execute(choiceContext);
}
private const string R_Radiate__calculatedHitsKey = "CalculatedHits";
private IEnumerable<DynamicVar> R_Radiate_Vars => new DynamicVar[5]
	{
		new DamageVar(3m, ValueProp.Move),
		new StarsVar(1),
		new CalculationBaseVar(0m),
		new CalculationExtraVar(1m),
		new CalculatedHitCountVar("CalculatedHits").WithMultiplier((CardModel card, Creature? _) => (from e in CombatManager.Instance.History.Entries.OfType<StarsModifiedEntry>()
			where e.HappenedThisTurn(card.CombatState) && e.Amount > 0 && e.Actor == card.Owner.Creature
			select e).Sum((StarsModifiedEntry e) => e.Amount))
	};
}
public sealed class BetterCardsRole_114_Radiate():FoolPrototypeCard(RoleCatalog.Card("Radiate")) {  }