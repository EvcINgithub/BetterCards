// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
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
internal async Task R_FlakCannon_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<CardModel> list = R_FlakCannon_GetStatuses(base.Owner).ToList();
int statusCount = (int)((CalculatedVar)RoleVars("FlakCannon")["CalculatedHits"]).Calculate(cardPlay.Target);
foreach (CardModel item in list)
		{
			await CardCmd.Exhaust(choiceContext, item);
		}
await DamageCmd.Attack(RoleVars("FlakCannon").Damage.BaseValue).WithHitCount(statusCount).FromCard(this, cardPlay)
			.TargetingRandomOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
			.Execute(choiceContext);
}
private const string R_FlakCannon__calculatedHitsKey = "CalculatedHits";
private IEnumerable<DynamicVar> R_FlakCannon_Vars => new DynamicVar[4]
	{
		new DamageVar(8m, ValueProp.Move),
		new CalculationBaseVar(0m),
		new CalculationExtraVar(1m),
		new CalculatedHitCountVar("CalculatedHits").WithMultiplier((CardModel card, Creature? _) => R_FlakCannon_GetStatuses(card.Owner).Count())
	};
private static IEnumerable<CardModel> R_FlakCannon_GetStatuses(Player owner)
	{
		return owner.PlayerCombatState.AllCards.Where((CardModel c) => c.Type == CardType.Status && c.Pile.Type != PileType.Exhaust);
	}
}
public sealed class BetterCardsRole_114_FlakCannon():FoolPrototypeCard(RoleCatalog.Card("FlakCannon")) {  }