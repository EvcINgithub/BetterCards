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
internal async Task R_BrightestFlame_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PlayerCmd.GainEnergy(RoleVars("BrightestFlame").Energy.IntValue, base.Owner);
}
internal async Task R_BrightestFlame_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("BrightestFlame").Cards.BaseValue, base.Owner);
}
internal async Task R_BrightestFlame_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.LoseMaxHp(choiceContext, base.Owner.Creature, RoleVars("BrightestFlame").MaxHp.BaseValue, this);
}
private IEnumerable<DynamicVar> R_BrightestFlame_Vars => new DynamicVar[3]

	{

		new MaxHpVar(2m),

		new EnergyVar(2),

		new CardsVar(2)

	};
}
public sealed class BetterCardsRole_114_BrightestFlame():FoolPrototypeCard(RoleCatalog.Card("BrightestFlame")) {  }