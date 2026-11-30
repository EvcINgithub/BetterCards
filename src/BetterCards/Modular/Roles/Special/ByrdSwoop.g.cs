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
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_ByrdSwoop_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("ByrdSwoop").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)

			.WithAttackerAnim("Attack", base.Owner.Character.AttackAnimDelay, base.Owner.PlayerCombatState.GetPet<Byrdpip>())

			.WithAttackerFx(() => NByrdpipReadyToEvolveVfx.Create(base.Owner))

			.WithHitFx("vfx/vfx_attack_slash", "event:/sfx/byrdpip/byrdpip_attack")

			.Execute(choiceContext);
}
public const string R_ByrdSwoop_attackSfx = "event:/sfx/byrdpip/byrdpip_attack";
private IEnumerable<DynamicVar> R_ByrdSwoop_Vars => new DynamicVar[]{new DamageVar(14m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_ByrdSwoop():FoolPrototypeCard(RoleCatalog.Card("ByrdSwoop")) {  }