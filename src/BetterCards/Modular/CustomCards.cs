using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;

namespace BetterCards.Modular;

// One registered carrier type, arbitrarily many canonical instances with stable logical IDs.
// Custom entries are excluded from the game's type-derived network table; packets escape through
// the carrier and carry the full string ID, so local profile contents cannot reorder peer indices.
public sealed class BetterCardsDynamicCard():FoolPrototypeCard(CustomCards.Constructing??CustomCards.Placeholder)
{
    public override CardMultiplayerConstraint MultiplayerConstraint=>Original?.MultiplayerConstraint??CardMultiplayerConstraint.None;
}
internal static class CustomCards
{
    internal const string Prefix="CARD.BETTER_CARDS_CUSTOM_";
    internal static bool IsCustom(string id)=>id.StartsWith(Prefix,StringComparison.Ordinal);
    internal static ModularCardDefinition? Constructing;
    internal static readonly ModularCardDefinition Placeholder=new(){Id="CARD.BETTER_CARDS_DYNAMIC_CARD",Name="自定义卡牌",CardType="Attack",Rarity="Token",VisualPool="Colorless",RewardPool="Token",Cost=new(1),Effects=[new(){InstanceId="damage",Template="Damage",Target=EffectTarget.SelectedEnemy,Numbers=new(){["amount"]=new(6,3),["hits"]=new(1)}}]};
    internal static ModelId CarrierId=>ModelDb.GetId<BetterCardsDynamicCard>();
    // A detached preview must not resolve back to the saved definition or alter the model database.
    internal static FoolPrototypeCard ArtPreview(ModularCardDefinition definition,string? previewKey=null)
    {
        var previous=Constructing;
        // Native constructors reject an existing canonical entry for the same carrier type.
        // As in Rebuild, temporarily release that entry synchronously, then restore its exact instance.
        var db=Database;db.TryGetValue(CarrierId,out var carrier);db.Remove(CarrierId);
        try{
            Constructing=definition with{Id=Prefix+"ART_PREVIEW_"+(previewKey??Guid.NewGuid().ToString("N")).ToUpperInvariant(),Replaces=null,SourceCard=definition.SourceCard??definition.Replaces};
            var model=new BetterCardsDynamicCard();
            AccessTools.Field(typeof(AbstractModel),"<Id>k__BackingField").SetValue(model,ModelId.Deserialize(Constructing.Id));
            return model;
        }finally{Constructing=previous;if(carrier!=null)db[CarrierId]=carrier;}
    }
    private static Dictionary<ModelId,AbstractModel> Database=>(Dictionary<ModelId,AbstractModel>)AccessTools.Field(typeof(ModelDb),"_contentById").GetValue(null)!;
    internal static void Rebuild(IEnumerable<ModularCardDefinition> definitions)
    {
        var db=Database;foreach(var id in db.Keys.Where(id=>IsCustom(id.ToString())).ToArray())db.Remove(id);
        db.TryGetValue(CarrierId,out var carrier);db.Remove(CarrierId);
        try{
            foreach(var definition in definitions.Where(d=>IsCustom(d.Id))){
                Constructing=definition;var model=new BetterCardsDynamicCard();
                var id=ModelId.Deserialize(definition.Id);
                AccessTools.Field(typeof(AbstractModel),"<Id>k__BackingField").SetValue(model,id);
                db.Add(id,model);
            }
        }finally{Constructing=null;if(carrier!=null)db[CarrierId]=carrier;else ModelDb.Inject(typeof(BetterCardsDynamicCard));}
    }
    internal static ModularCardDefinition New(string pool="Colorless")=>Placeholder with{Id=Prefix+Guid.NewGuid().ToString("N").ToUpperInvariant(),Name="新卡牌",Rarity="Common",VisualPool=pool,RewardPool=pool,Effects=[]};
    internal static ModularCardDefinition Copy(ModularCardDefinition source)
    {
        if(!CardDependencies.CanCopy(source))throw new InvalidDataException(CardDependencies.CopyReason(source));
        return ConfigurationJson.Read<ModularCardDefinition>(ConfigurationJson.Write(source)) with{
        Tags=source.Tags.Where(t => t != "Sadness").ToList(),Id=Prefix+Guid.NewGuid().ToString("N").ToUpperInvariant(),Replaces=null,SourceCard=source.SourceCard??source.Replaces,Name=source.Name+"（副本）",StartingCopies=0};
    }
}
[HarmonyPatch(typeof(ModelDb),"get_All")]
internal static class StableCustomTypeCatalogPatch
{
    internal static IEnumerable<AbstractModel> NetworkModels(IEnumerable<AbstractModel> models) =>
        models.Where(model => model is not BetterCardsDynamicCard || !CustomCards.IsCustom(model.Id.ToString()));

    [HarmonyPostfix]
    private static void Postfix(ref IEnumerable<AbstractModel> __result) => __result = NetworkModels(__result);
}

[HarmonyPatch(typeof(ModelIdSerializationCache), nameof(ModelIdSerializationCache.Init))]
internal static class CustomCardCacheInputPatch
{
    // Filter at the numbering site as well. A precompiled caller can inline the ModelDb.All getter.
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var getter = AccessTools.PropertyGetter(typeof(ModelDb), nameof(ModelDb.All));
        foreach (var instruction in instructions)
        {
            yield return instruction;
            if (instruction.Calls(getter))
                yield return CodeInstruction.Call(typeof(StableCustomTypeCatalogPatch), nameof(StableCustomTypeCatalogPatch.NetworkModels));
        }
    }
}
[HarmonyPatch(typeof(ModelIdSerializationCache),nameof(ModelIdSerializationCache.GetNetIdForEntry))]
internal static class CustomCardSortingIdPatch
{[HarmonyPrefix]private static bool Prefix(string entry,ref int __result){if(!CustomCards.IsCustom("CARD."+entry))return true;__result=ModelIdSerializationCache.GetNetIdForEntry(CustomCards.CarrierId.Entry);return false;}}
[HarmonyPatch(typeof(PacketWriterExtensions),nameof(PacketWriterExtensions.WriteModelEntry))]
internal static class CustomEntryWritePatch
{[HarmonyPrefix]private static bool Prefix(PacketWriter writer,ModelId id){if(!CustomCards.IsCustom(id.ToString()))return true;writer.WriteModelEntry(CustomCards.CarrierId);writer.WriteString(id.ToString());return false;}}
[HarmonyPatch(typeof(PacketWriterExtensions),nameof(PacketWriterExtensions.WriteFullModelId))]
internal static class CustomFullIdWritePatch
{[HarmonyPrefix]private static bool Prefix(PacketWriter writer,ModelId id){if(!CustomCards.IsCustom(id.ToString()))return true;writer.WriteFullModelId(CustomCards.CarrierId);writer.WriteString(id.ToString());return false;}}
internal static class CustomCardReader
{
    // Never Harmony-patch the generic reader itself: CLR reference-type sharing would bake
    // CardModel into modifier/relic deserialization too. Replace card call sites instead.
    internal static ModelId ReadId(PacketReader reader){var id=reader.ReadModelIdAssumingType<CardModel>();Expand(reader,ref id);return id;}
    internal static CardModel ReadModel(PacketReader reader)=>ModelDb.GetById<CardModel>(ReadId(reader));
    internal static List<ModelId> ReadIds(PacketReader reader){var n=reader.ReadInt();var result=new List<ModelId>();for(var i=0;i<n;i++)result.Add(ReadId(reader));return result;}
    internal static List<CardModel> ReadModels(PacketReader reader)=>ReadIds(reader).Select(ModelDb.GetById<CardModel>).ToList();
    internal static void Expand(PacketReader reader,ref ModelId id){if(id!=CustomCards.CarrierId)return;var text=reader.ReadString();if(!CustomCards.IsCustom(text))throw new InvalidDataException("Invalid custom card packet identity.");id=ModelId.Deserialize(text);}
}
[HarmonyPatch]
internal static class CustomEntryReadSitesPatch
{
    private static System.Reflection.MethodInfo? Replacement(System.Reflection.MethodInfo method)
    {
        if(method.DeclaringType!=typeof(PacketReaderExtensions)||!method.IsGenericMethod||method.GetGenericArguments().SingleOrDefault()!=typeof(CardModel))return null;
        var name=method.Name switch{"ReadModelIdAssumingType"=>"ReadId","ReadModel"=>"ReadModel","ReadModelIdListAssumingType"=>"ReadIds","ReadModelList"=>"ReadModels",_=>null};
        return name==null?null:AccessTools.Method(typeof(CustomCardReader),name);
    }
    private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
    {
        foreach(var type in typeof(CardModel).Assembly.GetTypes())foreach(var method in type.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.DeclaredOnly)){
            if(method.ContainsGenericParameters||method.GetMethodBody()==null)continue;
            if(PatchProcessor.GetOriginalInstructions(method).Any(i=>i.operand is System.Reflection.MethodInfo m&&Replacement(m)!=null))yield return method;
        }
    }
    [HarmonyTranspiler]private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code)
    {foreach(var i in code){if(i.operand is System.Reflection.MethodInfo m&&Replacement(m) is {} replacement)i.operand=replacement;yield return i;}}
}
[HarmonyPatch(typeof(PacketReaderExtensions),nameof(PacketReaderExtensions.ReadFullModelId))]
internal static class CustomFullIdReadPatch
{[HarmonyPostfix]private static void Postfix(PacketReader reader,ref ModelId __result)=>CustomCardReader.Expand(reader,ref __result);}
