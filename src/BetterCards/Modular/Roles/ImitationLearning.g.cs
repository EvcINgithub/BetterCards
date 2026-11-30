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
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_ImitationLearning_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
ImitationLearningPower imitationLearningPower = base.Owner.Creature.Powers.OfType<ImitationLearningPower>().FirstOrDefault((ImitationLearningPower s) => s.PlayerTarget == cardPlay.Target.Player);
decimal baseValue = RoleVars("ImitationLearning")["ImitationLearningPower"].BaseValue;
if (imitationLearningPower != null)
		{
			await PowerCmd.ModifyAmount(choiceContext, imitationLearningPower, baseValue, base.Owner.Creature, this);
			return;
		}
imitationLearningPower = await PowerCmd.Apply<ImitationLearningPower>(choiceContext, base.Owner.Creature, baseValue, base.Owner.Creature, this);
if (imitationLearningPower != null)
		{
			imitationLearningPower.PlayerTarget = cardPlay.Target.Player;
		}
}
private IEnumerable<DynamicVar> R_ImitationLearning_Vars => new DynamicVar[]{new PowerVar<ImitationLearningPower>(2m)};
}
public sealed class BetterCardsRole_114_ImitationLearning():FoolPrototypeCard(RoleCatalog.Card("ImitationLearning")) { public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly; }