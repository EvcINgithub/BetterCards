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
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_CosmicIndifference_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("CosmicIndifference").Block, cardPlay);
}
internal async Task R_CosmicIndifference_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardSelectorPrefs prefs = new CardSelectorPrefs(base.SelectionScreenPrompt, 1);
PileType.Discard.GetPile(base.Owner);
CardModel cardModel = (await CardSelectCmd.FromCombatPile(choiceContext, PileType.Discard.GetPile(base.Owner), base.Owner, prefs)).FirstOrDefault();
bool flag = cardModel != null;
bool flag2 = flag;
if (flag2)
		{
			bool flag3;
			switch (cardModel.Pile?.Type)
			{
			case PileType.Draw:
			case PileType.Discard:
				flag3 = true;
				break;
			default:
				flag3 = false;
				break;
			}
			flag2 = flag3;
		}
if (flag2)
		{
			await CardPileCmd.Add(cardModel, PileType.Draw, CardPilePosition.Top);
		}
}
private IEnumerable<DynamicVar> R_CosmicIndifference_Vars => new DynamicVar[]{new BlockVar(6m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_CosmicIndifference():FoolPrototypeCard(RoleCatalog.Card("CosmicIndifference")) {  }