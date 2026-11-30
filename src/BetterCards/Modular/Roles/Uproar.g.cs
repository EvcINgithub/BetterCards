// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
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
internal async Task R_Uproar_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Uproar").Damage.BaseValue).FromCard(this, cardPlay).WithHitCount(RoleVars("Uproar").HitCount.IntValue)
			.Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_Uproar_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel cardModel = PileType.Draw.GetPile(base.Owner).Cards.Where((CardModel c) => c.Type == CardType.Attack && !c.Keywords.Contains(CardKeyword.Unplayable)).ToList().StableShuffle(base.Owner.RunState.Rng.CombatCardSelection)
			.FirstOrDefault();
if (cardModel == null)
		{
			cardModel = PileType.Draw.GetPile(base.Owner).Cards.Where((CardModel c) => c.Type == CardType.Attack).ToList().StableShuffle(base.Owner.RunState.Rng.CombatCardSelection)
				.FirstOrDefault();
		}
if (cardModel != null)
		{
			await CardCmd.AutoPlay(choiceContext, cardModel, null);
		}
}
private IEnumerable<DynamicVar> R_Uproar_Vars => new DynamicVar[2]
	{
		new DamageVar(6m, ValueProp.Move),
		new HitCountVar(2)
	};
}
public sealed class BetterCardsRole_114_Uproar():FoolPrototypeCard(RoleCatalog.Card("Uproar")) {  }