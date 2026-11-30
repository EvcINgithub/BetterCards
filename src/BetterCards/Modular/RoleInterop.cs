using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
namespace BetterCards.Modular;

// These two bounded native item call sites consume the returned model as CardModel.
// No generic factory's own return contract is patched.
[HarmonyPatch]
internal static class RoleItemFactoryPatch
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach(var type in new[]{typeof(FuneraryMask),typeof(ScrollBoxes)})
        foreach(var method in type.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly)){
            var state=method.GetCustomAttribute<AsyncStateMachineAttribute>()?.StateMachineType;
            yield return state==null?method:AccessTools.Method(state,"MoveNext");
        }
    }
    internal static CardModel Canonical<T>() where T:CardModel=>ModularRuntime.Ready?ModularRuntime.Replace(ModelDb.Card<T>()):ModelDb.Card<T>();
    internal static MegaCrit.Sts2.Core.Models.Characters.Defect? EligibleClawBundle(CharacterModel character)=>
        ModularRuntime.Ready&&ModularRuntime.IsRemoved(ModelDb.Card<MegaCrit.Sts2.Core.Models.Cards.Claw>())?null:character as MegaCrit.Sts2.Core.Models.Characters.Defect;
    [HarmonyTranspiler] private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach(var i in instructions){
            if(i.operand is MethodInfo m && m.DeclaringType==typeof(ModelDb) && m.Name==nameof(ModelDb.Card) && m.IsGenericMethod)
                i.operand=AccessTools.Method(typeof(RoleItemFactoryPatch),nameof(Canonical)).MakeGenericMethod(m.GetGenericArguments());
            else if(i.opcode==OpCodes.Isinst && i.operand is Type t && t==typeof(MegaCrit.Sts2.Core.Models.Characters.Defect)){
                i.opcode=OpCodes.Call;i.operand=AccessTools.Method(typeof(RoleItemFactoryPatch),nameof(EligibleClawBundle));
            }
            yield return i;
        }
    }
}
[HarmonyPatch(typeof(ArchaicTooth),"get_TranscendenceUpgrades")]
internal static class RoleAncientUpgradePatch
{
    [HarmonyPostfix] private static void Postfix(Dictionary<ModelId,CardModel> __result)
    {
        if(!ModularRuntime.Ready)return;
        foreach(var (id,upgrade) in __result.ToArray()){
            var source=ModelDb.GetByIdOrNull<CardModel>(id);if(source==null)continue;
            if(ModularRuntime.IsRemoved(source)||ModularRuntime.IsRemoved(upgrade)){__result.Remove(id);continue;}
            var replacement=ModularRuntime.Replace(source);var result=ModularRuntime.Replace(upgrade);
            if(replacement==source && result==upgrade)continue;
            __result.Remove(id);__result[replacement.Id]=result;
        }
    }
}
