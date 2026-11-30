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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Glimmer_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("Glimmer").Cards.BaseValue, base.Owner);
}
internal async Task R_Glimmer_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel[] array = (await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, RoleVars("Glimmer")["PutBack"].IntValue), context: choiceContext, player: base.Owner, filter: null, source: this)).ToArray();
if (array.Length != 0)
		{
			await CardPileCmd.Add(array, PileType.Draw, CardPilePosition.Top);
		}
}
private const string R_Glimmer__putBackKey = "PutBack";
private IEnumerable<DynamicVar> R_Glimmer_Vars => new DynamicVar[2]
	{
		new CardsVar(3),
		new DynamicVar("PutBack", 1m)
	};
}
public sealed class BetterCardsRole_114_Glimmer():FoolPrototypeCard(RoleCatalog.Card("Glimmer")) {  }