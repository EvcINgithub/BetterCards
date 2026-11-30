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
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Glacier_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("Glacier").Block, cardPlay);
}
internal async Task R_Glacier_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
for (int i = 0; i < 2; i++)
		{
			await OrbCmd.Channel<FrostOrb>(choiceContext, base.Owner);
		}
}
private IEnumerable<DynamicVar> R_Glacier_Vars => new DynamicVar[]{new BlockVar(6m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Glacier():FoolPrototypeCard(RoleCatalog.Card("Glacier")) {  }