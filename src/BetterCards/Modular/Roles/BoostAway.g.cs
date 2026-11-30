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
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_BoostAway_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("BoostAway").Block, cardPlay);
}
internal async Task R_BoostAway_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel card = base.CombatState.CreateCard<Dazed>(base.Owner);
CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Discard, base.Owner));
await Cmd.Wait(0.5f);

}
private IEnumerable<DynamicVar> R_BoostAway_Vars => new DynamicVar[]{new BlockVar(6m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_BoostAway():FoolPrototypeCard(RoleCatalog.Card("BoostAway")) {  }