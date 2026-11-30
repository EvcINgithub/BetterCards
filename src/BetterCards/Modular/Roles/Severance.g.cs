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
internal async Task R_Severance_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Severance").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
}
internal async Task R_Severance_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
List<CardModel> souls = RoleTokens.CreateSouls(base.Owner, 3, base.CombatState).ToList();
CardPileAddResult drawResult = await CardPileCmd.AddGeneratedCardToCombat(souls[0], PileType.Draw, base.Owner, CardPilePosition.Random);
CardPileAddResult discardResult = await CardPileCmd.AddGeneratedCardToCombat(souls[1], PileType.Discard, base.Owner);
await CardPileCmd.AddGeneratedCardToCombat(souls[2], PileType.Hand, base.Owner);
CardCmd.PreviewCardPileAdd(new CardPileAddResult[2] { drawResult, discardResult });
}
private IEnumerable<DynamicVar> R_Severance_Vars => new DynamicVar[]{new DamageVar(13m, ValueProp.Move)};
}
public sealed class BetterCardsRole_114_Severance():FoolPrototypeCard(RoleCatalog.Card("Severance")) {  }