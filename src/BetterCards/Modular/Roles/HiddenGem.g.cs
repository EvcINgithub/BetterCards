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
internal async Task R_HiddenGem_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
List<CardModel> list = PileType.Draw.GetPile(base.Owner).Cards.ToList();
if (list.Count == 0)
		{
			return;
		}
List<CardModel> list2 = list.Where(delegate(CardModel c)
		{
			bool flag = !c.Keywords.Contains(CardKeyword.Unplayable);
			bool flag2 = flag;
			if (flag2)
			{
				CardType type = c.Type;
				bool flag3 = (uint)(type - 5) <= 1u;
				flag2 = !flag3;
			}
			return flag2 && c.GetEnchantedReplayCount() < 1;
		}).ToList();
List<CardModel> list3 = list2.Where(delegate(CardModel c)
		{
			CardType type = c.Type;
			return (uint)(type - 1) <= 2u;
		}).ToList();
IEnumerable<CardModel> items = ((list3.Count == 0) ? list2 : list3);
CardModel cardModel = base.Owner.RunState.Rng.CombatCardSelection.NextItem(items);
if (cardModel != null)
		{
			cardModel.BaseReplayCount += RoleVars("HiddenGem")["Replay"].IntValue;
			CardCmd.Preview(cardModel);
		}
}
private const string R_HiddenGem__replayKey = "Replay";
private IEnumerable<DynamicVar> R_HiddenGem_Vars => new DynamicVar[]{new IntVar("Replay", 2m)};
}
public sealed class BetterCardsRole_114_HiddenGem():FoolPrototypeCard(RoleCatalog.Card("HiddenGem")) { public override bool CanBeGeneratedInCombat => ActiveEffects.Any(e=>e.Template=="Legacy099.HiddenGem"); }
