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
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Fetch_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (!Osty.CheckMissingWithAnim(base.Owner))
		{
			await DamageCmd.Attack(RoleVars("Fetch").OstyDamage.BaseValue).FromOsty(base.Owner.Osty, this, cardPlay).Targeting(cardPlay.Target)
				.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
				.Execute(choiceContext);
			if (!R_Fetch_HasBeenPlayedThisTurn)
			{
				await CardPileCmd.Draw(choiceContext, RoleVars("Fetch").Cards.BaseValue, base.Owner);
			}
		}
}
private IEnumerable<DynamicVar> R_Fetch_Vars => new DynamicVar[2]
	{
		new OstyDamageVar(3m, ValueProp.Move),
		new CardsVar(1)
	};
private bool R_Fetch_HasBeenPlayedThisTurn => CombatManager.Instance.History.CardPlaysFinished.Any((CardPlayFinishedEntry e) => e.CardPlay.Card == this && e.HappenedThisTurn(base.CombatState));
}
public sealed class BetterCardsRole_114_Fetch():FoolPrototypeCard(RoleCatalog.Card("Fetch")) {  }