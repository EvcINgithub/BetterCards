// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_MoltenFist_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("MoltenFist").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_molten_fist", null, "blunt_attack.mp3")
			.Execute(choiceContext);
}
internal async Task R_MoltenFist_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int num = (cardPlay.Target.IsAlive ? cardPlay.Target.GetPowerAmount<VulnerablePower>() : 0);
if (num > 0)
		{
			await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, num, base.Owner.Creature, this);
		}
}
private const string R_MoltenFist__moltenFistVfxPath = "vfx/vfx_molten_fist";
private IEnumerable<DynamicVar> R_MoltenFist_Vars => new DynamicVar[]{new DamageVar(10m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_MoltenFist():FoolPrototypeCard(RoleCatalog.Card("MoltenFist")) {  }