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
internal async Task R_UpMySleeve_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
for (int i = 0; i < RoleVars("UpMySleeve").Cards.IntValue; i++)
		{
			await Shiv.CreateInHand(base.Owner, base.CombatState);
			await Cmd.Wait(0.1f);
		}
R_UpMySleeve_TimesPlayedThisCombat++;
base.EnergyCost.AddThisCombat(-1);
}
private int R_UpMySleeve__timesPlayedThisCombat {get=>(int)RoleState("UpMySleeve","_timesPlayedThisCombat",0);set=>SetRoleState("UpMySleeve","_timesPlayedThisCombat",value);}
private IEnumerable<DynamicVar> R_UpMySleeve_Vars => new DynamicVar[]{new CardsVar(3)};
private int R_UpMySleeve_TimesPlayedThisCombat
	{
		get
		{
			return R_UpMySleeve__timesPlayedThisCombat;
		}
		set
		{
			AssertMutable();
			R_UpMySleeve__timesPlayedThisCombat = value;
		}
	}
}
public sealed class BetterCardsRole_114_UpMySleeve():FoolPrototypeCard(RoleCatalog.Card("UpMySleeve")) {  }