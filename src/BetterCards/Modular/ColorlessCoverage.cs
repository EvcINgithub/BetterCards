using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
namespace BetterCards.Modular;
internal static class ColorlessCoverage {
 internal static IEnumerable<string> GenerateAllCardsFor099(this ColorlessCardPool pool)=>((IEnumerable<CardModel>)AccessTools.Method(typeof(ColorlessCardPool),"GenerateAllCards").Invoke(pool,null)!).Select(c=>c.Id.ToString());
}
