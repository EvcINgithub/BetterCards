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
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Slimed_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NGoopyImpactVfx nGoopyImpactVfx = NGoopyImpactVfx.Create(base.Owner.Creature);
if (nGoopyImpactVfx != null)

		{

			NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nGoopyImpactVfx);

		}
await CardPileCmd.Draw(choiceContext, RoleVars("Slimed").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_Slimed_Vars => new DynamicVar[]{new CardsVar(1)};
}
public sealed class BetterCardsRole_114_Slimed():FoolPrototypeCard(RoleCatalog.Card("Slimed")) {  }