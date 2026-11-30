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
using MegaCrit.Sts2.Core.Models.Orbs;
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
internal async Task R_MeteorStrike_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Target);
if (nCreature != null)
		{
			NLargeMagicMissileVfx nLargeMagicMissileVfx = NLargeMagicMissileVfx.Create(nCreature.GetBottomOfHitbox(), new Color("50b598"));
			NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(nLargeMagicMissileVfx);
			await Cmd.Wait(nLargeMagicMissileVfx.WaitTime);
		}
await DamageCmd.Attack(RoleVars("MeteorStrike").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx(null, null, "blunt_attack.mp3")
			.Execute(choiceContext);
}
internal async Task R_MeteorStrike_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
for (int i = 0; i < 3; i++)
		{
			await OrbCmd.Channel<PlasmaOrb>(choiceContext, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_MeteorStrike_Vars => new DynamicVar[]{new DamageVar(24m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_MeteorStrike():FoolPrototypeCard(RoleCatalog.Card("MeteorStrike")) {  }