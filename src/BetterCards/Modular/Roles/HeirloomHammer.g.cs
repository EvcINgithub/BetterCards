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
internal async Task R_HeirloomHammer_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("HeirloomHammer").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
			.Execute(choiceContext);
}
internal async Task R_HeirloomHammer_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel selection = (await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, 1), context: choiceContext, player: base.Owner, filter: (CardModel c) => c.VisualCardPool.IsColorless, source: this)).FirstOrDefault();
if (selection != null)
		{
			for (int i = 0; i < RoleVars("HeirloomHammer").Repeat.IntValue; i++)
			{
				CardModel card = selection.CreateClone();
				await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, base.Owner);
			}
		}
}
private IEnumerable<DynamicVar> R_HeirloomHammer_Vars => new DynamicVar[2]
	{
		new DamageVar(20m, ValueProp.Move),
		new RepeatVar(1)
	};
}
public sealed class BetterCardsRole_114_HeirloomHammer():FoolPrototypeCard(RoleCatalog.Card("HeirloomHammer")) {  }