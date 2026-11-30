// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_HiddenDaggers_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardCmd.Discard(choiceContext, await CardSelectCmd.FromHandForDiscard(prefs: new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, RoleVars("HiddenDaggers").Cards.IntValue), context: choiceContext, player: base.Owner, filter: null, source: this));
}
internal async Task R_HiddenDaggers_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> enumerable = await Shiv.CreateInHand(base.Owner, RoleVars("HiddenDaggers")["Shivs"].IntValue, base.CombatState);
if (!(RoleVars("HiddenDaggers")["upgradeMode"].BaseValue>0))
		{
			return;
		}
foreach (CardModel item in enumerable)
		{
			CardCmd.Upgrade(item);
		}
}
private const string R_HiddenDaggers__shivKey = "Shivs";
private IEnumerable<DynamicVar> R_HiddenDaggers_Vars => new DynamicVar[2]
	{
		new CardsVar(2),
		new DynamicVar("Shivs", 2m)
	};
}
public sealed class BetterCardsRole_114_HiddenDaggers():FoolPrototypeCard(RoleCatalog.Card("HiddenDaggers")) {  }