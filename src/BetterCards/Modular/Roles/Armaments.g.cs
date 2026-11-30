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
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Armaments_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("Armaments").Block, cardPlay);
}
internal async Task R_Armaments_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if ((RoleVars("Armaments")["upgradeMode"].BaseValue>0))
		{
			foreach (CardModel item in PileType.Hand.GetPile(base.Owner).Cards.Where((CardModel c) => c.IsUpgradable))
			{
				CardCmd.Upgrade(item);
			}
			return;
		}
CardModel cardModel = await CardSelectCmd.FromHandForUpgrade(choiceContext, base.Owner, this);
if (cardModel != null)
		{
			CardCmd.Upgrade(cardModel);
		}
}
private IEnumerable<DynamicVar> R_Armaments_Vars => new DynamicVar[]{new BlockVar(5m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Armaments():FoolPrototypeCard(RoleCatalog.Card("Armaments")) {  }