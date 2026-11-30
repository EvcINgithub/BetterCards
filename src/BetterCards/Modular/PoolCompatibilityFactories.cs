using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Rewards;

namespace BetterCards.Modular;

internal static class CompatibleCardFactory
{
    private static readonly Func<CardRarity,Func<CardRarity,bool>,CardRarity> NextRarity=AccessTools.MethodDelegate<Func<CardRarity,Func<CardRarity,bool>,CardRarity>>(AccessTools.Method(typeof(CardFactory),"GetNextAllowedRarity"));
    private static readonly Func<Player,CardCreationOptions,HashSet<CardRarity>,CardRarity> RollRarity=AccessTools.MethodDelegate<Func<Player,CardCreationOptions,HashSet<CardRarity>,CardRarity>>(AccessTools.Method(typeof(CardFactory),"RollForRarity"));
    private static readonly Action<Player,CardModel,decimal,Rng> RollUpgrade=AccessTools.MethodDelegate<Action<Player,CardModel,decimal,Rng>>(AccessTools.Method(typeof(CardFactory),"RollForUpgrade",[typeof(Player),typeof(CardModel),typeof(decimal),typeof(Rng)]));

    internal static CardCreationResult Merchant(Player player,IEnumerable<CardModel> options,IEnumerable<CardModel> blacklist,CardType? type,CardRarity? rarity)
    {
        var excluded=blacklist.ToArray();
        var candidates=Hook.ModifyMerchantCardPool(player.RunState,player,options).Where(c=>c.Rarity!=CardRarity.Basic&&c.IsAllowedInRun(player.RunState)).Except(excluded).ToArray();
        var rolled=rarity??player.PlayerOdds.CardRarity.RollWithoutChangingFutureOdds(CardRarityOddsType.Shop,player.PlayerRng.Shops);
        var desired=Hook.ModifyMerchantCardRarity(player.RunState,player,rolled);
        var selected=type.HasValue?NextRarity(desired,r=>candidates.Any(c=>c.Rarity==r&&c.Type==type)):desired;
        var choices=candidates.Where(c=>c.Rarity==selected&&(!type.HasValue||c.Type==type)).ToArray();
        if(choices.Length==0){
            var pool=type.HasValue?PoolCompatibility.PoolName(player.Character.CardPool):"Colorless";
            var fallback=PoolCompatibility.Rarities.Contains(desired)?desired:CardRarity.Common;
            choices=PoolCompatibility.Fillers(pool,excluded,c=>c.Rarity==fallback&&(!type.HasValue||c.Type==type)).Take(1).ToArray();
        }
        var canonical=player.PlayerRng.Shops.NextItem(choices)??throw new InvalidDataException("商店候选无法补全。");
        var card=player.RunState.CreateCard(canonical,player);RollUpgrade(player,card,-999999999m,player.PlayerRng.Shops);
        return new(card);
    }

    internal static IEnumerable<CardCreationResult> Reward(Player player,int count,CardCreationOptions original)
    {
        var blacklist=new List<CardModel>();var results=new List<CardCreationResult>();
        for(int i=0;i<count;i++){
            var options=Hook.ModifyCardRewardCreationOptions(player.RunState,player,original);
            bool uniform=options.RarityOdds==CardRarityOddsType.Uniform;
            bool Eligible(CardModel card)=>card.IsAllowedInRun(player.RunState)&&(uniform?card.Rarity is not (CardRarity.Basic or CardRarity.Ancient):PoolCompatibility.RewardRarity(card));
            var choices=options.GetPossibleCards(player).Except(blacklist).Where(Eligible).ToArray();
            if(choices.Length==0 && original.RarityOdds==CardRarityOddsType.BlitzNeow && original.Source!=CardCreationSource.Encounter && !original.Flags.HasFlag(CardCreationFlags.IsFromCombat)){
                choices=options.CardPools.SelectMany(p=>PoolCompatibility.Fillers(PoolCompatibility.PoolName(p),blacklist,
                    c=>Eligible(c)&&(options.CardPoolFilter==null||options.CardPoolFilter(c)))).ToArray();
            }
            // No fabricated combat rewards. Small pools simply offer fewer real choices.
            if(choices.Length==0)break;
            var rarity=uniform?(CardRarity?)null:RollRarity(player,options,choices.Select(c=>c.Rarity).ToHashSet());
            var canonical=(options.RngOverride??player.PlayerRng.Rewards).NextItem(choices.Where(c=>rarity==null||c.Rarity==rarity));
            if(canonical==null)break;
            var card=player.RunState.CreateCard(canonical,player);blacklist.Add(card.CanonicalInstance);results.Add(new(card));
            if(!original.Flags.HasFlag(CardCreationFlags.NoUpgradeRoll))RollUpgrade(player,card,0m,original.RngOverride??player.PlayerRng.Rewards);
        }
        if(results.Count>0&&!original.Flags.HasFlag(CardCreationFlags.NoModifyHooks)&&Hook.TryModifyCardRewardOptions(player.RunState,player,results,original,out var modifiers))
            TaskHelper.RunSafely(Hook.AfterModifyingCardRewardOptions(player.RunState,modifiers));
        return results;
    }
}
[HarmonyPatch(typeof(CardFactory),nameof(CardFactory.CreateForMerchant),[typeof(Player),typeof(IEnumerable<CardModel>),typeof(IEnumerable<CardModel>),typeof(CardType)])]
internal static class CompatibleMerchantTypePatch
{
    [HarmonyPrefix]private static bool Prefix(Player player,IEnumerable<CardModel> options,IEnumerable<CardModel> blacklist,CardType type,ref CardCreationResult __result)
    {if(!ModularRuntime.Ready)return true;__result=CompatibleCardFactory.Merchant(player,options,blacklist,type,null);return false;}
}
[HarmonyPatch(typeof(CardFactory),nameof(CardFactory.CreateForMerchant),[typeof(Player),typeof(IEnumerable<CardModel>),typeof(IEnumerable<CardModel>),typeof(CardRarity)])]
internal static class CompatibleMerchantRarityPatch
{
    [HarmonyPrefix]private static bool Prefix(Player player,IEnumerable<CardModel> options,IEnumerable<CardModel> blacklist,CardRarity rarity,ref CardCreationResult __result)
    {if(!ModularRuntime.Ready)return true;__result=CompatibleCardFactory.Merchant(player,options,blacklist,null,rarity);return false;}
}
[HarmonyPatch(typeof(CardFactory),nameof(CardFactory.CreateForReward),[typeof(Player),typeof(int),typeof(CardCreationOptions)])]
internal static class CompatibleRewardPatch
{
    [HarmonyPrefix]private static bool Prefix(Player player,int cardCount,CardCreationOptions options,ref IEnumerable<CardCreationResult> __result)
    {if(!ModularRuntime.Ready)return true;__result=CompatibleCardFactory.Reward(player,cardCount,options);return false;}
}
[HarmonyPatch(typeof(RewardsSet),nameof(RewardsSet.GenerateWithoutOffering))]
internal static class EmptyCardRewardCompatibilityPatch
{
    [HarmonyPostfix]private static void Postfix(RewardsSet __instance,ref Task __result)
    {if(ModularRuntime.Ready)__result=Finish(__result,__instance);}
    private static async Task Finish(Task generation,RewardsSet rewards)
    {
        await generation;
        rewards.Rewards.RemoveAll(r=>r is CardReward cardReward&&!cardReward.Cards.Any());
    }
}
