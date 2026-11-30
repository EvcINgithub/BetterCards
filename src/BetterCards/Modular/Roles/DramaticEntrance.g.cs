// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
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
internal async Task R_DramaticEntrance_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
VfxCmd.PlayFullScreenInCombat("vfx/vfx_dramatic_entrance_fullscreen", base.Owner.Creature);
await DamageCmd.Attack(RoleVars("DramaticEntrance").Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
public const string R_DramaticEntrance_vfxPath = "vfx/vfx_dramatic_entrance_fullscreen";
private IEnumerable<DynamicVar> R_DramaticEntrance_Vars => new DynamicVar[]{new DamageVar(11m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_DramaticEntrance():FoolPrototypeCard(RoleCatalog.Card("DramaticEntrance")) {  }