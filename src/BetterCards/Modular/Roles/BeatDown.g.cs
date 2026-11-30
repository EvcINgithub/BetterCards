// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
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
internal async Task R_BeatDown_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardPile pile = PileType.Discard.GetPile(base.Owner);
IEnumerable<CardModel> enumerable = pile.Cards.Where((CardModel c) => c.Type == CardType.Attack && !c.Keywords.Contains(CardKeyword.Unplayable)).ToList().StableShuffle(base.Owner.RunState.Rng.CombatCardSelection)
			.Take(RoleVars("BeatDown").Cards.IntValue);
foreach (CardModel item in enumerable)
		{
			if (!CombatManager.Instance.IsOverOrEnding)
			{
				if (item.TargetType == TargetType.AnyEnemy)
				{
					Creature target = base.Owner.RunState.Rng.CombatTargets.NextItem(base.CombatState.HittableEnemies);
					await CardCmd.AutoPlay(choiceContext, item, target);
				}
				else
				{
					await CardCmd.AutoPlay(choiceContext, item, null);
				}
				continue;
			}
			break;
		}
}
private IEnumerable<DynamicVar> R_BeatDown_Vars => new DynamicVar[]{new CardsVar(3)};
}
public sealed class BetterCardsRole_114_BeatDown():FoolPrototypeCard(RoleCatalog.Card("BeatDown")) {  }