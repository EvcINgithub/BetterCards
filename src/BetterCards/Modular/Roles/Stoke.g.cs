// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Stoke_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
List<CardModel> list = PileType.Hand.GetPile(base.Owner).Cards.ToList();
int exhaustCount = list.Count;
foreach (CardModel item in list)
		{
			await CardCmd.Exhaust(choiceContext, item);
		}
List<CardModel> cards = CardFactory.GetForCombat(base.Owner, base.Owner.Character.CardPool.GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint), exhaustCount, base.Owner.RunState.Rng.CombatCardGeneration).ToList();
if ((RoleVars("Stoke")["upgradeMode"].BaseValue>0))
		{
			CardCmd.Upgrade(cards, CardPreviewStyle.None);
		}
await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, base.Owner);
}
}
public sealed class BetterCardsRole_114_Stoke():FoolPrototypeCard(RoleCatalog.Card("Stoke")) {  }