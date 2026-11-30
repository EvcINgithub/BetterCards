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
internal async Task R_NeowsFury_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("NeowsFury").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)

			.WithHitFx("vfx/vfx_attack_slash")

			.Execute(choiceContext);
}
internal async Task R_NeowsFury_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int num = Math.Min(RoleVars("NeowsFury").Cards.IntValue, CardPile.MaxCardsInHand - PileType.Hand.GetPile(base.Owner).Cards.Count);
if (num > 0)

		{

			await CardPileCmd.Add(await CardSelectCmd.FromCombatPile(choiceContext, PileType.Discard.GetPile(base.Owner), base.Owner, new CardSelectorPrefs(base.SelectionScreenPrompt, 0, num)), PileType.Hand);

		}
}
private IEnumerable<DynamicVar> R_NeowsFury_Vars => new DynamicVar[2]

	{

		new DamageVar(10m, ValueProp.Move),

		new CardsVar(2)

	};
}
public sealed class BetterCardsRole_114_NeowsFury():FoolPrototypeCard(RoleCatalog.Card("NeowsFury")) { public override bool CanBeGeneratedInCombat => false; }