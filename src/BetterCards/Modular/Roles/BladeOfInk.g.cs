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
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_BladeOfInk_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
foreach (CardModel item in await Shiv.CreateInHand(base.Owner, RoleVars("BladeOfInk").Cards.IntValue, base.CombatState))
		{
			CardCmd.Enchant<Inky>(item, 1m);
		}
}
private IEnumerable<DynamicVar> R_BladeOfInk_Vars => new DynamicVar[]{new CardsVar(2)};
}
public sealed class BetterCardsRole_114_BladeOfInk():FoolPrototypeCard(RoleCatalog.Card("BladeOfInk")) {  }