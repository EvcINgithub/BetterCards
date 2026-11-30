// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Regret_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
private int R_Regret__cardsInHand {get=>(int)RoleState("Regret","_cardsInHand",0);set=>SetRoleState("Regret","_cardsInHand",value);}
private int R_Regret_CardsInHand

	{

		get

		{

			return R_Regret__cardsInHand;

		}

		set

		{

			AssertMutable();

			R_Regret__cardsInHand = value;

		}

	}
public async Task R_Regret_BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)

	{

		if (!participants.Contains(base.Owner.Creature))

		{

			return;

		}

		if (base.Pile.Type != PileType.Hand)

		{

			return;

		}

		R_Regret_CardsInHand = base.Pile.Cards.Count;

		return;

	}
protected async Task R_Regret_OnTurnEndInHand(PlayerChoiceContext choiceContext)

	{

		await CreatureCmd.Damage(choiceContext, base.Owner.Creature, R_Regret_CardsInHand, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, null);

		R_Regret_CardsInHand = 0;

	}
}
public sealed class BetterCardsRole_114_Regret():FoolPrototypeCard(RoleCatalog.Card("Regret")) {  }