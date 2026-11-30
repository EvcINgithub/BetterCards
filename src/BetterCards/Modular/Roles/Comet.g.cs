// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Comet_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Target);
if (nCreature != null)
		{
			NSmallMagicMissileVfx nSmallMagicMissileVfx = NSmallMagicMissileVfx.Create(nCreature.GetBottomOfHitbox(), new Color("50b598"));
			NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(nSmallMagicMissileVfx);
			await Cmd.Wait(nSmallMagicMissileVfx.WaitTime);
		}
await DamageCmd.Attack(RoleVars("Comet").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithNoAttackerAnim()
			.Execute(choiceContext);
}
internal async Task R_Comet_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, RoleVars("Comet").Weak.BaseValue, base.Owner.Creature, this);
}
internal async Task R_Comet_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, RoleVars("Comet").Vulnerable.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Comet_Vars => new DynamicVar[3]
	{
		new DamageVar(33m, ValueProp.Move),
		new PowerVar<VulnerablePower>(3m),
		new PowerVar<WeakPower>(3m)
	};
}
public sealed class BetterCardsRole_114_Comet():FoolPrototypeCard(RoleCatalog.Card("Comet")) {  }