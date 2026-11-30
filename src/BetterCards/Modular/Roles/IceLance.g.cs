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
internal async Task R_IceLance_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("IceLance").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_IceLance_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
for (int i = 0; i < RoleVars("IceLance").Repeat.IntValue; i++)
		{
			await OrbCmd.Channel<FrostOrb>(choiceContext, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_IceLance_Vars => new DynamicVar[2]
	{
		new DamageVar(19m, ValueProp.Move),
		new RepeatVar(3)
	};
}
public sealed class BetterCardsRole_114_IceLance():FoolPrototypeCard(RoleCatalog.Card("IceLance")) {  }