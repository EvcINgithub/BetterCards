// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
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
internal async Task R_BloodWall_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
VfxCmd.PlayOnCreatureCenter(base.Owner.Creature, "vfx/vfx_bloody_impact");
await CreatureCmd.Damage(choiceContext, base.Owner.Creature, RoleVars("BloodWall").HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
}
internal async Task R_BloodWall_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
SfxCmd.Play("event:/sfx/characters/ironclad/ironclad_bloodwall");
VfxCmd.PlayOnCreature(base.Owner.Creature, "vfx/vfx_blood_wall");
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("BloodWall").Block, cardPlay);
}
private const string R_BloodWall__bloodWallVfxPath = "vfx/vfx_blood_wall";
private const string R_BloodWall__bloodWallSfx = "event:/sfx/characters/ironclad/ironclad_bloodwall";
private IEnumerable<DynamicVar> R_BloodWall_Vars => new DynamicVar[2]
	{
		new HpLossVar(2m),
		new BlockVar(16m, ValueProp.Move)
	};
}
public sealed class BetterCardsRole_114_BloodWall():FoolPrototypeCard(RoleCatalog.Card("BloodWall")) {  }