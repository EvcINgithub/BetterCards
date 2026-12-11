// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Models.Blitz;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_TheHunt_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
AbstractRoom currentRoom = base.CombatState.RunState.CurrentRoom;
if (currentRoom is CombatRoom combatRoom)
		{
			ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
			bool shouldTriggerFatal = cardPlay.Target.Powers.All((PowerModel p) => p.ShouldOwnerDeathTriggerFatal());
			AttackCommand attackCommand = await DamageCmd.Attack(RoleVars("TheHunt").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
				.WithHitFx("vfx/vfx_attack_slash")
				.Execute(choiceContext);
			if (shouldTriggerFatal && attackCommand.Results.SelectMany((List<DamageResult> r) => r).Any((DamageResult r) => r.WasTargetKilled))
			{
				var options = base.RunState?.GameMode == GameMode.Blitz
                    ? BlitzRunModel.GetCardRewardOptions(base.Owner, combatRoom.RoomType)
                    : CardCreationOptions.ForRoom(base.Owner, combatRoom.RoomType);
                combatRoom.AddExtraReward(base.Owner, new CardReward(options, 3, base.Owner));
				await PowerCmd.Apply<TheHuntPower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
			}
		}
}
private IEnumerable<DynamicVar> R_TheHunt_Vars => new DynamicVar[]{new DamageVar(10m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_TheHunt():FoolPrototypeCard(RoleCatalog.Card("TheHunt")) { public override bool CanBeGeneratedInCombat => false; }