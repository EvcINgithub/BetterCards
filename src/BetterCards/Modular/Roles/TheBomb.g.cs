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
internal async Task R_TheBomb_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
(await PowerCmd.Apply<TheBombPower>(choiceContext, base.Owner.Creature, RoleVars("TheBomb")["Turns"].BaseValue, base.Owner.Creature, this)).SetDamage(RoleVars("TheBomb")["BombDamage"].BaseValue);
}
private const string R_TheBomb__turnsKey = "Turns";
private const string R_TheBomb__bombDamageKey = "BombDamage";
private IEnumerable<DynamicVar> R_TheBomb_Vars => new DynamicVar[2]
	{
		new DynamicVar("Turns", 3m),
		new DynamicVar("BombDamage", 40m)
	};
}
public sealed class BetterCardsRole_114_TheBomb():FoolPrototypeCard(RoleCatalog.Card("TheBomb")) {  }