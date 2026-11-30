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
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_SharedFate_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, -RoleVars("SharedFate")["PlayerStrengthLoss"].BaseValue, base.Owner.Creature, this);
}
internal async Task R_SharedFate_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<StrengthPower>(choiceContext, cardPlay.Target, -RoleVars("SharedFate")["EnemyStrengthLoss"].BaseValue, base.Owner.Creature, this);
}
private const string R_SharedFate__enemyStrengthLossKey = "EnemyStrengthLoss";
private const string R_SharedFate__playerStrengthLossKey = "PlayerStrengthLoss";
private IEnumerable<DynamicVar> R_SharedFate_Vars => new DynamicVar[2]
	{
		new DynamicVar("EnemyStrengthLoss", 2m),
		new DynamicVar("PlayerStrengthLoss", 2m)
	};
}
public sealed class BetterCardsRole_114_SharedFate():FoolPrototypeCard(RoleCatalog.Card("SharedFate")) {  }