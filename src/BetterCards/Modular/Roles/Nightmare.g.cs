// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx.Cards;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.TestSupport;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Nightmare_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
IEnumerable<CardModel> cards = await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, 1), context: choiceContext, player: base.Owner, filter: null, source: this);
if (TestMode.IsOff && LocalContext.IsMe(base.Owner))
		{
			NSmokyVignetteVfx child = NSmokyVignetteVfx.Create(new Color(0.8f, 0.3f, 0.8f, 0.66f), new Color(0f, 0f, 4f, 0.33f));
			NGame.Instance.CurrentRunNode.GlobalUi.AddChildSafely(child);
			NGame.Instance.CurrentRunNode.GlobalUi.AddChildSafely(NNightmareHandsVfx.Create());
			await Cmd.CustomScaledWait(0.1f, 0.25f);
		}
await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
CardModel selectedCard = cards.FirstOrDefault();
if (selectedCard != null)
		{
			(await PowerCmd.Apply<NightmarePower>(choiceContext, base.Owner.Creature, 3m, base.Owner.Creature, this)).SetSelectedCard(selectedCard);
		}
}
}
public sealed class BetterCardsRole_114_Nightmare():FoolPrototypeCard(RoleCatalog.Card("Nightmare")) { public override bool CanBeGeneratedInCombat => false; }