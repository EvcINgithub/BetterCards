// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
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
internal async Task R_Ftl_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Ftl").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_Ftl_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (R_Ftl_CanDrawCard)
		{
			await CardPileCmd.Draw(choiceContext, RoleVars("Ftl").Cards.BaseValue, base.Owner);
		}
}
private const string R_Ftl__playMaxKey = "PlayMax";
private IEnumerable<DynamicVar> R_Ftl_Vars => new DynamicVar[3]
	{
		new DamageVar(5m, ValueProp.Move),
		new IntVar("PlayMax", 3m),
		new CardsVar(1)
	};
private bool R_Ftl_CanDrawCard
	{
		get
		{
			int num = CombatManager.Instance.History.CardPlaysFinished.Count((CardPlayFinishedEntry e) => e.HappenedThisTurn(base.CombatState) && e.CardPlay.Player == base.Owner);
			return num < RoleVars("Ftl")["PlayMax"].IntValue;
		}
	}
}
public sealed class BetterCardsRole_114_Ftl():FoolPrototypeCard(RoleCatalog.Card("Ftl")) {  }