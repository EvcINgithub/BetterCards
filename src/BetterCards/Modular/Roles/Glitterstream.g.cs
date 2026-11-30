// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Glitterstream_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
BlockVar blockVar = (BlockVar)RoleVars("Glitterstream")["BlockNextTurn"];
IEnumerable<AbstractModel> modifiers;
decimal blockNextTurnAmount = Hook.ModifyBlock(base.CombatState, base.Owner.Creature, blockVar.BaseValue, blockVar.Props, this, cardPlay, out modifiers);
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("Glitterstream").Block, cardPlay);
await PowerCmd.Apply<BlockNextTurnPower>(choiceContext, base.Owner.Creature, blockNextTurnAmount, base.Owner.Creature, this);
}
private const string R_Glitterstream__blockNextTurnKey = "BlockNextTurn";
private IEnumerable<DynamicVar> R_Glitterstream_Vars => new DynamicVar[2]
	{
		new BlockVar(11m, ValueProp.Move),
		new BlockVar("BlockNextTurn", 5m, ValueProp.Move)
	};
}
public sealed class BetterCardsRole_114_Glitterstream():FoolPrototypeCard(RoleCatalog.Card("Glitterstream")) {  }