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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Shatter_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Shatter").Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_Shatter_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int orbCount = base.Owner.PlayerCombatState.OrbQueue.Orbs.Count;
for (int i = 0; i < orbCount; i++)
		{
			await OrbCmd.EvokeNext(choiceContext, base.Owner, dequeue: false);
			await OrbCmd.EvokeNext(choiceContext, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_Shatter_Vars => new DynamicVar[]{new DamageVar(7m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Shatter():FoolPrototypeCard(RoleCatalog.Card("Shatter")) {  }