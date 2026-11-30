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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Dominate_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, RoleVars("Dominate")["VulnerablePower"].BaseValue, base.Owner.Creature, this);
}
internal async Task R_Dominate_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int num = cardPlay.Target.GetPower<VulnerablePower>()?.Amount ?? 0;
await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, num * RoleVars("Dominate")["StrengthPerVulnerable"].BaseValue, base.Owner.Creature, this);
}
private const string R_Dominate__strengthPerVulnerableKey = "StrengthPerVulnerable";
private IEnumerable<DynamicVar> R_Dominate_Vars => new DynamicVar[2]
	{
		new PowerVar<VulnerablePower>(1m),
		new DynamicVar("StrengthPerVulnerable", 1m)
	};
}
public sealed class BetterCardsRole_114_Dominate():FoolPrototypeCard(RoleCatalog.Card("Dominate")) {  }