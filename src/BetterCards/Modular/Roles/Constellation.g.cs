// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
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
internal async Task R_Constellation_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
Player target = cardPlay.Target.Player;
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await CreatureCmd.TriggerAnim(cardPlay.Target, "Cast", base.Owner.Character.CastAnimDelay);
await CardPileCmd.Draw(choiceContext, RoleVars("Constellation").Cards.BaseValue, target);
await PlayerCmd.GainEnergy(RoleVars("Constellation").Energy.IntValue, target);
await CreatureCmd.GainBlock(target.Creature, RoleVars("Constellation").Block, cardPlay);
}
private IEnumerable<DynamicVar> R_Constellation_Vars => new DynamicVar[3]
	{
		new CardsVar(1),
		new EnergyVar(1),
		new BlockVar(9m, ValueProp.Move)
	};
}
public sealed class BetterCardsRole_114_Constellation():FoolPrototypeCard(RoleCatalog.Card("Constellation")) { public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly; }