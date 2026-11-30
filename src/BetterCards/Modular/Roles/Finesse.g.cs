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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Finesse_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("Finesse").Block, cardPlay);
}
internal async Task R_Finesse_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("Finesse").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_Finesse_Vars => new DynamicVar[2]
	{
		new BlockVar(4m, ValueProp.Move),
		new CardsVar(1)
	};
}
public sealed class BetterCardsRole_114_Finesse():FoolPrototypeCard(RoleCatalog.Card("Finesse")) {  }