// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_OneForAll_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
foreach (Player player in base.CombatState?.Players ?? Array.Empty<Player>())
		{
			await CreatureCmd.TriggerAnim(player.Creature, "PowerUp", player.Character.PowerUpAnimDelay);
			await PowerCmd.Apply<OneForAllPower>(choiceContext, player.Creature, RoleVars("OneForAll")["OneForAllPower"].BaseValue, base.Owner.Creature, this);
		}
}
private IEnumerable<DynamicVar> R_OneForAll_Vars => new DynamicVar[]{new PowerVar<OneForAllPower>(3m)};
}
public sealed class BetterCardsRole_114_OneForAll():FoolPrototypeCard(RoleCatalog.Card("OneForAll")) { public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly; }