// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Guilty_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
public const int R_Guilty_maxCombats = 5;
private const string R_Guilty__combatsKey = "Combats";
private int R_Guilty__combatsSeen {get=>(int)RoleState("Guilty","_combatsSeen",0);set=>SetRoleState("Guilty","_combatsSeen",value);}
private IEnumerable<DynamicVar> R_Guilty_Vars => new DynamicVar[]{new DynamicVar("Combats", 5m)};
public int R_Guilty_CombatsSeen

	{

		get

		{

			return R_Guilty__combatsSeen;

		}

		set

		{

			AssertMutable();

			R_Guilty__combatsSeen = value;

			RoleVars("Guilty")["Combats"].BaseValue = RoleConfiguredValue("Guilty","Combats") - R_Guilty_CombatsSeen;

		}

	}
public async Task R_Guilty_AfterCombatEnd(CombatRoom _)

	{

		CardPile? pile = base.Pile;

		if (pile != null && pile.Type == PileType.Deck)

		{

			R_Guilty_CombatsSeen++;

			if (R_Guilty_CombatsSeen >= RoleConfiguredValue("Guilty","Combats") && base.Pile.Type == PileType.Deck)

			{

				await CardPileCmd.RemoveFromDeck(this);

			}

		}

	}
}
public sealed class BetterCardsRole_114_Guilty():FoolPrototypeCard(RoleCatalog.Card("Guilty")) {  }