using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Relics;
namespace BetterCards.Modular;

// These original items create emotion tokens or recognize the original starting shot.
// Rewrite only the bounded, audited references; never replace generic ModelDb.Card<T>
// globally, which would violate its declared return type.
[HarmonyPatch]
internal static class ModularEmotionItemBridge
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach(var type in new[]{typeof(BizarreLamp),typeof(CrystallineEuphoria),typeof(Fertilizer)})
        foreach(var method in type.GetMethods(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly)){
            var state=method.GetCustomAttribute<AsyncStateMachineAttribute>()?.StateMachineType;
            yield return state==null?method:AccessTools.Method(state,"MoveNext");
        }
    }
    private static Type Map(Type type)=>type==typeof(Sadness)?typeof(BetterCardsFool_113_Sadness):type==typeof(Joy)?typeof(BetterCardsFool_113_Joy):type;
    [HarmonyTranspiler]private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach(var instruction in instructions){
            if (instruction.operand is MethodInfo call && call.IsGenericMethod &&
                call.GetGenericArguments().Contains(typeof(Sadness)) && call.Name is "CreateCard" or "FromCard")
            {
                instruction.opcode = System.Reflection.Emit.OpCodes.Call;
                instruction.operand = AccessTools.Method(typeof(SadnessToken), call.Name == "CreateCard" ? nameof(SadnessToken.Create) : nameof(SadnessToken.Tip));
            }
            else if (instruction.opcode == System.Reflection.Emit.OpCodes.Isinst && Equals(instruction.operand, typeof(Sadness)))
            {
                instruction.opcode = System.Reflection.Emit.OpCodes.Call;
                instruction.operand = AccessTools.Method(typeof(SadnessToken), nameof(SadnessToken.Match));
            }
            else if(instruction.operand is MethodInfo method && method.IsGenericMethod && method.GetGenericArguments().Any(t=>Map(t)!=t))
                instruction.operand=method.GetGenericMethodDefinition().MakeGenericMethod(method.GetGenericArguments().Select(Map).ToArray());
            else if(instruction.operand is Type type)instruction.operand=Map(type);
            yield return instruction;
        }
    }
}
[HarmonyPatch(typeof(ArchaicTooth),"get_TranscendenceUpgrades")]
internal static class ModularAncientUpgradeBridge
{
    [HarmonyPostfix]private static void Postfix(Dictionary<ModelId,CardModel> __result)
    {
        if(!ModularRuntime.Ready)return;
        __result.Remove(ModelDb.GetId<FoolishShot>());
        if(!ModularRuntime.IsRemoved(ModelDb.Card<BetterCardsFool_113_FoolishShot>())&&!ModularRuntime.IsRemoved(ModelDb.Card<BetterCardsFool_113_DivineShot>()))
            __result[ModelDb.GetId<BetterCardsFool_113_FoolishShot>()]=ModelDb.Card<BetterCardsFool_113_DivineShot>();
    }
}
