// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Debt_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {

}
private IEnumerable<DynamicVar> R_Debt_Vars => new DynamicVar[]{new GoldVar(10)};
protected async Task R_Debt_OnTurnEndInHand(PlayerChoiceContext choiceContext)

	{

		int num = Mathf.Min(RoleVars("Debt").Gold.IntValue, base.Owner.Gold);

		await PlayerCmd.LoseGold(num, base.Owner);

	}
}
public sealed class BetterCardsRole_114_Debt():FoolPrototypeCard(RoleCatalog.Card("Debt")) { public override bool IsAllowedInBlitz => false; }