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
internal async Task R_ExpectAFight_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("ExpectAFight").Block, cardPlay);
}
internal async Task R_ExpectAFight_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<CardModel> list = PileType.Hand.GetPile(base.Owner).Cards.Where((CardModel c) => c.Type == CardType.Attack).ToList();
foreach (CardModel item in list)
		{
			if (!item.EnergyCost.CostsX)
			{
				item.EnergyCost.AddUntilPlayed(-RoleVars("ExpectAFight").Energy.IntValue);
			}
		}
}
private IEnumerable<DynamicVar> R_ExpectAFight_Vars => new DynamicVar[2]
	{
		new BlockVar(15m, ValueProp.Move),
		new EnergyVar(1)
	};
}
public sealed class BetterCardsRole_114_ExpectAFight():FoolPrototypeCard(RoleCatalog.Card("ExpectAFight")) {  }