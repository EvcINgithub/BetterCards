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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Neurosurge_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
await PlayerCmd.GainEnergy(RoleVars("Neurosurge").Energy.BaseValue, base.Owner);
}
internal async Task R_Neurosurge_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("Neurosurge").Cards.BaseValue, base.Owner);
}
internal async Task R_Neurosurge_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<NeurosurgePower>(choiceContext, base.Owner.Creature, RoleVars("Neurosurge")["NeurosurgePower"].IntValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Neurosurge_Vars => new DynamicVar[3]
	{
		new PowerVar<NeurosurgePower>(3m),
		new EnergyVar(3),
		new CardsVar(2)
	};
}
public sealed class BetterCardsRole_114_Neurosurge():FoolPrototypeCard(RoleCatalog.Card("Neurosurge")) {  }