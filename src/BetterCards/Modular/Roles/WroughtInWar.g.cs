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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_WroughtInWar_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("WroughtInWar").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_blunt")
			.Execute(choiceContext);
}
internal async Task R_WroughtInWar_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await RoleForge.Forge(RoleVars("WroughtInWar").Forge.IntValue, base.Owner, this);
}
private IEnumerable<DynamicVar> R_WroughtInWar_Vars => new DynamicVar[2]
	{
		new DamageVar(7m, ValueProp.Move),
		new ForgeVar(7)
	};
}
public sealed class BetterCardsRole_114_WroughtInWar():FoolPrototypeCard(RoleCatalog.Card("WroughtInWar")) {  }