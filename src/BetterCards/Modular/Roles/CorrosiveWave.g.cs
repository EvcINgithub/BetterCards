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
internal async Task R_CorrosiveWave_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await PowerCmd.Apply<CorrosiveWavePower>(choiceContext, base.Owner.Creature, RoleVars("CorrosiveWave")["CorrosiveWave"].BaseValue, base.Owner.Creature, this);
}
private const string R_CorrosiveWave__powerKey = "CorrosiveWave";
private IEnumerable<DynamicVar> R_CorrosiveWave_Vars => new DynamicVar[]{new DynamicVar("CorrosiveWave", 2m)};
}
public sealed class BetterCardsRole_114_CorrosiveWave():FoolPrototypeCard(RoleCatalog.Card("CorrosiveWave")) {  }