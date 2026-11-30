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
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_FlashOfSteel_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NThinSliceVfx.Create(cardPlay.Target));
float num = base.Owner.Character.AttackAnimDelay;
if (SaveManager.Instance.PrefsSave.FastMode == FastModeType.Normal)
		{
			num += 0.2f;
		}
await DamageCmd.Attack(RoleVars("FlashOfSteel").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithAttackerAnim("Attack", num)
			.Execute(choiceContext);
}
internal async Task R_FlashOfSteel_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CardPileCmd.Draw(choiceContext, RoleVars("FlashOfSteel").Cards.BaseValue, base.Owner);
}
private IEnumerable<DynamicVar> R_FlashOfSteel_Vars => new DynamicVar[2]
	{
		new DamageVar(5m, ValueProp.Move),
		new CardsVar(1)
	};
}
public sealed class BetterCardsRole_114_FlashOfSteel():FoolPrototypeCard(RoleCatalog.Card("FlashOfSteel")) {  }