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
internal async Task R_SummonForth_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
IEnumerable<CardModel> cards = base.Owner.PlayerCombatState.AllCards.Where(RoleForge.IsBlade).Where(delegate(CardModel c)
		{
			CardPile? pile = c.Pile;
			return pile == null || pile.Type != PileType.Hand;
		});
await CardPileCmd.Add(cards, PileType.Hand);
}
internal async Task R_SummonForth_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await RoleForge.Forge(RoleVars("SummonForth").Forge.IntValue, base.Owner, this);
}
private IEnumerable<DynamicVar> R_SummonForth_Vars => new DynamicVar[]{new ForgeVar(8)};
}
public sealed class BetterCardsRole_114_SummonForth():FoolPrototypeCard(RoleCatalog.Card("SummonForth")) {  }