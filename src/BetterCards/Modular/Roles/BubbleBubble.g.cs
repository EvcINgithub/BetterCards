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
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_BubbleBubble_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Target);
if (nCreature != null)
		{
			NGaseousImpactVfx child = NGaseousImpactVfx.Create(nCreature.VfxSpawnPosition, new Color("83eb85"));
			NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(child);
		}
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
if (cardPlay.Target.HasPower<PoisonPower>())
		{
			await PowerCmd.Apply<PoisonPower>(choiceContext, cardPlay.Target, RoleVars("BubbleBubble").Poison.BaseValue, base.Owner.Creature, this);
		}
}
private IEnumerable<DynamicVar> R_BubbleBubble_Vars => new DynamicVar[]{new PowerVar<PoisonPower>(9m)};
}
public sealed class BetterCardsRole_114_BubbleBubble():FoolPrototypeCard(RoleCatalog.Card("BubbleBubble")) {  }