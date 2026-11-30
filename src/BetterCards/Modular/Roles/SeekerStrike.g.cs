// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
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
internal async Task R_SeekerStrike_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("SeekerStrike").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_SeekerStrike_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> cardOptions = PileType.Draw.GetPile(base.Owner).Cards.ToList().StableShuffle(base.Owner.RunState.Rng.CombatCardSelection).Take(RoleVars("SeekerStrike").Cards.IntValue);
CardModel cardModel = (await CardSelectCmd.FromCombatPile(choiceContext, PileType.Draw.GetPile(base.Owner), base.Owner, new CardSelectorPrefs(base.SelectionScreenPrompt, 1), (CardModel c) => cardOptions.Contains(c))).FirstOrDefault();
if (cardModel != null)
		{
			await CardPileCmd.Add(cardModel, PileType.Hand);
		}
}
private IEnumerable<DynamicVar> R_SeekerStrike_Vars => new DynamicVar[2]
	{
		new DamageVar(9m, ValueProp.Move),
		new CardsVar(3)
	};
}
public sealed class BetterCardsRole_114_SeekerStrike():FoolPrototypeCard(RoleCatalog.Card("SeekerStrike")) {  }