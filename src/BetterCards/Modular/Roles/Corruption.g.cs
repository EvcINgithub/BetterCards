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
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Corruption_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NPowerUpVfx.CreateNormal(base.Owner.Creature);
await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
await PowerCmd.Apply<CorruptionPower>(choiceContext, base.Owner.Creature, RoleVars("Corruption")["Power"].BaseValue, base.Owner.Creature, this);
}
private const string R_Corruption__powerVarName = "Power";
private IEnumerable<DynamicVar> R_Corruption_Vars => new DynamicVar[]{new DynamicVar("Power", 1m)};
}
public sealed class BetterCardsRole_114_Corruption():FoolPrototypeCard(RoleCatalog.Card("Corruption")) {  }