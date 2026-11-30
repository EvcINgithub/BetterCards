// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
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
internal async Task R_LeadingStrike_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("LeadingStrike").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_LeadingStrike_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
for (int i = 0; i < RoleVars("LeadingStrike")["Shivs"].IntValue; i++)
		{
			await Shiv.CreateInHand(base.Owner, base.CombatState);
			await Cmd.Wait(0.25f);
		}
}
private const string R_LeadingStrike__shivsKey = "Shivs";
private IEnumerable<DynamicVar> R_LeadingStrike_Vars => new DynamicVar[2]
	{
		new CardsVar("Shivs", 2),
		new DamageVar(3m, ValueProp.Move)
	};
}
public sealed class BetterCardsRole_114_LeadingStrike():FoolPrototypeCard(RoleCatalog.Card("LeadingStrike")) {  }