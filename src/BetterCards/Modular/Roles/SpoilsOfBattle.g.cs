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
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_SpoilsOfBattle_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await RoleForge.Forge(RoleVars("SpoilsOfBattle").Forge.IntValue, base.Owner, this);
}
internal async Task R_SpoilsOfBattle_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("SpoilsOfBattle").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_SpoilsOfBattle_Vars => new DynamicVar[2]
	{
		new ForgeVar(6),
		new CardsVar(2)
	};
}
public sealed class BetterCardsRole_114_SpoilsOfBattle():FoolPrototypeCard(RoleCatalog.Card("SpoilsOfBattle")) {  }