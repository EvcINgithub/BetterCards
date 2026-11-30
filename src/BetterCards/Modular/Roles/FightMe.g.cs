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
internal async Task R_FightMe_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("FightMe").Damage.BaseValue).WithHitCount(RoleVars("FightMe").HitCount.IntValue).FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_blunt", null, "heavy_attack.mp3")
			.Execute(choiceContext);
}
internal async Task R_FightMe_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, RoleVars("FightMe")["StrengthPower"].BaseValue, base.Owner.Creature, this);
}
internal async Task R_FightMe_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<StrengthPower>(choiceContext, cardPlay.Target, RoleVars("FightMe")["EnemyStrength"].BaseValue, base.Owner.Creature, this);
}
private const string R_FightMe__enemyStrengthKey = "EnemyStrength";
private IEnumerable<DynamicVar> R_FightMe_Vars => new DynamicVar[4]
	{
		new DamageVar(5m, ValueProp.Move),
		new HitCountVar(2),
		new PowerVar<StrengthPower>(3m),
		new DynamicVar("EnemyStrength", 1m)
	};
}
public sealed class BetterCardsRole_114_FightMe():FoolPrototypeCard(RoleCatalog.Card("FightMe")) {  }