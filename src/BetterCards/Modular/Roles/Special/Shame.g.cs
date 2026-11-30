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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Shame_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
private const string R_Shame__frailKey = "Frail";
private IEnumerable<DynamicVar> R_Shame_Vars => new DynamicVar[]{new DynamicVar("Frail", 1m)};
protected async Task R_Shame_OnTurnEndInHand(PlayerChoiceContext choiceContext)

	{

		bool alreadyHasFrail = base.Owner.Creature.HasPower<FrailPower>();

		PowerModel powerModel = await PowerCmd.Apply<FrailPower>(choiceContext, base.Owner.Creature, RoleVars("Shame")["Frail"].BaseValue, null, this);

		if (powerModel != null && !alreadyHasFrail)

		{

			powerModel.SkipNextDurationTick = true;

		}

	}
}
public sealed class BetterCardsRole_114_Shame():FoolPrototypeCard(RoleCatalog.Card("Shame")) {  }