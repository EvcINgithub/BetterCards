// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Spite_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int hitCount = ((!R_Spite_LostHpThisTurn(base.Owner.Creature)) ? 1 : RoleVars("Spite").HitCount.IntValue);
await DamageCmd.Attack(RoleVars("Spite").Damage.BaseValue).WithHitCount(hitCount).FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_Spite_Vars => new DynamicVar[2]
	{
		new DamageVar(5m, ValueProp.Move),
		new HitCountVar(2)
	};
private static bool R_Spite_LostHpThisTurn(Creature creature)
	{
		return CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>().Any((DamageReceivedEntry e) => e.HappenedThisTurn(creature.CombatState) && e.Receiver == creature && e.Result.UnblockedDamage > 0);
	}
}
public sealed class BetterCardsRole_114_Spite():FoolPrototypeCard(RoleCatalog.Card("Spite")) {  }