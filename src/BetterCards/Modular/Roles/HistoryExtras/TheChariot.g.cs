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
internal async Task R_TheChariot_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("TheChariot").Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)

			.WithHitFx("vfx/vfx_attack_blunt", null, "heavy_attack.mp3")

			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_TheChariot_Vars => new DynamicVar[]{new DamageVar(25m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_TheChariot():FoolPrototypeCard(RoleCatalog.Card("TheChariot")) {  }