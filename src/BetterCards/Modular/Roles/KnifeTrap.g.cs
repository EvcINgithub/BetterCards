// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_KnifeTrap_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> enumerable = PileType.Exhaust.GetPile(base.Owner).Cards.Where((CardModel c) => c.Tags.Contains(CardTag.Shiv)).ToList();
bool flag = true;
foreach (CardModel item in enumerable)
		{
			if ((RoleVars("KnifeTrap")["upgradeMode"].BaseValue>0))
			{
				CardCmd.Upgrade(item, CardPreviewStyle.None);
			}
			await CardCmd.AutoPlay(choiceContext, item, cardPlay.Target, AutoPlayType.Default, skipXCapture: false, !flag);
			flag = false;
		}
}
private const string R_KnifeTrap__calculatedShivsKey = "CalculatedShivs";
private IEnumerable<DynamicVar> R_KnifeTrap_Vars => new DynamicVar[3]
	{
		new CalculationBaseVar(0m),
		new CalculationExtraVar(1m),
		new CalculatedVar("CalculatedShivs").WithMultiplier((CardModel card, Creature? _) => PileType.Exhaust.GetPile(card.Owner).Cards.Count((CardModel c) => c.Tags.Contains(CardTag.Shiv)))
	};
}
public sealed class BetterCardsRole_114_KnifeTrap():FoolPrototypeCard(RoleCatalog.Card("KnifeTrap")) {  }