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
internal async Task R_GuidingStar_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Target);
if (nCreature != null)
		{
			SfxCmd.Play("event:/sfx/characters/regent/regent_guiding_star");
			NSmallMagicMissileVfx nSmallMagicMissileVfx = NSmallMagicMissileVfx.Create(nCreature.GetBottomOfHitbox(), new Color("50b598"));
			NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(nSmallMagicMissileVfx);
			await Cmd.Wait(nSmallMagicMissileVfx.WaitTime);
		}
await DamageCmd.Attack(RoleVars("GuidingStar").Damage.BaseValue).WithNoAttackerAnim().FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.Execute(choiceContext);
}
internal async Task R_GuidingStar_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, base.Owner.Creature, RoleVars("GuidingStar").Cards.BaseValue, base.Owner.Creature, this);
}
private const string R_GuidingStar__guidingStarSfx = "event:/sfx/characters/regent/regent_guiding_star";
private IEnumerable<DynamicVar> R_GuidingStar_Vars => new DynamicVar[2]
	{
		new DamageVar(12m, ValueProp.Move),
		new CardsVar(2)
	};
}
public sealed class BetterCardsRole_114_GuidingStar():FoolPrototypeCard(RoleCatalog.Card("GuidingStar")) {  }