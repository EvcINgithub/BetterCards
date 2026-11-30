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
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_MementoMori_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IReadOnlyList<Creature> hittableEnemies = base.CombatState.HittableEnemies;
if (hittableEnemies.Count != 0)
		{
			Creature target = hittableEnemies.MinBy((Creature c) => c.CurrentHp);
			await DamageCmd.Attack(RoleVars("MementoMori").Damage.IntValue).FromCard(this, cardPlay).Targeting(target)
				.WithHitFx("vfx/vfx_attack_slash")
				.Execute(choiceContext);
		}
}
private IEnumerable<DynamicVar> R_MementoMori_Vars => new DynamicVar[]{new DamageVar(19m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_MementoMori():FoolPrototypeCard(RoleCatalog.Card("MementoMori")) {  }