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
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_CaptureSpirit_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await CreatureCmd.Damage(choiceContext, cardPlay.Target, RoleVars("CaptureSpirit").Damage, this, cardPlay);
}
internal async Task R_CaptureSpirit_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<CardModel> cards = RoleTokens.CreateSouls(base.Owner, RoleVars("CaptureSpirit").Cards.IntValue, base.CombatState).ToList();
CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Draw, base.Owner, CardPilePosition.Random));
}
private IEnumerable<DynamicVar> R_CaptureSpirit_Vars => new DynamicVar[2]
	{
		new DamageVar(3m, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move),
		new CardsVar(3)
	};
}
public sealed class BetterCardsRole_114_CaptureSpirit():FoolPrototypeCard(RoleCatalog.Card("CaptureSpirit")) {  }