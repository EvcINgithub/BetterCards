#nullable enable annotations
#nullable disable warnings
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext){
foreach(var effect in ActiveEffects.Where(e=>e.Template=="History105.Wither"))await CreatureCmd.Damage(choiceContext,Owner.Creature,Value(effect,"amount"),MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered|MegaCrit.Sts2.Core.ValueProps.ValueProp.Move,this,null);
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.BadLuck.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_BadLuck_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Beckon.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Beckon_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Burn.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Burn_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Debt.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Debt_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Decay.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Decay_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Doubt.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Doubt_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Infection.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Infection_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Regret.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Regret_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Shame.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Shame_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Toxic.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Toxic_OnTurnEndInHand(choiceContext);}finally{ExecutingEffect=previous;}}
}
public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType){
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Enthralled.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{if(!R_Enthralled_ShouldPlay(card,autoPlayType))return false;}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Normality.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{if(!R_Normality_ShouldPlay(card,autoPlayType))return false;}finally{ExecutingEffect=previous;}}
return true;}
public override async Task AfterCombatEnd(CombatRoom _){
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Guilty.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Guilty_AfterCombatEnd(_);}finally{ExecutingEffect=previous;}}
}
public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants){
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Regret.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Regret_BeforeSideTurnEnd(choiceContext,side,participants);}finally{ExecutingEffect=previous;}}
}
public override bool HasTurnEndInHandEffect => ActiveEffects.Any(e=>new[]{"History105.Wither","Role.BadLuck.0","Role.Beckon.0","Role.Burn.0","Role.Debt.0","Role.Decay.0","Role.Doubt.0","Role.Infection.0","Role.Regret.0","Role.Shame.0","Role.Toxic.0"}.Contains(e.Template));
}
