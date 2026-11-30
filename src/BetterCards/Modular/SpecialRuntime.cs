using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Saves.Runs;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Reflection.Emit;

namespace BetterCards.Modular;

public abstract partial class FoolPrototypeCard : KnowledgeDemon.IChoosable
{
    [SavedProperty] public int SpecialScienceType {get;set;}=-1;
    [SavedProperty] public int SpecialScienceRiderChoice {get;set;}
    private string _specialAdjustments="{}";
    [SavedProperty] public string SpecialAdjustments {get=>_specialAdjustments;set{_specialAdjustments=value;RestoreSpecialAdjustments();}}
    internal void RestoreSpecialAdjustments()
    {
        foreach(var (key,delta) in ConfigurationJson.Read<Dictionary<string,decimal>>(_specialAdjustments)){
            var effect=Definition.Effects.FirstOrDefault(e=>key.StartsWith(e.InstanceId+"_",StringComparison.Ordinal));
            if(effect!=null && effect.Numbers.TryGetValue(key[(effect.InstanceId.Length+1)..],out var number))DynamicVars[key].BaseValue=number.At(CurrentUpgradeLevel)+delta;
        }
        ForRoleEffects("Guilty",()=>RoleVars("Guilty")["Combats"].BaseValue=RoleConfiguredValue("Guilty","Combats")-R_Guilty_CombatsSeen);
    }
    internal bool HasScience=>ActiveEffects.Any(e=>e.Template.StartsWith("Role.MadScience.")||e.Template=="History101.ScienceRider");
    public override CardType Type=>HasScience && SpecialScienceType>=0?(CardType)SpecialScienceType:base.Type;
    private async Task SpecialScienceBase(PlayerChoiceContext context,CardPlay play)
    {
        switch(Type){
            case CardType.Attack:await R_MadScience_ExecuteAttack(context,play.Target!,play);break;
            case CardType.Skill:await R_MadScience_ExecuteSkill(play);break;
            case CardType.Power:await R_MadScience_ExecutePower(context);break;
        }
    }
    private async Task SpecialScienceRider(PlayerChoiceContext context,CardPlay play)
    {
        var rider=(TinkerTime.RiderEffect)SpecialScienceRiderChoice;
        if(rider is TinkerTime.RiderEffect.Sapping or TinkerTime.RiderEffect.Choking or TinkerTime.RiderEffect.Energized or TinkerTime.RiderEffect.Wisdom or TinkerTime.RiderEffect.Chaos)
            await R_MadScience_ExecuteRider(rider,play.Target,context);
    }
    public async Task OnChosen()
    {
        foreach(var effect in ActiveEffects.ToArray()){
            var previous=ExecutingEffect;ExecutingEffect=effect;
            try{
                switch(effect.Template){
                    case "Role.Disintegration.0":await R_Disintegration_OnChosen();break;
                    case "Role.Amnesia.0":await R_Amnesia_OnChosen();break;
                    case "Role.WasteAway.0":await R_WasteAway_OnChosen();break;
                    case "Role.MindRot.0":await R_MindRot_OnChosen();break;
                    case "Role.Sloth.0":await R_Sloth_OnChosen();break;
                    default:
                        // Custom modules on a monster choice execute as that choice's payload.
                        var play=new CardPlay{Card=this,Player=Owner,Target=Owner.Creature,ResultPile=PileType.None,Resources=new(){EnergySpent=0,EnergyValue=0,StarsSpent=0,StarValue=0},IsAutoPlay=true,PlayIndex=0,PlayCount=1};
                        await FoolPrototypeCatalog.Modules.Executor.Play(Definition with{Effects=[effect]},CurrentUpgradeLevel,new GameCombatPort(this,new ThrowingPlayerChoiceContext(),play));break;
                }
            }finally{ExecutingEffect=previous;}
        }
    }
}

// Keep native typed factories intact. Convert after event/monster initialization, before
// the card is presented or enters a pile. Repeated boundaries resolve the same instance.
internal static class SpecialBridge
{
    private static readonly ConditionalWeakTable<CardModel,FoolPrototypeCard> Converted=new();
    internal static readonly HashSet<string> EmptyActions=["Role.AscendersBane.0","Role.Clumsy.0","Role.CurseOfTheBell.0","Role.Dazed.0","Role.Debris.0","Role.Folly.0","Role.Greed.0","Role.Injury.0","Role.PoorSleep.0","Role.Soot.0","Role.SporeMind.0","Role.Wound.0","Role.Writhe.0"];
    internal static bool IsSpecial(CardModel card)=>RoleCatalog.SpecialActions.Any(a=>RoleCatalog.Native(a.Name).Id==card.Id)||HistoricalExtras.Definitions.Any(d=>d.Replaces==card.Id.ToString());
    internal static CardModel Convert(CardModel source)
    {
        if(!ModularRuntime.Ready || source is FoolPrototypeCard || !IsSpecial(source))return source;
        if(Converted.TryGetValue(source,out var existing))return existing;
        var canonical=ModularRuntime.Replace(source);
        if(canonical==source || canonical.Id==source.Id)return source;
        if(!source.IsMutable)return canonical;
        var save=source.ToSerializable();save.Id=canonical.Id;save.Props=null;
        var result=(FoolPrototypeCard)CardModel.FromSerializable(save);
        var owner=source.Owner;
        if(owner!=null){
            if(owner.Creature.CombatState is {} combat && combat.ContainsCard(source)){combat.AddCard(result,owner);combat.RemoveCard(source);source.Owner=owner;}
            else {owner.RunState.AddCard(result,owner);owner.RunState.RemoveCard(source);source.Owner=owner;}
        }
        if(source is MadScience science){result.SpecialScienceType=(int)science.TinkerTimeType;result.SpecialScienceRiderChoice=(int)science.TinkerTimeRider;}
        if(source is Guilty guilty)result.ForRoleEffects("Guilty",()=>result.SetSpecialGuilty(guilty.CombatsSeen));
        var native=RoleCatalog.Native(source.GetType().Name).ToMutable();
        for(int i=0;i<source.CurrentUpgradeLevel && native.IsUpgradable;i++)native.UpgradeInternal(true);
        var deltas=new Dictionary<string,decimal>();
        foreach(var effect in result.Definition.Effects.Where(e=>e.Template.StartsWith("Role."+source.GetType().Name+".")))
        foreach(var parameter in effect.Numbers.Keys)
            if(source.DynamicVars.TryGetValue(parameter,out var current)&&native.DynamicVars.TryGetValue(parameter,out var original)&&current.BaseValue!=original.BaseValue)
                deltas[effect.InstanceId+"_"+parameter]=current.BaseValue-original.BaseValue;
        result.SpecialAdjustments=ConfigurationJson.Write(deltas);
        if(source is Wither)result.SetWitherLevel((int)((source.DynamicVars.Damage.BaseValue-native.DynamicVars.Damage.BaseValue)/3));
        Converted.Add(source,result);return result;
    }
}
public abstract partial class FoolPrototypeCard
{
    internal void SetSpecialGuilty(int count)=>R_Guilty_CombatsSeen=count;
}

[HarmonyPatch]
internal static class SpecialPileBridge
{
    private static IEnumerable<MethodBase> TargetMethods()=>typeof(CardPileCmd).GetMethods().Where(m=>m.Name is "Add" or "AddGeneratedCardToCombat" or "AddGeneratedCardsToCombat");
    [HarmonyPrefix] private static void Prefix(object[] __args)
    {
        if(__args[0] is CardModel card)__args[0]=SpecialBridge.Convert(card);
        else if(__args[0] is IEnumerable<CardModel> cards)__args[0]=cards.Select(SpecialBridge.Convert).ToArray();
    }
}
[HarmonyPatch(typeof(CardSelectCmd),nameof(CardSelectCmd.FromChooseACardScreen))]
internal static class SpecialChoiceBridge
{
    [HarmonyPrefix] private static void Prefix(ref IReadOnlyList<CardModel> cards)=>cards=cards.Select(SpecialBridge.Convert).ToArray();
}
[HarmonyPatch(typeof(CardTransformation),nameof(CardTransformation.GetReplacement))]
internal static class SpecialTransformationBridge
{
    [HarmonyPostfix] private static void Postfix(ref CardModel? __result){if(__result!=null)__result=SpecialBridge.Convert(__result);}
}
[HarmonyPatch(typeof(CardPile),nameof(CardPile.AddInternal))]
internal static class SpecialDirectPileBridge
{
    [HarmonyPrefix] private static void Prefix(ref CardModel card)=>card=SpecialBridge.Convert(card);
}

[HarmonyPatch]
internal static class SpecialRecognitionBridge
{
    private static IEnumerable<Type> Nested(Type type)=>new[]{type}.Concat(type.GetNestedTypes(BindingFlags.Public|BindingFlags.NonPublic).SelectMany(Nested));
    private static IEnumerable<MethodBase> TargetMethods()=>new[]{typeof(SoulFysh),typeof(MegaCrit.Sts2.Core.Models.Powers.BufferPower),typeof(MegaCrit.Sts2.Core.Models.Relics.Byrdpip),typeof(MegaCrit.Sts2.Core.Models.Relics.Byrdine),typeof(Enthralled)}
        .SelectMany(Nested).SelectMany(t=>t.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly)).Where(m=>m.GetMethodBody()!=null && !m.ContainsGenericParameters);
    private static CardModel? Match<T>(CardModel? card) where T:CardModel => card is T || card is FoolPrototypeCard f && ((f.Definition.Replaces??f.Definition.SourceCard)==ModelDb.GetId<T>().ToString() || f.ActiveEffects.Any(e=>e.Template.StartsWith("Role."+typeof(T).Name+".")))?card:null;
    [HarmonyTranspiler] private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach(var i in instructions){
            if(i.opcode==OpCodes.Isinst && i.operand is Type t && new[]{typeof(Beckon),typeof(BrightestFlame),typeof(ByrdSwoop),typeof(Enthralled)}.Contains(t)){
                i.opcode=OpCodes.Call;i.operand=AccessTools.Method(typeof(SpecialRecognitionBridge),nameof(Match)).MakeGenericMethod(t);
            }
            yield return i;
        }
    }
}
[HarmonyPatch(typeof(MegaCrit.Sts2.Core.HoverTips.CardHoverTip),MethodType.Constructor,typeof(CardModel))]
internal static class SpecialCardPreviewBridge
{
    [HarmonyPrefix] private static void Prefix(ref CardModel card)=>card=SpecialBridge.Convert(card);
}
