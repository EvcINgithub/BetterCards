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
internal async Task R_EchoingSlash_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
await using AttackContext attackContext = await AttackCommand.CreateContextAsync(base.CombatState, choiceContext, cardPlay);
int attackCount = 1;
while (attackCount > 0)
		{
			attackCount--;
			IEnumerable<DamageResult> enumerable = await CreatureCmd.Damage(choiceContext, base.CombatState?.HittableEnemies, RoleVars("EchoingSlash").Damage, base.Owner.Creature, this, cardPlay);
			attackContext.AddHit(enumerable);
			attackCount += enumerable.Count((DamageResult r) => r.WasTargetKilled);
		}
}
private IEnumerable<DynamicVar> R_EchoingSlash_Vars => new DynamicVar[]{new DamageVar(10m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_EchoingSlash():FoolPrototypeCard(RoleCatalog.Card("EchoingSlash")) {  }