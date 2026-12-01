using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace BetterCards.Modular;

internal static class SadnessToken
{
    private const string DefaultId = "CARD.BETTER_CARDS_FOOL_113_SADNESS";
    private static string _id = DefaultId;

    internal static void Select(CardConfiguration config)
    {
        var chosen = config.Cards.SingleOrDefault(c => c.Tags.Contains("Sadness"));
        _id = chosen?.Id ?? DefaultId;
    }

    private static CardModel Model => ModelDb.GetById<CardModel>(ModelId.Deserialize(_id));
    internal static bool Is(CardModel card) => card is FoolPrototypeCard modular && modular.DefinitionId == _id;
    internal static CardModel? Match(object? value) => value is CardModel card && Is(card) ? card : null;
    internal static CardModel Create(ICombatState state, Player owner) => state.CreateCard(Model, owner);
    internal static IHoverTip Tip(bool upgrade = false) => HoverTipFactory.FromCard(Model, upgrade);
}
