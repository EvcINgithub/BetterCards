// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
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
internal async Task R_Metamorphosis_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> forCombat = CardFactory.GetForCombat(base.Owner, from c in base.Owner.Character.CardPool.GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint)

			where c.Type == CardType.Attack

			select c, RoleVars("Metamorphosis").Cards.IntValue, base.Owner.RunState.Rng.CombatCardGeneration);
foreach (CardModel item in forCombat)

		{

			item.SetToFreeThisCombat();

			CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(item, PileType.Draw, base.Owner, CardPilePosition.Random));

		}
}
private IEnumerable<DynamicVar> R_Metamorphosis_Vars => new DynamicVar[]{new CardsVar(3)};
}
public sealed class BetterCardsRole_114_Metamorphosis():FoolPrototypeCard(RoleCatalog.Card("Metamorphosis")) {  }