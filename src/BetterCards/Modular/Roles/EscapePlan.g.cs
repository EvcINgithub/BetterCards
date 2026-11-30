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
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_EscapePlan_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel cardModel = (await CardPileCmd.Draw(choiceContext, 1m, base.Owner)).FirstOrDefault();
if (cardModel != null && cardModel.Type == CardType.Skill)
		{
			await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("EscapePlan").Block, cardPlay);
		}
}
private IEnumerable<DynamicVar> R_EscapePlan_Vars => new DynamicVar[]{new BlockVar(3m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_EscapePlan():FoolPrototypeCard(RoleCatalog.Card("EscapePlan")) {  }