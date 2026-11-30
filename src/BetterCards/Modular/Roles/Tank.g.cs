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
internal async Task R_Tank_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
await PowerCmd.Apply<TankPower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
}
private const string R_Tank__damageIncreaseKey = "DamageIncrease";
private const string R_Tank__damageDecreaseKey = "DamageDecrease";
private IEnumerable<DynamicVar> R_Tank_Vars => new DynamicVar[2]
	{
		new DynamicVar("DamageIncrease", 1.5m),
		new DynamicVar("DamageDecrease", 0.5m)
	};
}
public sealed class BetterCardsRole_114_Tank():FoolPrototypeCard(RoleCatalog.Card("Tank")) { public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly; }