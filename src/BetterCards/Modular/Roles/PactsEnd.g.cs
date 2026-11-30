// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_PactsEnd_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (R_PactsEnd_CanDealDamage)
		{
			await DamageCmd.Attack(RoleVars("PactsEnd").Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
				.WithAttackerAnim(Ironclad.GetHeavyAnimIfApplicable(base.Owner.Character), Ironclad.GetHeavyAttackDelayIfApplicable(base.Owner.Character))
				.WithHitFx("vfx/vfx_heavy_blunt", null, "heavy_attack.mp3")
				.WithHitVfxSpawnedAtBase()
				.Execute(choiceContext);
		}
}
private IEnumerable<DynamicVar> R_PactsEnd_Vars => new DynamicVar[2]
	{
		new DamageVar(18m, ValueProp.Move),
		new CardsVar(3)
	};
private bool R_PactsEnd_CanDealDamage => CardPile.GetCards(base.Owner, PileType.Exhaust).Count() >= RoleVars("PactsEnd").Cards.IntValue;
}
public sealed class BetterCardsRole_114_PactsEnd():FoolPrototypeCard(RoleCatalog.Card("PactsEnd")) {  }