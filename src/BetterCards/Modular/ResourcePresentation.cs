using System.Text.RegularExpressions;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BetterCards.Modular;

internal static class ResourcePresentation
{
    // Keep the plain wording in the searchable workshop; use the game's formatter on cards.
    private static readonly Regex EnergyNumber = new(@"\{(?<key>[A-Za-z0-9_]+):diff\(\)\}(?:点)?能量");
    private static readonly Regex StarNumber = new(@"\{(?<key>[A-Za-z0-9_]+):diff\(\)\}(?:点)?星能");
    internal static string CardText(FoolPrototypeCard card, string text)
    {
        text=StarNumber.Replace(text,match=>card.DynamicVars.ContainsKey(match.Groups["key"].Value)?"{"+match.Groups["key"].Value+":starIcons()}":match.Value);
        return EnergyNumber.Replace(text, match => {
            var key = match.Groups["key"].Value;
            if (!card.DynamicVars.TryGetValue(key, out var value)) return match.Value;
            // Native role actions already supply EnergyVar. Generic actions use aliases so
            // changing presentation cannot replace their gameplay variables or lose upgrades.
            var alias = key + "_energyIcon";
            if (value is EnergyVar || value is CalculatedVar) return "{" + key + ":energyIcons()}";
            return "{" + alias + ":energyIcons()}";
        });
    }

    internal static void AddArguments(FoolPrototypeCard card, LocString description)
    {
        // These aliases live only in the description, never in gameplay or saved variables.
        foreach (var (key, value) in card.DynamicVars) {
            if (value is EnergyVar || value is CalculatedVar) continue;
            var icon = new EnergyVar(key + "_energyIcon", 0) {
                BaseValue = value.BaseValue, PreviewValue = value.PreviewValue, EnchantedValue = value.EnchantedValue
            };
            if(value.WasJustUpgraded)icon.UpgradeValueBy(0);
            description.Add(icon);
        }
    }
}
