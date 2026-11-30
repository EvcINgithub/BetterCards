// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Cinder_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Cinder").Damage.BaseValue).FromCard(this, cardPlay).WithAttackerAnim(Ironclad.GetHeavyAnimIfApplicable(base.Owner.Character), Ironclad.GetHeavyAttackDelayIfApplicable(base.Owner.Character))
			.Targeting(cardPlay.Target)
			.WithHitVfxNode((Creature t) => NFireBurstVfx.Create(t, 0.75f))
			.Execute(choiceContext);
}
internal async Task R_Cinder_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardPile pile = PileType.Hand.GetPile(base.Owner);
CardModel cardModel = base.Owner.RunState.Rng.CombatCardSelection.NextItem(pile.Cards);
if (cardModel != null)
		{
			await CardCmd.Exhaust(choiceContext, cardModel);
		}
}
private IEnumerable<DynamicVar> R_Cinder_Vars => new DynamicVar[]{new DamageVar(18m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Cinder():FoolPrototypeCard(RoleCatalog.Card("Cinder")) {  }