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
internal async Task R_DrumOfBattle_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("DrumOfBattle").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_DrumOfBattle_Vars => new DynamicVar[2]
	{
		new CardsVar(2),
		new EnergyVar(2)
	};
public async Task R_DrumOfBattle_AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
	{
		if (card == this && base.CombatState != null)
		{
			int playCount = await GeneratePlayCount(base.CombatState, null);
			for (int i = 0; i < playCount; i++)
			{
				await PlayerCmd.GainEnergy(RoleVars("DrumOfBattle").Energy.BaseValue, base.Owner);
			}
		}
	}
}
public sealed class BetterCardsRole_114_DrumOfBattle():FoolPrototypeCard(RoleCatalog.Card("DrumOfBattle")) {  }