// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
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
internal async Task R_RocketPunch_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await RocketPunchHit(choiceContext,cardPlay);
await CardPileCmd.Draw(choiceContext, RoleVars("RocketPunch").Cards.BaseValue, base.Owner);
}
internal async Task RocketPunchHit(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("RocketPunch").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_RocketPunch_Vars => new DynamicVar[2]
	{
		new DamageVar(13m, ValueProp.Move),
		new CardsVar(1)
	};
public Task R_RocketPunch_AfterCardGeneratedForCombat(CardModel card, Player? creator)
	{
		if (creator != base.Owner)
		{
			return Task.CompletedTask;
		}
		if (card.Owner != base.Owner)
		{
			return Task.CompletedTask;
		}
		if (card.Type != CardType.Status)
		{
			return Task.CompletedTask;
		}
		base.EnergyCost.AddUntilPlayed(-1);
		return Task.CompletedTask;
	}
}
public sealed class BetterCardsRole_114_RocketPunch():FoolPrototypeCard(RoleCatalog.Card("RocketPunch")) {  }