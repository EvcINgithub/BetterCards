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
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_FranticEscape_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
Creature sandpitEnemy = R_FranticEscape_GetSandpitEnemy();
SandpitPower sandpitPower = sandpitEnemy?.Powers.OfType<SandpitPower>().FirstOrDefault((SandpitPower s) => s.Target == base.Owner.Creature);
if (sandpitPower != null)

		{

			await PowerCmd.ModifyAmount(choiceContext, sandpitPower, 1m, sandpitEnemy, this);

		}
}
internal async Task R_FranticEscape_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
base.EnergyCost.AddThisCombat(1);
}
private Creature? R_FranticEscape_GetSandpitEnemy()

	{

		return base.CombatState?.Enemies.FirstOrDefault((Creature c) => c.HasPower<SandpitPower>());

	}
}
public sealed class BetterCardsRole_114_FranticEscape():FoolPrototypeCard(RoleCatalog.Card("FranticEscape")) { public override bool CanBeGeneratedInCombat => false; }