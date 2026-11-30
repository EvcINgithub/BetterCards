// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Splash_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel cardModel;
if (R_Splash__mockGeneratedCard == null)
		{
			List<CardPoolModel> list = base.Owner.UnlockState.CharacterCardPools.ToList();
			if (list.Count > 1)
			{
				list.Remove(base.Owner.Character.CardPool);
			}
			IEnumerable<CardModel> cards = from c in list.SelectMany((CardPoolModel c) => c.GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint))
				where c.Type == CardType.Attack
				select c;
			List<CardModel> list2 = CardFactory.GetDistinctForCombat(base.Owner, cards, 3, base.Owner.RunState.Rng.CombatCardGeneration).ToList();
			if ((RoleVars("Splash")["upgradeMode"].BaseValue>0))
			{
				foreach (CardModel item in list2)
				{
					CardCmd.Upgrade(item);
				}
			}
			cardModel = await CardSelectCmd.FromChooseACardScreen(choiceContext, list2, base.Owner, canSkip: true);
		}
		else
		{
			cardModel = R_Splash__mockGeneratedCard;
			if ((RoleVars("Splash")["upgradeMode"].BaseValue>0))
			{
				CardCmd.Upgrade(cardModel);
			}
		}
if (cardModel != null)
		{
			cardModel.SetToFreeThisTurn();
			await CardPileCmd.AddGeneratedCardToCombat(cardModel, PileType.Hand, base.Owner);
		}
}
private CardModel? R_Splash__mockGeneratedCard;
public void R_Splash_MockGeneratedCard(CardModel card)
	{
		AssertMutable();
		R_Splash__mockGeneratedCard = card;
	}
}
public sealed class BetterCardsRole_114_Splash():FoolPrototypeCard(RoleCatalog.Card("Splash")) {  }