using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BetterCards.Modular;

public abstract partial class FoolPrototypeCard
{
    // The native hand holder handles playability, turn phase, red priority and enchantments.
    private bool CanEvaluateGlow => IsMutable && Owner?.PlayerCombatState != null && CombatState != null;
    protected override bool ShouldGlowGoldInternal => CanEvaluateGlow && ActiveEffects.Any(ModuleGlowsGold);
    protected override bool ShouldGlowRedInternal => CanEvaluateGlow && ActiveEffects.Any(ModuleGlowsRed);

    private bool ModuleGlowsGold(EffectDefinition effect) => effect.Template switch
    {
        "DamageImpaledGainEnergy" or "DamageImpaledDraw" or "ImpaledDamageWeakVulnerable" =>
            CombatState!.HittableEnemies.Any(ArrowCmd.CreatureIsImpaledByArrow),
        "DislodgeAndTopDiscard" or "DislodgeAndDraw" or "DislodgeAndVulnerable" or "DislodgeAllOwnedArrows" =>
            CombatState!.HittableEnemies.Any(enemy => ArrowCmd.CreatureIsImpaledByPlayersArrow(enemy, Owner)),
        "EnergyOnArrowDislodged" => CombatState!.HittableEnemies.Any(enemy =>
            enemy.GetPowerInstances<ImpaledPower>().FirstOrDefault(power => power.Applier == Owner.Creature)?.HitCounter == 1),
        "BlockAgainIfArrowAvailable" or "RetrieveShootIfArrowAvailable" => ArrowCmd.PlayerHasAnyArrows(Owner),
        "ReduceCostAfterWahOrKi" => MelodyCmd.PlayedWahThisTurn(Owner) || MelodyCmd.PlayedKiThisTurn(Owner),
        "RetainHandAfterWahOrCho" => MelodyCmd.PlayedWahThisTurn(Owner) || MelodyCmd.PlayedChoThisTurn(Owner),
        "DamageAgainAfterChoOrKi" => MelodyCmd.PlayedChoThisTurn(Owner) || MelodyCmd.PlayedKiThisTurn(Owner),
        "ReduceCostPerMelody" => MelodyCmd.MelodiesThisTurn(Owner) > 0,
        "Role.BubbleBubble.0" => CombatState!.HittableEnemies.Any(enemy => enemy.HasPower<PoisonPower>()),
        "Role.Dismantle.0" => CombatState!.HittableEnemies.Any(enemy => enemy.HasPower<VulnerablePower>()),
        "Role.GoForTheEyes.1" => CombatState!.HittableEnemies.Any(enemy => enemy.Monster?.IntendsToAttack == true),
        "Role.Clash.0" or "RequireOnlyAttacksInHand" => R_Clash_IsPlayable,
        "Role.GrandFinale.0" or "RequireEmptyDrawPile" => R_GrandFinale_IsPlayable,
        "Role.DeathsDoor.0" => R_DeathsDoor_WasDoomAppliedThisTurn,
        "Role.EvilEye.0" or "Role.ForgottenRitual.0" => R_EvilEye_WasCardExhaustedThisTurn,
        "Role.Fetch.0" => !R_Fetch_HasBeenPlayedThisTurn,
        "Role.Flatten.0" or "FreeAfterOstyAttack" => R_Flatten_HasOstyAttackedThisTurn,
        "Role.Ftl.1" => FtlCanDraw(effect),
        "Role.HeavenlyDrill.0" => Owner.PlayerCombatState!.Energy >= (int)Value(effect,"Energy"),
        "Role.Impatience.0" => PileType.Hand.GetPile(Owner).Cards.All(c => c.Type != CardType.Attack),
        "Role.PactsEnd.0" => PileType.Exhaust.GetPile(Owner).Cards.Count >= (int)Value(effect,"Cards"),
        "Legacy099.PactsEnd" => PileType.Exhaust.GetPile(Owner).Cards.Count >= Value(effect,"count"),
        "Role.Restlessness.0" => R_Restlessness_IsOnlyCardInHand,
        "Role.Spite.0" or "History100.Spite" or "Legacy099.DrawAfterHpLoss" => R_Spite_LostHpThisTurn(Owner.Creature),
        _ => false
    };

    private bool ModuleGlowsRed(EffectDefinition effect) => effect.Template switch
    {
        "Role.Enthralled.0" => true,
        "Role.Normality.0" => R_Normality_CardsPlayedThisTurn >= Value(effect,"CalculationBase"),
        "Role.BoneShards.0" or "Role.Fetch.0" or "Role.Flatten.0" or "Role.HighFive.0" or
        "Role.Poke.0" or "Role.Protector.0" or "Role.Rattle.0" or "Role.RightHandHand.0" or
        "Role.Sacrifice.0" or "Legacy099.Sacrifice" or "Role.SicEm.0" or "Role.Snap.0" or
        "Role.Squeeze.0" or "Role.SweepingGaze.0" or "Role.Unleash.0" => Owner.IsOstyMissing,
        _ => effect.Timing == EffectTiming.OnPlay && effect.Template.StartsWith("Shoot",StringComparison.Ordinal)
             && !ArrowCmd.PlayerHasAnyArrows(Owner)
    };
}
