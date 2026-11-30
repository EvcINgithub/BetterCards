// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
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
internal async Task R_Clash_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await DamageCmd.Attack(RoleVars("Clash").Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)

			.WithHitFx("vfx/vfx_attack_slash")

			.Execute(choiceContext);
}
private IEnumerable<DynamicVar> R_Clash_Vars => new DynamicVar[]{new DamageVar(14m, ValueProp.Move)};
protected bool R_Clash_IsPlayable => CardPile.GetCards(base.Owner, PileType.Hand).All((CardModel c) => c.Type == CardType.Attack);
}
public sealed class BetterCardsRole_114_Clash():FoolPrototypeCard(RoleCatalog.Card("Clash")) {  }