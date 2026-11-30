// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx.Cards;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_FanOfKnives_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await PowerCmd.Apply<FanOfKnivesPower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
for (int i = 0; i < RoleVars("FanOfKnives")["Shivs"].IntValue; i++)
		{
			await Shiv.CreateInHand(base.Owner, base.CombatState);
			await Cmd.CustomScaledWait(0.1f, 0.2f);
		}
}
private const string R_FanOfKnives__shivsKey = "Shivs";
private IEnumerable<DynamicVar> R_FanOfKnives_Vars => new DynamicVar[]{new CardsVar("Shivs", 4)};
public async Task R_FanOfKnives_OnEnqueuePlayVfx(Creature? target)
	{
		base.Owner.Creature.GetBackVfxContainer()?.AddChildSafely(NFanOfKnivesVfx.Create(base.Owner.Creature));
		await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
	}
}
public sealed class BetterCardsRole_114_FanOfKnives():FoolPrototypeCard(RoleCatalog.Card("FanOfKnives")) {  }