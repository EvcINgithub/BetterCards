// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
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
internal async Task R_Adrenaline_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (LocalContext.IsMe(base.Owner))
		{
			VfxCmd.PlayFullScreenInCombat("vfx/vfx_adrenaline", base.Owner.Creature);
		}
await PlayerCmd.GainEnergy(RoleVars("Adrenaline").Energy.IntValue, base.Owner);
}
internal async Task R_Adrenaline_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("Adrenaline").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_Adrenaline_Vars => new DynamicVar[2]
	{
		new EnergyVar(1),
		new CardsVar(2)
	};
}
public sealed class BetterCardsRole_114_Adrenaline():FoolPrototypeCard(RoleCatalog.Card("Adrenaline")) {  }