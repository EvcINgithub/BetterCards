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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Glow_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PlayerCmd.GainStars(RoleVars("Glow").Stars.BaseValue, base.Owner);
}
internal async Task R_Glow_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("Glow").Cards.BaseValue, base.Owner);
}
internal async Task R_Glow_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, base.Owner.Creature, RoleVars("Glow").Cards.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Glow_Vars => new DynamicVar[2]
	{
		new StarsVar(1),
		new CardsVar(1)
	};
}
public sealed class BetterCardsRole_114_Glow():FoolPrototypeCard(RoleCatalog.Card("Glow")) {  }