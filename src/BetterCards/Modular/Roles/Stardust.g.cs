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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Stardust_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Stardust").Damage.BaseValue).WithHitCount(ResolveStarXValue()).FromCard(this, cardPlay)
			.TargetingRandomOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_starry_impact")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_Stardust_Vars => new DynamicVar[]{new DamageVar(5m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Stardust():FoolPrototypeCard(RoleCatalog.Card("Stardust")) {  }