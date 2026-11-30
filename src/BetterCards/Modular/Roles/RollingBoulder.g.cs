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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_RollingBoulder_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<RollingBoulderPower>(choiceContext, base.Owner.Creature, RoleVars("RollingBoulder")["RollingBoulderPower"].IntValue, base.Owner.Creature, this);
}
public const int R_RollingBoulder_incrementAmount = 5;
private const string R_RollingBoulder__incrementAmountKey = "IncrementAmount";
private IEnumerable<DynamicVar> R_RollingBoulder_Vars => new DynamicVar[2]
	{
		new PowerVar<RollingBoulderPower>(5m),
		new DynamicVar("IncrementAmount", 5m)
	};
}
public sealed class BetterCardsRole_114_RollingBoulder():FoolPrototypeCard(RoleCatalog.Card("RollingBoulder")) {  }