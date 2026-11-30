// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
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
internal async Task R_IAmInvincible_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("IAmInvincible").Block, cardPlay);
}
private IEnumerable<DynamicVar> R_IAmInvincible_Vars => new DynamicVar[]{new BlockVar(10m, ValueProp.Move)};
public async Task R_IAmInvincible_AfterAutoPostPlayPhaseEntered(PlayerChoiceContext choiceContext, Player player)
	{
		if (player == base.Owner)
		{
			CardPile pile = PileType.Draw.GetPile(base.Owner);
			if (pile.Cards.FirstOrDefault() == this)
			{
				await CardPileCmd.AutoPlayFromDrawPile(choiceContext, base.Owner, 1, CardPilePosition.Top, forceExhaust: false);
			}
		}
	}
}
public sealed class BetterCardsRole_114_IAmInvincible():FoolPrototypeCard(RoleCatalog.Card("IAmInvincible")) {  }