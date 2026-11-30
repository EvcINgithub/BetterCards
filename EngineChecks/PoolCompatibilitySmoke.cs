using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;

static class PoolCompatibilitySmoke
{
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static IEnumerable<CardCreationResult> NativeReward(Player player,int cardCount,CardCreationOptions options)=>throw new NotImplementedException();
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static CardCreationResult NativeShop(Player player,IEnumerable<CardModel> options,IEnumerable<CardModel> blacklist,CardType type)=>throw new NotImplementedException();
    internal static async Task Run()
    {
        int checks=0;void Check(bool ok,string reason){if(!ok)throw new Exception("Pool compatibility: "+reason);checks++;}
        LocalContext.NetId=1;
        var standard=HistoricalProfiles.Read().Single(p=>p.Id=="builtin-history-114").Document.Configuration;
        var originalId=ModularRuntime.Profiles.SelectedId;
        var full=ModularRuntime.CreateProfile("牌池完整测试",standard);ModularRuntime.SelectProfile(full);
        Player MakePlayer(string role,bool multi=false,GameMode mode=GameMode.Standard,string seed="compat"){
            var type=typeof(CardModel).Assembly.GetType("MegaCrit.Sts2.Core.Models.Characters."+role)!;
            var player=Player.CreateForNewRun(ModelDb.GetById<CharacterModel>(ModelDb.GetId(type)),UnlockState.all,1);
            var players=new List<Player>{player};if(multi)players.Add(Player.CreateForNewRun(ModelDb.Character<Ironclad>(),UnlockState.all,2));
            var run=RunState.CreateForTest(players,gameMode:mode,seed:seed);RunManager.Instance.SetUpTest(run,new NetSingleplayerGameService());return player;
        }
        void Clear(){RunManager.Instance.CleanUp();ModularRuntime.End();}
        var player=MakePlayer("Silent");
        var reverse=new Harmony("BetterCards.PoolCompatibilityChecks");
        reverse.CreateReversePatcher(AccessTools.Method(typeof(CardFactory),nameof(CardFactory.CreateForReward),[typeof(Player),typeof(int),typeof(CardCreationOptions)]),new HarmonyMethod(AccessTools.Method(typeof(PoolCompatibilitySmoke),nameof(NativeReward)))).Patch();
        reverse.CreateReversePatcher(AccessTools.Method(typeof(CardFactory),nameof(CardFactory.CreateForMerchant),[typeof(Player),typeof(IEnumerable<CardModel>),typeof(IEnumerable<CardModel>),typeof(CardType)]),new HarmonyMethod(AccessTools.Method(typeof(PoolCompatibilitySmoke),nameof(NativeShop)))).Patch();
        foreach(var odds in new[]{CardRarityOddsType.RegularEncounter,CardRarityOddsType.Uniform,CardRarityOddsType.BlitzNeow}){
            var rng=player.PlayerRng.ToSerializable();var oddsState=player.PlayerOdds.ToSerializable();
            var settings=new CardCreationOptions([player.Character.CardPool],CardCreationSource.Other,odds);
            var expected=NativeReward(player,3,settings).Select(c=>(c.Card.Id,c.Card.CurrentUpgradeLevel)).ToArray();
            var afterRng=ConfigurationJson.Write(player.PlayerRng.ToSerializable());var afterOdds=ConfigurationJson.Write(player.PlayerOdds.ToSerializable());
            player.PlayerRng.LoadFromSerializable(rng);player.PlayerOdds.LoadFromSerializable(oddsState);
            var actual=CardFactory.CreateForReward(player,3,settings).Select(c=>(c.Card.Id,c.Card.CurrentUpgradeLevel)).ToArray();
            Check(expected.SequenceEqual(actual)&&afterRng==ConfigurationJson.Write(player.PlayerRng.ToSerializable())&&afterOdds==ConfigurationJson.Write(player.PlayerOdds.ToSerializable()),"Complete reward output/RNG matches native "+odds);
        }
        foreach(var type in new[]{CardType.Attack,CardType.Skill,CardType.Power}){
            var rng=player.PlayerRng.ToSerializable();var pool=player.Character.CardPool.GetUnlockedCards(player.UnlockState,player.RunState.CardMultiplayerConstraint).ToArray();
            var expected=NativeShop(player,pool,[],type).Card;var after=ConfigurationJson.Write(player.PlayerRng.ToSerializable());
            player.PlayerRng.LoadFromSerializable(rng);var actual=CardFactory.CreateForMerchant(player,pool,[],type).Card;
            Check(expected.Id==actual.Id&&expected.CurrentUpgradeLevel==actual.CurrentUpgradeLevel&&after==ConfigurationJson.Write(player.PlayerRng.ToSerializable()),"Complete merchant output/RNG matches native "+type);
        }
        var goodShop=MerchantInventory.CreateForNormalMerchant(player);
        Check(goodShop.CardEntries.Count()==7&&goodShop.CardEntries.All(e=>!PoolCompatibility.IsFiller(e.CreationResult!.Card)),"Complete shop unchanged");
        var fullRewards=CardFactory.CreateForReward(player,10,new([player.Character.CardPool],CardCreationSource.Other,CardRarityOddsType.BlitzNeow)).ToArray();
        Check(fullRewards.Length==10&&fullRewards.All(c=>!PoolCompatibility.IsFiller(c.Card)),"Complete draft needs no fillers");
        Check(PoolCompatibility.Report(standard).Contains("检查通过"),"Complete profile report");Clear();

        var sparse=standard with {Cards=standard.Cards.Select(c=>c with{RewardEligible=false,Effects=[]}).ToList()};
        var only=CustomCards.New("Silent") with{Name="唯一奖励牌",CardType="Attack",Rarity="Common",RewardEligible=true};sparse.Cards.Add(only);
        var sparseId=ModularRuntime.CreateProfile("极小牌池测试",sparse);ModularRuntime.SelectProfile(sparseId);
        var configBefore=ConfigurationJson.Write(ModularRuntime.Draft);
        Check(PoolCompatibility.Report(sparse).Contains("极速开局缺 9"),"Sparse report before starting run");
        var savedFillers=new List<MegaCrit.Sts2.Core.Saves.Runs.SerializableCard>();
        foreach(var multi in new[]{false,true})foreach(var role in PoolCompatibility.Pools.Where(p=>p!="Colorless")){
            player=MakePlayer(role,multi);
            var shop=MerchantInventory.CreateForNormalMerchant(player);var shopCards=shop.CardEntries.Select(e=>e.CreationResult!.Card).ToArray();
            Check(shopCards.Length==7&&shopCards.Select(c=>c.Id).Distinct().Count()==7,"Sparse unique shop "+role+multi);
            Check(shop.CharacterCardEntries.Select(e=>e.CreationResult!.Card.Type).SequenceEqual(new[]{CardType.Attack,CardType.Attack,CardType.Skill,CardType.Skill,CardType.Power}),"Shop type requirements "+role+multi);
            Check(shop.ColorlessCardEntries.Select(e=>e.CreationResult!.Card.Rarity).SequenceEqual(new[]{CardRarity.Uncommon,CardRarity.Rare}),"Colorless rarity requirements");
            var normal=player.Character.CardPool.GetUnlockedCards(player.UnlockState,player.RunState.CardMultiplayerConstraint).ToArray();
            Check(normal.All(c=>!PoolCompatibility.IsFiller(c)),"Filler leaked into ordinary pool");
            var rewards=CardFactory.CreateForReward(player,3,CardCreationOptions.ForRoom(player,MegaCrit.Sts2.Core.Rooms.RoomType.Monster)).ToArray();
            Check(rewards.Length==(role=="Silent"?1:0)&&rewards.All(c=>!PoolCompatibility.IsFiller(c.Card)),"Combat rewards never padded");
            var rewardSet=new RewardsSet(player).WithCustomRewards([new CardReward(CardCreationOptions.ForRoom(player,MegaCrit.Sts2.Core.Rooms.RoomType.Monster),3,player)]);
            await rewardSet.GenerateWithoutOffering();Check(rewardSet.Rewards.Count==(role=="Silent"?1:0),"Empty card reward removed from reward screen");
            savedFillers.Add(shopCards.First(PoolCompatibility.IsFiller).ToSerializable());Clear();
            player=MakePlayer(role,multi,GameMode.Blitz);
            var options=new CardCreationOptions([player.Character.CardPool],CardCreationSource.Other,CardRarityOddsType.BlitzNeow).WithFlags(CardCreationFlags.NoUpgrades);
            var draft=CardFactory.CreateForReward(player,10,options).ToArray();
            Check(draft.Length==10&&draft.Select(c=>c.Card.Id).Distinct().Count()==10,"Blitz ten distinct options "+role+multi);
            Check(draft.Count(c=>!PoolCompatibility.IsFiller(c.Card))==(role=="Silent"?1:0),"All real candidates precede fillers");
            foreach(var rarity in PoolCompatibility.Rarities){
                var rarityOptions=CardCreationOptions.ForNonCombatWithUniformOdds([player.Character.CardPool],c=>c.Rarity==rarity);
                var choices=CardFactory.CreateForReward(player,3,rarityOptions).ToArray();
                Check(choices.Length==(role=="Silent"&&rarity==CardRarity.Common?1:0)&&choices.All(c=>c.Card.Rarity==rarity&&!PoolCompatibility.IsFiller(c.Card)),"Other Blitz rewards offer real cards only "+rarity);
            }
            Clear();
        }
        Check(ConfigurationJson.Write(ModularRuntime.Draft)==configBefore&&!ModularRuntime.Cards.Any(PoolCompatibility.IsFiller),"Runtime repair never mutates profile or editor roster");
        var multiSource=standard.Cards.First(c=>c.Replaces!=null&&ModelDb.GetByIdOrNull<CardModel>(ModelId.Deserialize(c.Replaces))?.MultiplayerConstraint==CardMultiplayerConstraint.MultiplayerOnly).Replaces;
        var constrained=sparse with{Cards=sparse.Cards.Select(c=>c.Id==only.Id?c with{SourceCard=multiSource}:c).ToList()};
        var constrainedId=ModularRuntime.CreateProfile("联机过滤测试",constrained);ModularRuntime.SelectProfile(constrainedId);
        foreach(var multi in new[]{false,true}){
            player=MakePlayer("Silent",multi);
            var stock=MerchantInventory.CreateForNormalMerchant(player).CardEntries.Select(e=>e.CreationResult!.Card).ToArray();
            Check(stock.Count(c=>!PoolCompatibility.IsFiller(c))==(multi?1:0),"Multiplayer-only card filtered before filling solo shop");Clear();
        }
        ModularRuntime.SelectProfile(full);ModularRuntime.DeleteProfile(constrainedId);
        ModularRuntime.SelectProfile(full); // Rebuild all model identities as on a fresh profile/load.
        foreach(var saved in savedFillers){
            var restored=CardModel.FromSerializable(saved);Check(PoolCompatibility.IsFiller(restored)&&restored.Keywords.Contains(CardKeyword.Exhaust)&&restored.Keywords.Contains(CardKeyword.Ethereal)&&!restored.Keywords.Contains(CardKeyword.Unplayable)&&((FoolPrototypeCard)restored).Definition.Effects.Single().Template=="Draw","Acquired filler save roundtrip");
            var writer=new PacketWriter();writer.WriteFullModelId(restored.Id);var reader=new PacketReader();reader.Reset(writer.Buffer);
            Check(reader.ReadFullModelId()==restored.Id,"Filler stable network identity");
        }

        // The ancient upgrade requires a real starter in the deck, not a placeholder definition.
        foreach(var pair in new[]{("Ironclad","BASH","BREAK"),("Silent","NEUTRALIZE","SUPPRESS"),("Regent","FALLING_STAR","METEOR_SHOWER"),("Necrobinder","UNLEASH","PROTECTOR"),("Defect","DUALCAST","QUADCAST"),("Fool","FOOLISH_SHOT","DIVINE_SHOT")}){
            ModularRuntime.SelectProfile(full);player=MakePlayer(pair.Item1);
            var native=ModelDb.GetById<CardModel>(ModelId.Deserialize("CARD."+pair.Item2));
            var card=player.RunState.CreateCard(ModularRuntime.Replace(native),player);player.Deck.AddInternal(card,silent:true);
            var tooth=(ArchaicTooth)ModelDb.Relic<ArchaicTooth>().ToMutable();Check(tooth.SetupForPlayer(player),"Modular starter detected "+pair.Item2);
            Check(tooth.AncientCard!.Id==ModularRuntime.Replace(ModelDb.GetById<CardModel>(ModelId.Deserialize("CARD."+pair.Item3))).Id,"Correct ancient target "+pair.Item3);Clear();
            foreach(var deleted in new[]{pair.Item2,pair.Item3}){
                var without=standard with{Cards=standard.Cards.Where(c=>c.Replaces!="CARD."+deleted).ToList()};
                var id=ModularRuntime.CreateProfile("删除测试"+deleted,without);ModularRuntime.SelectProfile(id);player=MakePlayer(pair.Item1);
                if(deleted==pair.Item3)player.Deck.AddInternal(player.RunState.CreateCard(ModularRuntime.Replace(native),player),silent:true);
                Check(!((ArchaicTooth)ModelDb.Relic<ArchaicTooth>().ToMutable()).SetupForPlayer(player),"Missing source/target safely suppresses ancient offer "+deleted);
                Check(!player.Character.StartingDeck.Any(PoolCompatibility.IsFiller),"No artificial starter inserted");Clear();ModularRuntime.SelectProfile(full);ModularRuntime.DeleteProfile(id);
            }
        }
        ModularRuntime.SelectProfile(originalId);ModularRuntime.DeleteProfile(full);ModularRuntime.DeleteProfile(sparseId);
        GD.Print($"PASS: {checks} pool compatibility checks (shops, solo/multiplayer constraints, blitz, rewards, serialization, ancient starters).");
    }
}
