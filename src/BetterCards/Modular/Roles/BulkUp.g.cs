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
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_BulkUp_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
OrbCmd.RemoveSlots(base.Owner, RoleVars("BulkUp")["OrbSlots"].IntValue);
}
internal async Task R_BulkUp_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, RoleVars("BulkUp").Strength.BaseValue, base.Owner.Creature, this);
}
internal async Task R_BulkUp_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<DexterityPower>(choiceContext, base.Owner.Creature, RoleVars("BulkUp").Dexterity.BaseValue, base.Owner.Creature, this);
}
private const string R_BulkUp__orbSlotVar = "OrbSlots";
private IEnumerable<DynamicVar> R_BulkUp_Vars => new DynamicVar[3]
	{
		new DynamicVar("OrbSlots", 1m),
		new PowerVar<StrengthPower>(2m),
		new PowerVar<DexterityPower>(2m)
	};
}
public sealed class BetterCardsRole_114_BulkUp():FoolPrototypeCard(RoleCatalog.Card("BulkUp")) {  }