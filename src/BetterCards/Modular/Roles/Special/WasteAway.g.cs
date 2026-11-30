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
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_WasteAway_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await R_WasteAway_OnChosen();
}
private IEnumerable<DynamicVar> R_WasteAway_Vars => new DynamicVar[]{new PowerVar<WasteAwayPower>(1m)};
public async Task R_WasteAway_OnChosen()

	{

		await PowerCmd.Apply<WasteAwayPower>(new ThrowingPlayerChoiceContext(), base.Owner.Creature, RoleVars("WasteAway")["WasteAwayPower"].IntValue, base.Owner.Creature, this);

	}
}
public sealed class BetterCardsRole_114_WasteAway():FoolPrototypeCard(RoleCatalog.Card("WasteAway")) { public override bool CanBeGeneratedInCombat => false; }