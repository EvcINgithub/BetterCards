// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Brand_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
VfxCmd.PlayOnCreatureCenter(base.Owner.Creature, "vfx/vfx_bloody_impact");
await CreatureCmd.Damage(choiceContext, base.Owner.Creature, RoleVars("Brand").HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
}
internal async Task R_Brand_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardModel cardModel = (await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1), context: choiceContext, player: base.Owner, filter: null, source: this)).FirstOrDefault();
if (cardModel != null)
		{
			await CardCmd.Exhaust(choiceContext, cardModel);
		}
}
internal async Task R_Brand_Play2(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NGroundFireVfx.Create(base.Owner.Creature));
SfxCmd.Play("event:/sfx/characters/attack_fire");
await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, RoleVars("Brand").Strength.BaseValue, base.Owner.Creature, this);
}
private IEnumerable<DynamicVar> R_Brand_Vars => new DynamicVar[2]
	{
		new HpLossVar(1m),
		new PowerVar<StrengthPower>(1m)
	};
}
public sealed class BetterCardsRole_114_Brand():FoolPrototypeCard(RoleCatalog.Card("Brand")) {  }