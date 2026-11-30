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
internal async Task R_Dirge_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
int xValue = ResolveEnergyXValue();
for (int i = 0; i < xValue; i++)
		{
			await OstyCmd.Summon(choiceContext, base.Owner, RoleVars("Dirge").Summon.BaseValue, this);
		}
List<CardModel> list = RoleTokens.CreateSouls(base.Owner, xValue, base.CombatState).ToList();
if ((RoleVars("Dirge")["upgradeMode"].BaseValue>0))
		{
			foreach (CardModel item in list)
			{
				CardCmd.Upgrade(item);
			}
		}
CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(list, PileType.Draw, base.Owner, CardPilePosition.Random));
}
private IEnumerable<DynamicVar> R_Dirge_Vars => new DynamicVar[]{new SummonVar(3m)};
}
public sealed class BetterCardsRole_114_Dirge():FoolPrototypeCard(RoleCatalog.Card("Dirge")) {  }