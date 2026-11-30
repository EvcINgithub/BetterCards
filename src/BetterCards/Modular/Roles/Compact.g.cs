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
internal async Task R_Compact_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("Compact").Block, cardPlay);
}
internal async Task R_Compact_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<CardModel> list = PileType.Hand.GetPile(base.Owner).Cards.Where((CardModel c) => c != null && c.IsTransformable && c.Type == CardType.Status).ToList();
List<CardTransformation> list2 = new List<CardTransformation>();
foreach (CardModel item in list)
		{
			CardModel cardModel = base.CombatState.CreateCard<Fuel>(base.Owner);
			if ((RoleVars("Compact")["upgradeMode"].BaseValue>0))
			{
				CardCmd.Upgrade(cardModel);
			}
			list2.Add(new CardTransformation(item, cardModel));
		}
await CardCmd.Transform(list2, null);
}
private IEnumerable<DynamicVar> R_Compact_Vars => new DynamicVar[]{new BlockVar(6m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Compact():FoolPrototypeCard(RoleCatalog.Card("Compact")) {  }