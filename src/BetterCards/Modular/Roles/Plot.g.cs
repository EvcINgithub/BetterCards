// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Plot_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<Creature> enumerable = from c in base.CombatState.GetTeammatesOf(base.Owner.Creature)
			where c != null && c.IsAlive && c.IsPlayer
			select c;
foreach (Creature item in enumerable)
		{
			await PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, item, RoleVars("Plot").Cards.BaseValue, base.Owner.Creature, this);
		}
}
private IEnumerable<DynamicVar> R_Plot_Vars => new DynamicVar[]{new CardsVar(2)};
}
public sealed class BetterCardsRole_114_Plot():FoolPrototypeCard(RoleCatalog.Card("Plot")) { public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly; }