// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_Judgement_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
if (cardPlay.Target.IsAlive && cardPlay.Target.CurrentHp <= RoleVars("Judgement")["Threshold"].IntValue)

		{

			NDebugAudioManager.Instance?.Play("heavy_attack.mp3");

			cardPlay.Target.GetVfxContainer()?.AddChildSafely(NBigSlashVfx.Create(cardPlay.Target));

			cardPlay.Target.GetVfxContainer()?.AddChildSafely(NBigSlashImpactVfx.Create(cardPlay.Target));

			await CreatureCmd.SetCurrentHp(cardPlay.Target, 0m);

		}
}
public const string R_Judgement_ThresholdKey = "Threshold";
private IEnumerable<DynamicVar> R_Judgement_Vars => new DynamicVar[]{new IntVar("Threshold", 30m)};
}
public sealed class BetterCardsRole_114_Judgement():FoolPrototypeCard(RoleCatalog.Card("Judgement")) {  }