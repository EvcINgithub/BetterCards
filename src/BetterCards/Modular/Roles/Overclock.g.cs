// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Overclock_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NFireBurningVfx child = NFireBurningVfx.Create(base.Owner.Creature, 1f, goingRight: false);
NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
await CardPileCmd.Draw(choiceContext, RoleVars("Overclock").Cards.BaseValue, base.Owner);
}
internal async Task R_Overclock_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel card = base.CombatState.CreateCard<Burn>(base.Owner);
CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Discard, base.Owner));
await Cmd.Wait(0.5f);

}
private IEnumerable<DynamicVar> R_Overclock_Vars => new DynamicVar[]{new CardsVar(2)};
}
public sealed class BetterCardsRole_114_Overclock():FoolPrototypeCard(RoleCatalog.Card("Overclock")) {  }