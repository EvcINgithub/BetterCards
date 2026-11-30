// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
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
internal async Task R_PhotonCut_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("PhotonCut").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash", null, "dagger_throw.mp3")
			.Execute(choiceContext);
}
internal async Task R_PhotonCut_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("PhotonCut").Cards.BaseValue, base.Owner);
}
internal async Task R_PhotonCut_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Add(await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, RoleVars("PhotonCut")["PutBack"].IntValue), context: choiceContext, player: base.Owner, filter: null, source: this), PileType.Draw, CardPilePosition.Top);
}
private const string R_PhotonCut__putBackKey = "PutBack";
private IEnumerable<DynamicVar> R_PhotonCut_Vars => new DynamicVar[3]
	{
		new DamageVar(10m, ValueProp.Move),
		new CardsVar(1),
		new DynamicVar("PutBack", 1m)
	};
}
public sealed class BetterCardsRole_114_PhotonCut():FoolPrototypeCard(RoleCatalog.Card("PhotonCut")) {  }