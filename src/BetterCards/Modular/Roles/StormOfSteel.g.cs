// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_StormOfSteel_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> enumerable = PileType.Hand.GetPile(base.Owner).Cards.ToList();
int handSize = enumerable.Count();
await CardCmd.Discard(choiceContext, enumerable);
await Cmd.CustomScaledWait(0f, 0.25f);
IEnumerable<CardModel> enumerable2 = await Shiv.CreateInHand(base.Owner, handSize, base.CombatState);
if (!(RoleVars("StormOfSteel")["upgradeMode"].BaseValue>0))
		{
			return;
		}
foreach (CardModel item in enumerable2)
		{
			CardCmd.Upgrade(item);
		}
}
}
public sealed class BetterCardsRole_114_StormOfSteel():FoolPrototypeCard(RoleCatalog.Card("StormOfSteel")) {  }