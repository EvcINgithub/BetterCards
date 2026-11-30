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
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_GrandFinale_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NGrandFinaleVfx nGrandFinaleVfx = NGrandFinaleVfx.Create(base.Owner.Creature);
if (nGrandFinaleVfx != null)
		{
			NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nGrandFinaleVfx);
			await Cmd.Wait(1.625f);
		}
await DamageCmd.Attack(RoleVars("GrandFinale").Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
			.WithHitVfxNode(NGrandFinaleImpactVfx.Create)
			.WithHitFx(null, null, "blunt_attack.mp3")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_GrandFinale_Vars => new DynamicVar[]{new DamageVar(60m, ValueProp.Move)};
protected bool R_GrandFinale_IsPlayable => PileType.Draw.GetPile(base.Owner).Cards.Count == 0;
}
public sealed class BetterCardsRole_114_GrandFinale():FoolPrototypeCard(RoleCatalog.Card("GrandFinale")) {  }