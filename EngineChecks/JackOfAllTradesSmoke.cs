using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;

internal static class JackOfAllTradesSmoke
{
    internal static async Task Run()
    {
        var previous = ModularRuntime.Profiles.SelectedId;
        try
        {
            ModularRuntime.SelectProfile("builtin-history-114");
            var baseline = ModularRuntime.Draft;
            var jack = baseline.Cards.Single(c => c.Replaces == "CARD.JACK_OF_ALL_TRADES");
            var custom = CustomCards.New("Colorless") with { RewardEligible = true };
            var other = CustomCards.New("Colorless") with { RewardEligible = true };
            foreach (var count in new[] { 2, 1, 0 })
            {
                var eligible = new[] { custom, other }.Take(count).ToArray();
                var config = baseline with { Cards = [
                    .. baseline.Cards.Select(c => c.RewardPool == "Colorless" ? c with { RewardEligible = c.Id == jack.Id } : c),
                    .. eligible
                ] };
                var profile = ModularRuntime.CreateProfile("花样百出检查", config);
                try
                {
                    ModularRuntime.SelectProfile(profile);
                    using var battle = new RoleMechanismSmoke.Battle("jack-of-all-trades", "Ironclad");
                    foreach (var upgraded in new[] { false, true })
                    {
                        battle.Reset();
                        var card = battle.Add("JackOfAllTrades", PileType.Play);
                        if (upgraded) card.UpgradeInternal(true);
                        await battle.Play(card);
                        var hand = PileType.Hand.GetPile(battle.Player).Cards;
                        var ids = hand.Select(c => c.Id.ToString()).ToHashSet();
                        var expected = Math.Min(count, upgraded ? 2 : 1);
                        if (hand.Count != expected || ids.Count != expected || ids.Except(eligible.Select(c => c.Id)).Any())
                            throw new Exception($"Eligible={count}, upgraded={upgraded}: expected {expected} distinct eligible cards, got [{string.Join(", ", ids)}]");
                    }
                }
                finally
                {
                    ModularRuntime.SelectProfile("builtin-history-114");
                    ModularRuntime.DeleteProfile(profile);
                }
            }
        }
        finally
        {
            ModularRuntime.SelectProfile(previous);
        }
        GD.Print("PASS: Jack of All Trades base and upgraded, with two, one and zero eligible modular colorless cards.");
    }
}
