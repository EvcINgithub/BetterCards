// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_TeslaCoil_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("TeslaCoil").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_TeslaCoil_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<LightningOrb> list = base.Owner.PlayerCombatState.OrbQueue.Orbs.OfType<LightningOrb>().ToList();
foreach (LightningOrb lightningOrb in list)
		{
			await OrbCmd.Passive(choiceContext, lightningOrb, cardPlay.Target);
			if ((RoleVars("TeslaCoil")["upgradeMode"].BaseValue>0))
			{
				await OrbCmd.Passive(choiceContext, lightningOrb, cardPlay.Target);
			}
		}
}
private IEnumerable<DynamicVar> R_TeslaCoil_Vars => new DynamicVar[]{new DamageVar(3m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_TeslaCoil():FoolPrototypeCard(RoleCatalog.Card("TeslaCoil")) {  }