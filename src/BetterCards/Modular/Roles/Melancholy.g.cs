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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Melancholy_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("Melancholy").Block, cardPlay);
}
private IEnumerable<DynamicVar> R_Melancholy_Vars => new DynamicVar[2]
	{
		new BlockVar(13m, ValueProp.Move),
		new EnergyVar(1)
	};
public Task R_Melancholy_AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
	{
		if (wasRemovalPrevented)
		{
			return Task.CompletedTask;
		}
		CardPile pile = base.Pile;
		if (pile == null || !pile.IsCombatPile)
		{
			return Task.CompletedTask;
		}
		base.EnergyCost.AddThisCombat(-RoleVars("Melancholy").Energy.IntValue);
		return Task.CompletedTask;
	}
}
public sealed class BetterCardsRole_114_Melancholy():FoolPrototypeCard(RoleCatalog.Card("Melancholy")) {  }