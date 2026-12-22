using System.Reflection;
using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Managers;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace BetterCards.Modular;

internal static partial class ModularRuntime
{
    internal static readonly Type[] CardTypes=typeof(FoolPrototypeCard).Assembly.GetTypes().Where(t=>!t.IsAbstract && t!=typeof(BetterCardsDynamicCard) && t.IsSubclassOf(typeof(FoolPrototypeCard))).OrderBy(t=>t.Name,StringComparer.Ordinal).ToArray();
    private static HashSet<string> _coveredOriginals=[];
    private static Dictionary<string,ModularCardDefinition>? _definitions;
    private static CardConfiguration? _defaults;
    private static CardConfiguration? _legacyDefaults;
    private static CardConfiguration? _allDefaults;
    private static CardConfiguration? _colorlessDefaults;
    internal static CardConfiguration ColorlessDefaults=>ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(_colorlessDefaults!));
    internal static CardConfiguration AllDefaults=>ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(_allDefaults!));
    internal static CardConfiguration DefaultsFor(string version,string? scope=null)
    {
        CardConfiguration source=scope switch {
            "AllCards"=>_allDefaults! with {Scope=scope,Cards=[.._allDefaults.Cards,.._colorlessDefaults!.Cards,.._specialDefaults!.Cards]},
            "AllCharactersWithColorless"=>_allDefaults! with {Scope=scope,Cards=[.._allDefaults.Cards,.._colorlessDefaults!.Cards]},
            "AllCharacters"=>_allDefaults!,
            _ when version=="0.113"=>_legacyDefaults!,
            _ when version is "0.114" or "0.115"=>_defaults!,
            _=>throw new InvalidDataException("未知规则版本")
        };
        if(version=="0.115")source=Version115.Apply(source);
        return ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(source));
    }
    private static CardConfiguration? _specialDefaults;
    internal static CardConfiguration SpecialDefaults=>_specialDefaults!;
    private static CardConfiguration? _draft;
    internal static RunConfiguration? Active {get;private set;}
    internal static bool Ready {get;private set;}
    internal static string? ConfigPathOverride;
    internal static string? LegacyConfigPathOverride;
    internal static string LegacyConfigPath=>LegacyConfigPathOverride ?? ConfigPathOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"BetterCards","fool-modules.json");
    internal static string ConfigPath=>ConfigPathOverride ?? Path.Combine(WorkshopStorage.DirectoryPath,"Profiles","fool-modules.json");
    internal static ModularCardDefinition Resolve(ModularCardDefinition original)=>_definitions?.GetValueOrDefault(original.Id) ?? original with {Name=DefaultTitles.Names.GetValueOrDefault(original.Replaces??"")??original.Name};
    internal static bool IsDefaultName(ModularCardDefinition card)=>_defaults?.Cards.FirstOrDefault(c=>c.Id==card.Id)?.Name==card.Name || _legacyDefaults?.Cards.FirstOrDefault(c=>c.Id==card.Id)?.Name==card.Name;
    internal static CardConfiguration Defaults=>ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(_defaults ?? throw new InvalidOperationException("Models not loaded.")));
    internal static CardConfiguration Draft=>CardDependencies.PinSpecials(ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(_draft ?? throw new InvalidOperationException("Models not loaded."))));
    internal static IReadOnlyList<FoolPrototypeCard> Cards=>_definitions!=null?_definitions.Keys.Select(id=>(FoolPrototypeCard)ModelDb.GetById<CardModel>(ModelId.Deserialize(id))).ToArray():CardTypes.Select(t=>(FoolPrototypeCard)ModelDb.GetById<CardModel>(ModelDb.GetId(t))).ToArray();

    internal static void Initialize()
    {
        if(Ready)return;
        // All mod initializers have run by ModelDb.Init, including optional RitsuLib.
        RitsuLibCompatibility.Install();
        BetterCards.Extensions.ActionExtensions.Install();
        foreach(var type in typeof(FoolPrototypeCard).Assembly.GetTypes().Where(t=>!t.IsAbstract && t.IsSubclassOf(typeof(AbstractModel))))ModelDb.Inject(type);
        _legacyDefaults=new(){Cards=Cards.Where(c=>c.GetType().Name.StartsWith("BetterCardsFool_113_")).Select(c=>c.Definition).ToList()};
        _defaults=Fool114Catalog.Build(_legacyDefaults);
        _allDefaults=RoleCatalog.Build(_defaults);
        _colorlessDefaults=RoleCatalog.ColorlessDefaults();
        _specialDefaults=RoleCatalog.SpecialDefaults();
        var initial=!File.Exists(ProfilesPath)&&File.Exists(ConfigPath)?ConfigurationJson.Read<CardConfiguration>(File.ReadAllText(ConfigPath)):HistoricalProfiles.Read().Single(p=>p.Id=="builtin-history-115").Document.Configuration;
        _profiles=new ConfigurationProfiles(ProfilesPath,initial,ValidateComplete,c=>ValidateComplete(c,true));
        BundledProfileCatalog.Install(_profiles);
        if(ProfileBlockReason(_profiles.Selected.Configuration) is {} blocked){
            StartupProfileNotice="方案「"+_profiles.Selected.Name+"」暂不可用，已保留并改用可用方案。\n"+blocked;
            var fallback=_profiles.Read().Profiles.FirstOrDefault(p=>p.Id=="builtin-history-115"&&ProfileBlockReason(p.Configuration)==null)??_profiles.Read().Profiles.FirstOrDefault(p=>ProfileBlockReason(p.Configuration)==null);
            if(fallback==null)throw new InvalidDataException(StartupProfileNotice);
            _profiles.Select(fallback.Id);Godot.GD.Print("[BetterCards] "+StartupProfileNotice);
        }
        _draft=_profiles.Selected.Configuration;
        Activate(_draft);Ready=true;
        SignatureLibCompatibility.Install();
    }
    internal static string? StartupProfileNotice {get;private set;}
    internal static string? ProfileBlockReason(CardConfiguration config){try{ValidateComplete(config);return null;}catch(Exception ex){return ex.Message;}}
    internal static void ValidateComplete(CardConfiguration config)=>ValidateComplete(config,false);
    internal static void ValidateComplete(CardConfiguration config,bool allowUnavailableExtensions)
    {
        var errors=FoolPrototypeCatalog.Modules.Registry.Validate(config,allowUnavailableExtensions).ToList();
        if(errors.Count>0)throw new InvalidDataException(string.Join("\n",errors));
        if(_defaults!=null && config.Cards!=null && config.RuleVersion is "0.113" or "0.114" or "0.115"){
            var known=_defaults.Cards.Concat(_legacyDefaults?.Cards??[]).Concat(_allDefaults?.Cards??[]).Concat(_colorlessDefaults?.Cards??[]).Concat(_specialDefaults?.Cards??[]).Concat(HistoricalExtras.Definitions).DistinctBy(c=>c.Id).ToDictionary(c=>c.Id);
            foreach(var card in config.Cards.Where(c=>c!=null)){
                if(card.Id.StartsWith(PoolCompatibility.Prefix,StringComparison.Ordinal))errors.Add("系统占位身份不可用于自定义牌："+card.Id);
                if(known.TryGetValue(card.Id,out var original)){if(original.Replaces!=card.Replaces)errors.Add("内置身份的原版映射不可改动；请复制为独立牌："+card.Id);}
                else if(!CustomCards.IsCustom(card.Id)||card.Replaces!=null)errors.Add("新增牌须使用独立 CUSTOM 身份，不占用原版映射："+card.Id);
                if(card.SourceCard is {} source && (!System.Text.RegularExpressions.Regex.IsMatch(source,@"^CARD\.[A-Z0-9_]+$") || source.StartsWith("CARD.BETTER_CARDS_")))errors.Add("参考卡牌必须是原版卡牌身份："+card.Name);
                if(card.StartingCopies>0 && card.RewardPool is not ("Fool" or "Ironclad" or "Silent" or "Regent" or "Necrobinder" or "Defect"))errors.Add("初始牌数量需要指定角色牌池："+card.Name);
            }
            errors.AddRange(CardDependencies.Validate(config));
            // Keep incompatible legacy entries in the library so other profiles remain usable.
            if(!allowUnavailableExtensions)errors.AddRange(CardDependencies.ValidateUniqueSpecials(config));
        }
        var pools=new[]{"Fool","Ironclad","Silent","Regent","Necrobinder","Defect","Colorless","Curse","Status","Token","Event"};
        foreach(var card in config.Cards??[])if(!pools.Contains(card.VisualPool)||!pools.Contains(card.RewardPool))errors.Add("未知颜色或奖励牌池："+card.Id);
        if(errors.Count>0)throw new InvalidDataException(string.Join("\n",errors));
    }
    internal static void SaveDraft(CardConfiguration config)
    {
        config=CardDependencies.PinSpecials(config);ValidateComplete(config);_profiles.Save(config);_draft=_profiles.Selected.Configuration;
        if(Active==null)Activate(_draft);
    }
    internal static void Start(string runId)
    {
        GameCompatibility.Require();
        if(Active!=null){if(Active.RunId==runId)return;throw new InvalidOperationException("当前局配置已锁定，请先结束当前局。");}
        var draft=Draft;
        ValidateComplete(draft);Active=RunConfiguration.Start(runId,draft,FoolPrototypeCatalog.Modules.Registry);Activate(Active.Read());
    }
    internal static void Restore(string payload,string? expectedRunId=null,bool newLobby=false)
    {
        GameCompatibility.Require();
        var restored=ReadSnapshot(payload,expectedRunId);
        if(!newLobby && !MatchesHostLoad(restored))RequireMatchingProfile(restored);
        if(Active!=null && (Active.RunId!=restored.RunId || Active.Fingerprint!=restored.Fingerprint))
            throw new InvalidOperationException("当前局配置已锁定，不能替换。");
        Active=restored;Activate(restored.Read());
    }
    internal static void RestorePreviewState(RunConfiguration? previous)
    {Active=previous;Activate(previous?.Read()??Draft);}
    internal static void End()
    {_hostLoadSession=null;Active=null;if(_draft!=null)Activate(_draft);}
    internal static bool Uses115Rules {get;private set;}
    private static void Activate(CardConfiguration config)
    {
        // Original models remain valid art/hover-tip sources after removal from reward pools.
        foreach(var definition in _defaults!.Cards.Concat(_legacyDefaults!.Cards).Concat(_allDefaults!.Cards).Concat(_colorlessDefaults!.Cards).Concat(_specialDefaults!.Cards).Concat(HistoricalExtras.Definitions).DistinctBy(c=>c.Id)){
            var original=ModelDb.GetByIdOrNull<CardModel>(ModelId.Deserialize(definition.Replaces!));
            if(original!=null)AccessTools.Field(typeof(CardModel),"_pool").SetValue(original,Pool(definition.RewardPool));
        }
        Uses115Rules=config.RuleVersion=="0.115";
        SadnessToken.Select(config);
        _definitions=config.Cards.ToDictionary(c=>c.Id,StringComparer.Ordinal);
        _coveredOriginals=CoveredOriginals(config);
        foreach(var type in CardTypes){ModelDb.Remove(type);ModelDb.Inject(type);}
        CustomCards.Rebuild(config.Cards.Concat(PoolCompatibility.Definitions));
        // Canonical collections contain old instances. Invalidate only caches owned by the game,
        // then let their normal factories rebuild them from the frozen definitions.
        foreach(var pool in ModelDb.AllCardPools){AccessTools.Field(typeof(CardPoolModel),"_allCards").SetValue(pool,null);AccessTools.Field(typeof(CardPoolModel),"_allCardIds").SetValue(pool,null);}
        AccessTools.Field(typeof(ModelDb),"_allCards").SetValue(null,null);
        if(Ready)ModelDb.InitIds();
    }
    internal static CardModel Replace(CardModel card)
    {
        if(card is FoolPrototypeCard)return card;
        var definition=_definitions?.Values.FirstOrDefault(d=>d.Replaces==card.Id.ToString());
        if(definition!=null)return ModelDb.GetById<CardModel>(ModelId.Deserialize(definition.Id));
        if(IsRemoved(card))throw new InvalidDataException("当前方案已删除卡牌，不能恢复原版："+card.Id);
        return card;
    }
    internal static HashSet<string> CoveredOriginals(CardConfiguration config)=>
        (config.Scope is "AllCharacters" or "AllCharactersWithColorless" or "AllCards"?(_allDefaults?.Cards??[]):(_defaults?.Cards??[]).Concat(_legacyDefaults?.Cards??[])).Where(c=>c.Replaces!=null).Select(c=>c.Replaces!).Concat(config.Scope is "AllCharactersWithColorless" or "AllCards"?ModelDb.CardPool<ColorlessCardPool>().GenerateAllCardsFor099():Array.Empty<string>()).Concat(config.Scope=="AllCards"?(_specialDefaults?.Cards??[]).Select(c=>c.Replaces!):Array.Empty<string>()).ToHashSet(StringComparer.Ordinal);
    internal static bool IsRemoved(CardModel card)=>!PoolCompatibility.IsFiller(card)&&(card is FoolPrototypeCard modular?_definitions!=null&&!_definitions.ContainsKey(modular.DefinitionId):_coveredOriginals.Contains(card.Id.ToString())&&_definitions?.Values.Any(d=>d.Replaces==card.Id.ToString())!=true);
    internal static CardPoolModel Pool(string name)=>ModelDb.AllCardPools.First(p=>p.GetType().Name.Equals(name+"CardPool",StringComparison.OrdinalIgnoreCase));
    internal static string SnapshotId=>"MODIFIER.BETTER_CARDS_FOOL_113_RUN_SNAPSHOT";
    // Network and saved-run payloads contain rules and artwork IDs only. Never read/package image files here.
    internal static string ExportActiveSnapshot()=>SnapshotCodec.Encode((Active??throw new InvalidOperationException("没有当前对局配置。")).Save());
    internal static void AttachSnapshot(SerializableRun save)
    {
        if(Active==null)return;
        save.Modifiers.RemoveAll(m=>m.Id?.ToString()==SnapshotId);
        save.Modifiers.Add(new(){Id=ModelDb.GetId<BetterCardsFool_113_RunSnapshot>(),Props=new(){strings=[new("Payload",ExportActiveSnapshot())]}});
    }
}

// A serialization carrier, never installed as a gameplay modifier. It uses native saved
// properties so save files and multiplayer packets both carry the entire immutable config.
public sealed class BetterCardsFool_113_RunSnapshot:ModifierModel
{ [SavedProperty] public string Payload {get;set;}=""; }

[HarmonyPatch(typeof(ModelDb),nameof(ModelDb.Init))]
internal static class InitializeModularModelsPatch
{[HarmonyPostfix]private static void Postfix()=>ModularRuntime.Initialize();}

[HarmonyPatch(typeof(CardPoolModel),"get_AllCards")]
internal static class ReplaceCardPoolPatch
{
    [HarmonyPostfix]private static void Postfix(CardPoolModel __instance,ref IEnumerable<CardModel> __result)
    {
        if(!ModularRuntime.Ready)return;
        var pool=__instance.GetType().Name.Replace("CardPool","");
        // Fool 0.114 additions are deliberately absent from the complete 0.113 pool.
        var retained=__instance is FoolCardPool?Enumerable.Empty<CardModel>():__result.Where(c=>c is not FoolPrototypeCard && !ModularRuntime.IsRemoved(c) && ModularRuntime.Replace(c)==c);
        __result=retained.Concat(ModularRuntime.Cards.Where(c=>c.Definition.RewardPool==pool)).DistinctBy(c=>c.Id).ToArray();
    }
}
[HarmonyPatch]
internal static class ReplaceFoolStartingDeckPatch
{ private static IEnumerable<MethodBase> TargetMethods()=>new[]{typeof(Fool),typeof(Ironclad),typeof(Silent),typeof(Regent),typeof(Necrobinder),typeof(Defect)}.Select(t=>AccessTools.PropertyGetter(t,"StartingDeck"));
[HarmonyPostfix]private static void Postfix(CharacterModel __instance,ref IEnumerable<CardModel> __result){
    if(!ModularRuntime.Ready)return;
    var role=__instance.GetType().Name;
    var automatic=__result.Where(c=>!ModularRuntime.IsRemoved(c)).Select(ModularRuntime.Replace).Where(c=>c is not FoolPrototypeCard f || f.Definition.StartingCopies==null);
    var explicitCards=ModularRuntime.Cards.Where(c=>c.Definition.RewardPool==role && c.Definition.StartingCopies>0).SelectMany(c=>Enumerable.Repeat<CardModel>(c,c.Definition.StartingCopies!.Value));
    __result=automatic.Concat(explicitCards).ToArray();}}

// Every BetterCards modular character uses this shared policy. Keep native multiplayer restrictions.
[HarmonyPatch(typeof(CardPoolModel),nameof(CardPoolModel.GetUnlockedCards))]
internal static class FullyUnlockModularCardsPatch
{
    [HarmonyPostfix]private static void Postfix(CardPoolModel __instance,MegaCrit.Sts2.Core.Entities.Cards.CardMultiplayerConstraint multiplayerConstraint,ref IEnumerable<CardModel> __result)
    {
        if(!ModularRuntime.Ready)return;
        var unlocked=__instance.AllCards.Where(c=>c is FoolPrototypeCard {Definition.RewardEligible:not false} &&
            !(multiplayerConstraint==MegaCrit.Sts2.Core.Entities.Cards.CardMultiplayerConstraint.SingleplayerOnly && c.MultiplayerConstraint==MegaCrit.Sts2.Core.Entities.Cards.CardMultiplayerConstraint.MultiplayerOnly) &&
            !(multiplayerConstraint==MegaCrit.Sts2.Core.Entities.Cards.CardMultiplayerConstraint.MultiplayerOnly && c.MultiplayerConstraint==MegaCrit.Sts2.Core.Entities.Cards.CardMultiplayerConstraint.SingleplayerOnly));
        __result=__result.Where(c=>c is not FoolPrototypeCard f || f.Definition.RewardEligible!=false).Concat(unlocked).DistinctBy(c=>c.Id).ToArray();
    }
}
[HarmonyPatch(typeof(RunState),nameof(RunState.CreateForNewRun))]
internal static class BindNewRunPatch
{
    [HarmonyPrefix]private static void Prefix(string seed)
    {if(ModularRuntime.Active?.RunId!=seed)ModularRuntime.Start(seed);}
}
[HarmonyPatch(typeof(RunState),nameof(RunState.FromSerializable))]
internal static class RestoreModularRunPatch
{
    [HarmonyPrefix]private static void Prefix(SerializableRun save,out List<SerializableModifier> __state)
    {
        __state=save.Modifiers;
        var marker=save.Modifiers.SingleOrDefault(m=>m.Id?.ToString()==ModularRuntime.SnapshotId)
            ?? throw new InvalidDataException("此存档没有 BetterCards 配置快照，无法作为模块化存档继续。");
        var payload=marker.Props?.strings?.SingleOrDefault(p=>p.name=="Payload").value
            ?? throw new InvalidDataException("BetterCards 配置快照缺失。");
        ModularRuntime.Restore(payload,save.SerializableRng.Seed);
        save.Modifiers=save.Modifiers.Where(m=>m!=marker).ToList();
    }
    [HarmonyFinalizer]private static void Finally(SerializableRun save,List<SerializableModifier>? __state)
    {if(__state!=null)save.Modifiers=__state;}
}
[HarmonyPatch(typeof(RunManager),nameof(RunManager.ToSave))]
internal static class SaveModularRunPatch
{[HarmonyPostfix]private static void Postfix(SerializableRun __result)=>ModularRuntime.AttachSnapshot(__result);}
[HarmonyPatch(typeof(RunManager),nameof(RunManager.CanonicalizeSave))]
internal static class CanonicalizeModularSavePatch
{
    [HarmonyPrefix]private static void Prefix(out RunConfiguration? __state)=>__state=ModularRuntime.Active;
    [HarmonyPostfix]private static void Postfix(SerializableRun __result)=>ModularRuntime.AttachSnapshot(__result);
    [HarmonyFinalizer]private static void Finally(RunConfiguration? __state)=>ModularRuntime.RestorePreviewState(__state);
}
[HarmonyPatch(typeof(RunManager),nameof(RunManager.CleanUp))]
internal static class ReleaseModularRunPatch
{[HarmonyPostfix]private static void Postfix()=>ModularRuntime.End();}
[HarmonyPatch(typeof(RunSaveManager),nameof(RunSaveManager.GetRunSavePath))]
internal static class IsolateModularRunSavePatch
{
    [HarmonyPrefix]private static void Prefix(ref string fileName)
    {fileName="bettercards_"+fileName;}
}





