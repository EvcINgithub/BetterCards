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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_CrashLanding_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("CrashLanding").Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_heavy_blunt", null, "heavy_attack.mp3")
			.WithHitVfxSpawnedAtBase()
			.Execute(choiceContext);
}
internal async Task R_CrashLanding_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
int num = CardPile.MaxCardsInHand - CardPile.GetCards(base.Owner, PileType.Hand).Count();
List<CardModel> list = new List<CardModel>();
for (int i = 0; i < num; i++)
		{
			list.Add(base.CombatState.CreateCard<Debris>(base.Owner));
		}
await CardPileCmd.AddGeneratedCardsToCombat(list, PileType.Hand, base.Owner);
}
private IEnumerable<DynamicVar> R_CrashLanding_Vars => new DynamicVar[]{new DamageVar(21m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_CrashLanding():FoolPrototypeCard(RoleCatalog.Card("CrashLanding")) {  }