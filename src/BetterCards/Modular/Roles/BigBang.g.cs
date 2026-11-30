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
internal async Task R_BigBang_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await CardPileCmd.Draw(choiceContext, RoleVars("BigBang").Cards.BaseValue, base.Owner);
}
internal async Task R_BigBang_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PlayerCmd.GainStars(RoleVars("BigBang").Stars.BaseValue, base.Owner);
}
internal async Task R_BigBang_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PlayerCmd.GainEnergy(RoleVars("BigBang").Energy.IntValue, base.Owner);
}
internal async Task R_BigBang_Play3(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await RoleForge.Forge(RoleVars("BigBang").Forge.IntValue, base.Owner, this);
}
private IEnumerable<DynamicVar> R_BigBang_Vars => new DynamicVar[4]
	{
		new CardsVar(1),
		new EnergyVar(1),
		new StarsVar(1),
		new ForgeVar(5)
	};
}
public sealed class BetterCardsRole_114_BigBang():FoolPrototypeCard(RoleCatalog.Card("BigBang")) {  }