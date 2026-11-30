// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Soul_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("Soul").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_Soul_Vars => new DynamicVar[]{new CardsVar(2)};
public static async Task<IEnumerable<FoolPrototypeCard>> R_Soul_CreateInHand(Player owner, int amount, ICombatState combatState, Player? creator = null)
	{
		IEnumerable<FoolPrototypeCard> souls = R_Soul_Create(owner, amount, combatState);
		await CardPileCmd.AddGeneratedCardsToCombat(souls, PileType.Hand, creator ?? owner);
		return souls;
	}
public static IEnumerable<FoolPrototypeCard> R_Soul_Create(Player owner, int amount, ICombatState combatState)
	{
		List<FoolPrototypeCard> list = new List<FoolPrototypeCard>();
		for (int i = 0; i < amount; i++)
		{
			list.Add(combatState.CreateCard<BetterCardsRole_114_Soul>(owner));
		}
		return list;
	}
}
public sealed class BetterCardsRole_114_Soul():FoolPrototypeCard(RoleCatalog.Card("Soul")) {  }