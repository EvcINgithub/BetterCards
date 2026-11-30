// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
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
internal async Task R_WheelOfFortune_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IReadOnlyList<CardModel> cards = PileType.Hand.GetPile(base.Owner).Cards;
if (cards.Count > 0)

		{

			await CardCmd.DiscardAndDraw(choiceContext, cards, RoleVars("WheelOfFortune").Cards.IntValue);

		}

		else

		{

			await CardPileCmd.Draw(choiceContext, RoleVars("WheelOfFortune").Cards.BaseValue, base.Owner);

		}
}
private IEnumerable<DynamicVar> R_WheelOfFortune_Vars => new DynamicVar[]{new CardsVar(7)};
}
public sealed class BetterCardsRole_114_WheelOfFortune():FoolPrototypeCard(RoleCatalog.Card("WheelOfFortune")) {  }