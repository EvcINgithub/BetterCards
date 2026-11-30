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
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Cacophony_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<CacophonyPower>(choiceContext, base.Owner.Creature, RoleVars("Cacophony").Damage.IntValue, base.Owner.Creature, this);
}
public const int R_Cacophony_cardAmount = 33;
private IEnumerable<DynamicVar> R_Cacophony_Vars => new DynamicVar[2]
	{
		new CardsVar(33),
		new DamageVar(66m, ValueProp.Unpowered)
	};
}
public sealed class BetterCardsRole_114_Cacophony():FoolPrototypeCard(RoleCatalog.Card("Cacophony")) { public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly; }