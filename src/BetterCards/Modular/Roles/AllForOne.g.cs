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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_AllForOne_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("AllForOne").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_heavy_blunt", null, "blunt_attack.mp3")
			.WithHitVfxSpawnedAtBase()
			.Execute(choiceContext);
}
internal async Task R_AllForOne_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> enumerable = PileType.Discard.GetPile(base.Owner).Cards.Where(R_AllForOne_Filter).ToList();
foreach (CardModel item in enumerable)
		{
			await CardPileCmd.Add(item, PileType.Hand);
		}
}
private IEnumerable<DynamicVar> R_AllForOne_Vars => new DynamicVar[]{new DamageVar(10m, ValueProp.Move)};
private bool R_AllForOne_Filter(CardModel card)
	{
		bool flag = card.EnergyCost.GetWithModifiers(CostModifiers.All) == 0 && !card.EnergyCost.CostsX;
		bool flag2 = flag;
		if (flag2)
		{
			CardType type = card.Type;
			bool flag3 = (uint)(type - 1) <= 2u;
			flag2 = flag3;
		}
		return flag2;
	}
}
public sealed class BetterCardsRole_114_AllForOne():FoolPrototypeCard(RoleCatalog.Card("AllForOne")) {  }