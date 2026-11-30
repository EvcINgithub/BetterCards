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
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_BoneShards_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (!Osty.CheckMissingWithAnim(base.Owner))
		{
			await DamageCmd.Attack(RoleVars("BoneShards").OstyDamage.BaseValue).FromOsty(base.Owner.Osty, this, cardPlay).TargetingAllOpponents(base.CombatState)
				.WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
				.Execute(choiceContext);
			await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("BoneShards").Block, cardPlay);
			if (base.Owner.IsOstyAlive)
			{
				await CreatureCmd.Kill(base.Owner.Osty, this);
			}
		}
}
private IEnumerable<DynamicVar> R_BoneShards_Vars => new DynamicVar[2]
	{
		new OstyDamageVar(9m, ValueProp.Move),
		new BlockVar(9m, ValueProp.Move)
	};
}
public sealed class BetterCardsRole_114_BoneShards():FoolPrototypeCard(RoleCatalog.Card("BoneShards")) {  }