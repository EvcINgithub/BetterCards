// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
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
internal async Task R_FiendFire_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<CardModel> list = PileType.Hand.GetPile(base.Owner).Cards.ToList();
int cardCount = list.Count;
foreach (CardModel item in list)
		{
			await CardCmd.Exhaust(choiceContext, item);
		}
float scale = 0.8f;
await DamageCmd.Attack(RoleVars("FiendFire").Damage.BaseValue).WithHitCount(cardCount).FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.BeforeDamage(delegate
			{
				NGroundFireVfx nGroundFireVfx = NGroundFireVfx.Create(cardPlay.Target);
				if (nGroundFireVfx == null)
				{
					return Task.CompletedTask;
				}
				SfxCmd.Play("event:/sfx/characters/attack_fire");
				nGroundFireVfx.Scale = Vector2.One * scale;
				NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nGroundFireVfx);
				scale += 0.1f;
				return Task.CompletedTask;
			})
			.Execute(choiceContext);
}
private const string R_FiendFire__calculatedHitsKey = "CalculatedHits";
private IEnumerable<DynamicVar> R_FiendFire_Vars => new DynamicVar[4]
	{
		new DamageVar(7m, ValueProp.Move),
		new CalculationBaseVar(0m),
		new CalculationExtraVar(1m),
		new CalculatedHitCountVar("CalculatedHits").WithMultiplier((CardModel card, Creature? _) => PileType.Hand.GetPile(card.Owner).Cards.Count((CardModel c) => c != card))
	};
}
public sealed class BetterCardsRole_114_FiendFire():FoolPrototypeCard(RoleCatalog.Card("FiendFire")) {  }