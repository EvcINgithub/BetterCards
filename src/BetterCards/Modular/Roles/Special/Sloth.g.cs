// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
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
internal async Task R_Sloth_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await R_Sloth_OnChosen();
}
private IEnumerable<DynamicVar> R_Sloth_Vars => new DynamicVar[]{new PowerVar<SlothPower>(3m)};
public async Task R_Sloth_OnChosen()

	{

		await PowerCmd.Apply<SlothPower>(new ThrowingPlayerChoiceContext(), base.Owner.Creature, RoleVars("Sloth")["SlothPower"].IntValue, base.Owner.Creature, this);

	}
}
public sealed class BetterCardsRole_114_Sloth():FoolPrototypeCard(RoleCatalog.Card("Sloth")) { public override bool CanBeGeneratedInCombat => false; }