// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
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
internal async Task R_SecondWind_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
foreach (CardModel item in R_SecondWind_GetCards().ToList())
		{
			await CardCmd.Exhaust(choiceContext, item);
			await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("SecondWind").Block, cardPlay);
		}
}
private IEnumerable<DynamicVar> R_SecondWind_Vars => new DynamicVar[]{new BlockVar(5m, ValueProp.Move)};
private IEnumerable<CardModel> R_SecondWind_GetCards()
	{
		CardPile pile = PileType.Hand.GetPile(base.Owner);
		return pile.Cards.Where((CardModel c) => c.Type != CardType.Attack);
	}
}
public sealed class BetterCardsRole_114_SecondWind():FoolPrototypeCard(RoleCatalog.Card("SecondWind")) {  }