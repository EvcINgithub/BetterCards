// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.TestSupport;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_HandOfGreed_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
bool shouldTriggerFatal = cardPlay.Target.Powers.All((PowerModel p) => p.ShouldOwnerDeathTriggerFatal());
Vector2? monsterPos = null;
if (TestMode.IsOff)
		{
			monsterPos = NCombatRoom.Instance.GetCreatureNode(cardPlay.Target)?.VfxSpawnPosition;
		}
AttackCommand attackCommand = await DamageCmd.Attack(RoleVars("HandOfGreed").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
			.Execute(choiceContext);
if (shouldTriggerFatal && attackCommand.Results.SelectMany((List<DamageResult> r) => r).Any((DamageResult r) => r.WasTargetKilled))
		{
			if (monsterPos.HasValue)
			{
				VfxCmd.PlayVfx(monsterPos.Value, "vfx/vfx_coin_explosion_regular", NCombatRoom.Instance?.CombatVfxContainer);
			}
			await PlayerCmd.GainGold(RoleVars("HandOfGreed")["Gold"].IntValue, base.Owner);
		}
}
public const int R_HandOfGreed_goldAmount = 20;
private const string R_HandOfGreed__goldKey = "Gold";
public bool R_HandOfGreed_IsAllowedInBlitz => false;
private IEnumerable<DynamicVar> R_HandOfGreed_Vars => new DynamicVar[2]
	{
		new DamageVar(20m, ValueProp.Move),
		new DynamicVar("Gold", 20m)
	};
}
public sealed class BetterCardsRole_114_HandOfGreed():FoolPrototypeCard(RoleCatalog.Card("HandOfGreed")) { public override bool CanBeGeneratedInCombat => false;
public override bool IsAllowedInBlitz => false; }