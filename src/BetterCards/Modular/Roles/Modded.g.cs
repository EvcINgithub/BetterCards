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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Modded_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
await OrbCmd.AddSlots(base.Owner, RoleVars("Modded").Repeat.IntValue);
}
internal async Task R_Modded_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("Modded").Cards.BaseValue, base.Owner);
}
internal async Task R_Modded_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
base.EnergyCost.AddThisCombat(1);
}
private IEnumerable<DynamicVar> R_Modded_Vars => new DynamicVar[2]
	{
		new RepeatVar(1),
		new CardsVar(1)
	};
}
public sealed class BetterCardsRole_114_Modded():FoolPrototypeCard(RoleCatalog.Card("Modded")) {  }