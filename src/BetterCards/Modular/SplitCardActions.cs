using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace BetterCards.Modular;

internal static class SplitCardActions
{
    internal const string SoulDraw = "SoulToDraw";
    internal const string SoulDiscard = "SoulToDiscard";
    internal const string SoulHand = "SoulToHand";

    internal static void Register(ModuleRegistry registry, EffectExecutor executor)
    {
        IndependentCardActions.Register(registry, executor);
        CardActionReview.Register(registry,executor);
        foreach (var (id, pile, destination) in new[] {
            (SoulDraw, PileType.Draw, "抽牌堆的随机位置"),
            (SoulDiscard, PileType.Discard, "弃牌堆"),
            (SoulHand, PileType.Hand, "手牌")
        }) {
            registry.Register(new(id, EffectTiming.OnPlay, new HashSet<EffectTarget> { EffectTarget.Self },
                [new("count", 0, 999)], (effect, level) => $"将{effect.Numbers["count"].At(level)}张灵魂加入你的{destination}。"));
            executor.Register(id, (effect, level, port, cancellation) => ((GameCombatPort)port)
                .GenerateSouls(pile, (int)effect.Numbers["count"].At(level), cancellation));
        }
    }

    // Only used when constructing shipped defaults. Imported decks and run snapshots keep their original actions.
    internal static CardConfiguration ForDefaults(CardConfiguration config) =>
        config with { Cards = config.Cards.Select(ForDefaults).ToList() };

    internal static ModularCardDefinition ForDefaults(ModularCardDefinition card) =>
        CardActionReview.ForDefaults(IndependentCardActions.ForDefaults(For01619(card)));

    internal static ModularCardDefinition For01619(ModularCardDefinition card) =>
        card.Replaces is "CARD.SEVERANCE" or "CARD.PREPARED" or "CARD.GRAVE_WARDEN" or "CARD.CAPTURE_SPIRIT"
            ? card with { Effects = card.Effects.SelectMany(Split).ToList() }
            : card;

    private static IEnumerable<EffectDefinition> Split(EffectDefinition effect)
    {
        EffectDefinition Counted(string template, LevelNumber count, string suffix = "") =>
            effect with { Template = template, InstanceId = effect.InstanceId + suffix, Numbers = new() { ["count"] = count } };

        return effect.Template switch {
            "Role.Severance.1" => [Counted(SoulDraw, new(1)), Counted(SoulDiscard, new(1), "Discard"), Counted(SoulHand, new(1), "Hand")],
            "Role.Prepared.0" => [Counted("Draw", effect.Numbers["Cards"]), Counted("History100.Discard", effect.Numbers["Cards"], "Discard")],
            "Role.CaptureSpirit.1" or "Role.GraveWarden.1" => [Counted(SoulDraw, effect.Numbers["Cards"])],
            _ => [effect]
        };
    }
}

internal sealed partial class GameCombatPort
{
    internal async Task GenerateSouls(PileType pile, int count, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (count == 0) return;
        var souls = RoleTokens.CreateSouls(card.Owner, count, State);
        var position = pile == PileType.Draw ? CardPilePosition.Random : CardPilePosition.Bottom;
        var added = await CardPileCmd.AddGeneratedCardsToCombat(souls, pile, card.Owner, position);
        if (pile != PileType.Hand) CardCmd.PreviewCardPileAdd(added);
    }
}
