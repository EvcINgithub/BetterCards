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
internal async Task R_ShiningStrike_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await ShiningStrikeHit(choiceContext,cardPlay);
await PlayerCmd.GainStars(RoleVars("ShiningStrike").Stars.BaseValue, base.Owner);
}
internal async Task ShiningStrikeHit(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("ShiningStrike").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_starry_impact")
			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_ShiningStrike_Vars => new DynamicVar[2]
	{
		new DamageVar(8m, ValueProp.Move),
		new StarsVar(2)
	};
protected CardLocation R_ShiningStrike_GetResultLocationForCardPlay()
	{
		CardLocation resultLocationForCardPlay = base.GetResultLocationForCardPlay();
		if (resultLocationForCardPlay.pileType == PileType.Discard)
		{
			resultLocationForCardPlay.pileType = PileType.Draw;
			resultLocationForCardPlay.position = CardPilePosition.Top;
		}
		return resultLocationForCardPlay;
	}
}
public sealed class BetterCardsRole_114_ShiningStrike():FoolPrototypeCard(RoleCatalog.Card("ShiningStrike")) {  }