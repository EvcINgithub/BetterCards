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
internal async Task R_Void_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
private IEnumerable<DynamicVar> R_Void_Vars => new DynamicVar[]{new EnergyVar(1)};
public async Task R_Void_AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)

	{

		if (card == this)

		{

			await Cmd.Wait(0.25f);

			await PlayerCmd.LoseEnergy(RoleVars("Void").Energy.IntValue, base.Owner);

		}

	}
}
public sealed class BetterCardsRole_114_Void():FoolPrototypeCard(RoleCatalog.Card("Void")) {  }