// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_RipAndTear_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("RipAndTear").Damage.BaseValue).WithHitCount(RoleVars("RipAndTear").HitCount.IntValue).FromCard(this, cardPlay)

			.TargetingRandomOpponents(base.CombatState)

			.WithHitVfxNode((Creature t) => NScratchVfx.Create(t, goingRight: true))

			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_RipAndTear_Vars => new DynamicVar[2]

	{

		new DamageVar(7m, ValueProp.Move),

		new HitCountVar(2)

	};
}
public sealed class BetterCardsRole_114_RipAndTear():FoolPrototypeCard(RoleCatalog.Card("RipAndTear")) {  }