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
internal async Task R_DrainPower_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("DrainPower").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_DrainPower_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> enumerable = PileType.Discard.GetPile(base.Owner).Cards.Where((CardModel c) => c.IsUpgradable).TakeRandom(RoleVars("DrainPower").Cards.IntValue, base.Owner.RunState.Rng.CombatCardSelection);
foreach (CardModel item in enumerable)
		{
			CardCmd.Upgrade(item);
			CardCmd.Preview(item);
		}
}
private IEnumerable<DynamicVar> R_DrainPower_Vars => new DynamicVar[2]
	{
		new DamageVar(10m, ValueProp.Move),
		new CardsVar(2)
	};
}
public sealed class BetterCardsRole_114_DrainPower():FoolPrototypeCard(RoleCatalog.Card("DrainPower")) {  }