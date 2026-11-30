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
internal async Task R_Impatience_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (!PileType.Hand.GetPile(base.Owner).Cards.Any((CardModel c) => c.Type == CardType.Attack))
		{
			await CardPileCmd.Draw(choiceContext, RoleVars("Impatience").Cards.BaseValue, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_Impatience_Vars => new DynamicVar[]{new CardsVar(2)};
}
public sealed class BetterCardsRole_114_Impatience():FoolPrototypeCard(RoleCatalog.Card("Impatience")) {  }