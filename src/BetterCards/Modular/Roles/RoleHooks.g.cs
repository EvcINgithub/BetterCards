#nullable enable annotations
#nullable disable warnings
using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx.Cards;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.TestSupport;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal) {
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.DrumOfBattle.0" or "EnergyWhenExhausted")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_DrumOfBattle_AfterCardExhausted(choiceContext,card,causedByEthereal);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Midnight.0" or "DiscountPerExhaustThisCombat")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Midnight_AfterCardExhausted(choiceContext,card,causedByEthereal);
}finally{ExecutingEffect=previous;}}
}
public override async Task OnEnqueuePlayVfx(Creature? target) {
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Hellraiser.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Hellraiser_OnEnqueuePlayVfx(target);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Inflame.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Inflame_OnEnqueuePlayVfx(target);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Pyre.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Pyre_OnEnqueuePlayVfx(target);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.FanOfKnives.0" or "ShivsHitAll")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_FanOfKnives_OnEnqueuePlayVfx(target);
}finally{ExecutingEffect=previous;}}
}
public override async Task AfterAutoPostPlayPhaseEntered(PlayerChoiceContext choiceContext, Player player) {
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.HowlFromBeyond.0" or "PlayExhaustAtTurnEnd")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_HowlFromBeyond_AfterAutoPostPlayPhaseEntered(choiceContext,player);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.IAmInvincible.0" or "PlayDrawTopAtTurnEnd")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_IAmInvincible_AfterAutoPostPlayPhaseEntered(choiceContext,player);
}finally{ExecutingEffect=previous;}}
}
public override async Task AfterCardEnteredCombat(CardModel card) {
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Midnight.0" or "DiscountPerExhaustThisCombat")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Midnight_AfterCardEnteredCombat(card);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Stomp.0" or "DiscountPerAttackThisTurn")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Stomp_AfterCardEnteredCombat(card);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Pinpoint.0" or "DiscountPerSkillThisTurn")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Pinpoint_AfterCardEnteredCombat(card);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.BansheesCry.0" or "DiscountPerEtherealPlayed")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_BansheesCry_AfterCardEnteredCombat(card);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Flatten.0" or "FreeAfterOstyAttack")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Flatten_AfterCardEnteredCombat(card);
}finally{ExecutingEffect=previous;}}
}
protected void RoleAfterDowngraded() {
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Maul.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{R_Maul_AfterDowngraded();}finally{ExecutingEffect=previous;}}

foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Rampage.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
R_Rampage_AfterDowngraded();
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Thrash.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
R_Thrash_AfterDowngraded();
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.KinglyPunch.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
R_KinglyPunch_AfterDowngraded();
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.TheScythe.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
R_TheScythe_AfterDowngraded();
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Claw.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
R_Claw_AfterDowngraded();
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.GeneticAlgorithm.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
R_GeneticAlgorithm_AfterDowngraded();
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.SovereignBlade.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
R_SovereignBlade_AfterDowngraded();
}finally{ExecutingEffect=previous;}}
}
public override async Task BeforeCardPlayed(CardPlay cardPlay) {
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Stomp.0" or "DiscountPerAttackThisTurn")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Stomp_BeforeCardPlayed(cardPlay);
}finally{ExecutingEffect=previous;}}
}
public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Pinpoint.0" or "DiscountPerSkillThisTurn")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Pinpoint_AfterCardPlayed(choiceContext,cardPlay);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.BansheesCry.0" or "DiscountPerEtherealPlayed")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_BansheesCry_AfterCardPlayed(choiceContext,cardPlay);
}finally{ExecutingEffect=previous;}}
}
public override async Task AfterAutoPrePlayPhaseEnteredEarly(PlayerChoiceContext choiceContext, Player player) {
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Bombardment.0" or "PlayExhaustAtTurnStart")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Bombardment_AfterAutoPrePlayPhaseEnteredEarly(choiceContext,player);
}finally{ExecutingEffect=previous;}}
}
public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw) {
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.Void.0")){var previous=ExecutingEffect;ExecutingEffect=effect;try{await R_Void_AfterCardDrawn(choiceContext,card,fromHandDraw);}finally{ExecutingEffect=previous;}}

foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.KinglyKick.0" or "DiscountWhenDrawn")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_KinglyKick_AfterCardDrawn(choiceContext,card,fromHandDraw);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.KinglyPunch.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_KinglyPunch_AfterCardDrawn(choiceContext,card,fromHandDraw);
}finally{ExecutingEffect=previous;}}
}
public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.MakeItSo.0" or "ReturnAfterSkillCount")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_MakeItSo_AfterCardPlayedLate(choiceContext,cardPlay);
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.RightHandHand.0" or "ReturnAfterCostlyPlay")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_RightHandHand_AfterCardPlayedLate(choiceContext,cardPlay);
}finally{ExecutingEffect=previous;}}
}
protected CardLocation RoleGetResultLocationForCardPlay() {
var result=base.GetResultLocationForCardPlay();
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.ParticleWall.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
result=R_ParticleWall_GetResultLocationForCardPlay();
}finally{ExecutingEffect=previous;}}
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.ShiningStrike.0" or "ReturnToDrawTopAfterPlay")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
result=R_ShiningStrike_GetResultLocationForCardPlay();
}finally{ExecutingEffect=previous;}}
return result;
}
public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command) {
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Flatten.0" or "FreeAfterOstyAttack")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Flatten_AfterAttack(choiceContext,command);
}finally{ExecutingEffect=previous;}}
}
public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength) {
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.Melancholy.0" or "DiscountWhenCreatureDies")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_Melancholy_AfterDeath(choiceContext,creature,source,wasRemovalPrevented,deathAnimLength);
}finally{ExecutingEffect=previous;}}
}
public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator) {
if(card.Owner==Owner && card.Type==CardType.Status && ActiveEffects.Any(e=>e.Template=="Legacy099.RocketPunchCost"))EnergyCost.SetThisTurnOrUntilPlayed(0);
if(creator==Owner && card.Type==CardType.Status && ActiveEffects.Any(e=>e.Template=="History100.RocketPunchCost"))EnergyCost.SetUntilPlayed(0);
foreach(var effect in ActiveEffects.Where(e=>e.Template is "Role.RocketPunch.0" or "DiscountOnStatusGenerated")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_RocketPunch_AfterCardGeneratedForCombat(card,creator);
}finally{ExecutingEffect=previous;}}
}
protected override void AfterCloned() {
base.AfterCloned();
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.SovereignBlade.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
R_SovereignBlade_AfterCloned();
}finally{ExecutingEffect=previous;}}
}
protected override void AfterThisWasTransformedIntoInternal(CardModel _) {
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.SovereignBlade.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
R_SovereignBlade_AfterThisWasTransformedIntoInternal(_);
}finally{ExecutingEffect=previous;}}
}
public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy) {
foreach(var effect in ActiveEffects.Where(e=>e.Template=="Role.SovereignBlade.0")) {var previous=ExecutingEffect;ExecutingEffect=effect;try {
await R_SovereignBlade_AfterCardChangedPiles(card,oldPileType,clonedBy);
}finally{ExecutingEffect=previous;}}
}
protected override bool IsPlayable => (!ActiveEffects.Any(e=>e.Template is "Role.Clash.0" or "RequireOnlyAttacksInHand") || R_Clash_IsPlayable) && base.IsPlayable && (!IsMutable || Owner==null || ActiveEffects.Where(e=>e.Template=="Legacy099.PactsEnd").All(e=>PileType.Exhaust.GetPile(Owner).Cards.Count>=Value(e,"count"))) && (!ActiveEffects.Any(e=>e.Template is "Role.GrandFinale.0" or "RequireEmptyDrawPile") || R_GrandFinale_IsPlayable) && (!ActiveEffects.Any(e=>e.Template.StartsWith("Role.HighFive.")) || R_HighFive_IsPlayable);
}
