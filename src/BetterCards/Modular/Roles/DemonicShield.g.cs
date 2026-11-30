// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
internal async Task R_DemonicShield_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
VfxCmd.PlayOnCreatureCenter(base.Owner.Creature, "vfx/vfx_bloody_impact");
await CreatureCmd.Damage(choiceContext, base.Owner.Creature, RoleVars("DemonicShield").HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
}
internal async Task R_DemonicShield_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(cardPlay.Target, RoleVars("DemonicShield").CalculatedBlock.Calculate(cardPlay.Target), RoleVars("DemonicShield").CalculatedBlock.Props, cardPlay);
}
private IEnumerable<DynamicVar> R_DemonicShield_Vars => new DynamicVar[4]
	{
		new CalculationBaseVar(0m),
		new HpLossVar(1m),
		new CalculationExtraVar(1m),
		new CalculatedBlockVar(ValueProp.Move).WithMultiplier((CardModel card, Creature? _) => card.Owner.Creature.Block)
	};
}
public sealed class BetterCardsRole_114_DemonicShield():FoolPrototypeCard(RoleCatalog.Card("DemonicShield")) { public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly; }