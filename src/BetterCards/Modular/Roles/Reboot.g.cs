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
internal async Task R_Reboot_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
foreach (CardModel item in PileType.Hand.GetPile(base.Owner).Cards.ToList())
		{
			await CardPileCmd.Add(item, PileType.Draw);
		}
await CardPileCmd.Shuffle(choiceContext, base.Owner);
}
internal async Task R_Reboot_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("Reboot").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_Reboot_Vars => new DynamicVar[]{new CardsVar(4)};
}
public sealed class BetterCardsRole_114_Reboot():FoolPrototypeCard(RoleCatalog.Card("Reboot")) {  }