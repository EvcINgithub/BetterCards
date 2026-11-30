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
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_TrueGrit_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("TrueGrit").Block, cardPlay);
}
internal async Task R_TrueGrit_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if ((RoleVars("TrueGrit")["upgradeMode"].BaseValue>0))
		{
			CardModel cardModel = (await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1), context: choiceContext, player: base.Owner, filter: null, source: this)).FirstOrDefault();
			if (cardModel != null)
			{
				await CardCmd.Exhaust(choiceContext, cardModel);
			}
			return;
		}
CardPile pile = PileType.Hand.GetPile(base.Owner);
CardModel cardModel2 = base.Owner.RunState.Rng.CombatCardSelection.NextItem(pile.Cards);
if (cardModel2 != null)
		{
			await CardCmd.Exhaust(choiceContext, cardModel2);
		}
}
private IEnumerable<DynamicVar> R_TrueGrit_Vars => new DynamicVar[]{new BlockVar(7m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_TrueGrit():FoolPrototypeCard(RoleCatalog.Card("TrueGrit")) {  }