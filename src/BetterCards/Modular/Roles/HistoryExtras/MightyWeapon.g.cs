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
internal async Task R_MightyWeapon_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("MightyWeapon").Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)

			.WithHitFx("vfx/vfx_attack_slash")

			.Execute(choiceContext);
}
internal async Task R_MightyWeapon_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
for (int i = 0; i < RoleVars("MightyWeapon").Cards.IntValue; i++)

		{

			CardModel card = base.CombatState.CreateCard<Dazed>(base.Owner);

			CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, base.Owner, CardPilePosition.Random));

		}
}
private IEnumerable<DynamicVar> R_MightyWeapon_Vars => new DynamicVar[2]

	{

		new DamageVar(25m, ValueProp.Move),

		new CardsVar(2)

	};
}
public sealed class BetterCardsRole_114_MightyWeapon():FoolPrototypeCard(RoleCatalog.Card("MightyWeapon")) {  }