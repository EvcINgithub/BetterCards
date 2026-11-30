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
internal async Task R_GraveWarden_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("GraveWarden").Block, cardPlay);
}
internal async Task R_GraveWarden_Play1(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(RoleTokens.CreateSouls(base.Owner, RoleVars("GraveWarden").Cards.IntValue, base.CombatState), PileType.Draw, base.Owner, CardPilePosition.Random));
}
private IEnumerable<DynamicVar> R_GraveWarden_Vars => new DynamicVar[2]
	{
		new BlockVar(8m, ValueProp.Move),
		new CardsVar(1)
	};
}
public sealed class BetterCardsRole_114_GraveWarden():FoolPrototypeCard(RoleCatalog.Card("GraveWarden")) {  }