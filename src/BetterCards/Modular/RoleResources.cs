using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace BetterCards.Modular;
internal static class RoleResources
{
    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        foreach(var (id,description) in new[]{("GainStars","获得 {0} 点星能。"),("Forge","铸剑 {0}。"),("SummonOsty","召唤 {0}。")}){
            registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self},[new("amount",0,999999)],(e,l)=>string.Format(description,e.Numbers["amount"].At(l))));
            executor.Register(id,(e,l,p,c)=>p is GameCombatPort game?game.RoleResource(id,e.Numbers["amount"].At(l),c):throw new InvalidOperationException("Game adapter required."));
        }
        registry.Register(new("EvokeFront",EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self},[new("count",0,999)],(e,l)=>$"激发最前方的充能球 {e.Numbers["count"].At(l)} 次，然后移除该充能球。"));
        executor.Register("EvokeFront",(e,l,p,c)=>p is GameCombatPort game?game.EvokeRoleOrb((int)e.Numbers["count"].At(l),c):throw new InvalidOperationException("Game adapter required."));
    }
    internal static bool Enabled(string name)=>ModularRuntime.Ready && ModularRuntime.Replace(RoleCatalog.Native(name)) is FoolPrototypeCard;
    internal static bool Is(CardModel? card,string name)=>card is FoolPrototypeCard modular && (modular.Definition.Replaces??modular.Definition.SourceCard)==RoleCatalog.Native(name).Id.ToString();
}
internal sealed partial class GameCombatPort
{
    internal async Task ChannelRoleOrb<T>(int count,CancellationToken cancellation) where T:OrbModel
    {for(var i=0;i<count && CanContinue;i++){cancellation.ThrowIfCancellationRequested();await OrbCmd.Channel<T>(context,card.Owner);}}
    internal async Task EvokeRoleOrb(int count,CancellationToken cancellation)
    {for(var i=0;i<count && CanContinue && card.Owner.PlayerCombatState!.OrbQueue.Orbs.Count>0;i++){cancellation.ThrowIfCancellationRequested();await OrbCmd.EvokeNext(context,card.Owner,i==count-1);}}
    internal async Task RoleResource(string id,decimal amount,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        switch(id){case "GainStars":
            if(amount>0 && CanContinue)await CreatureCmd.TriggerAnim(card.Owner.Creature,"Cast",card.Owner.Character.CastAnimDelay);
            await PlayerCmd.GainStars(amount,card.Owner);break;
            case "Forge":await RoleForge.Forge(amount,card.Owner,card);break;
            case "SummonOsty":await OstyCmd.Summon(context,card.Owner,amount,card);break;
            default:throw new InvalidDataException("Unknown resource");}
    }
}
internal static class RoleTokens
{
    internal static IEnumerable<CardModel> CreateSouls(Player owner,int amount,ICombatState state)
        =>Enumerable.Range(0,amount).Select(_=>state.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("Soul")),owner)).ToArray();
    internal static async Task<IEnumerable<CardModel>> SoulsInHand(Player owner,int amount,ICombatState state,Player? creator=null)
    {var cards=CreateSouls(owner,amount,state);await CardPileCmd.AddGeneratedCardsToCombat(cards,PileType.Hand,creator??owner);return cards;}
    internal static async Task<IEnumerable<CardModel>> ShivsInHand(Player owner,int amount,ICombatState state,Player? creator=null)
    {
        if(CombatManager.Instance.IsOverOrEnding || amount==0)return [];
        var cards=Enumerable.Range(0,amount).Select(_=>state.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("Shiv")),owner)).ToArray();
        await CardPileCmd.AddGeneratedCardsToCombat(cards,PileType.Hand,creator??owner);return cards;
    }
}
internal static class RoleForge
{
    internal static bool IsBlade(CardModel card)=>card is SovereignBlade || ModularCardTags.IsModularBlade(card);
    internal static bool HandlesForge(Player player) =>
        RoleResources.Enabled("SovereignBlade") || player.PlayerCombatState?.AllCards.Any(ModularCardTags.IsModularBlade) == true;

    internal static async Task<IEnumerable<CardModel>> Forge(decimal amount,Player player,AbstractModel? source)
    {
        if(!HandlesForge(player))return await ForgeCmd.Forge(amount,player,source);
        if(CombatManager.Instance.IsOverOrEnding)return [];
        var all=player.PlayerCombatState!.AllCards.Where(c=>!c.IsDupe && IsBlade(c)).ToList();
        var available=all.Where(c=>c.Pile?.Type!=PileType.Exhaust).ToList();
        if(available.Count==0){
            var blade=player.Creature.CombatState!.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("SovereignBlade")),player);
            if(blade is FoolPrototypeCard modular && modular.HasSovereignModule)
                modular.ForRoleEffects("SovereignBlade", () => modular.R_SovereignBlade_CreatedThroughForge = true);
            else if(blade is SovereignBlade native)
                native.CreatedThroughForge = true;
            await CardPileCmd.AddGeneratedCardToCombat(blade,PileType.Hand,player);available.Add(blade);all.Add(blade);
        }
        foreach(var card in all){
            if(card is FoolPrototypeCard modular){modular.ForRoleEffects("SovereignBlade",()=>modular.R_SovereignBlade_AddDamage(amount));}else ((SovereignBlade)card).AddDamage(amount);
            card.AfterForged();PlayVfx(player,card);
        }
        await Hook.AfterForge(player.Creature.CombatState!,amount,player,source);return available;
    }
    internal static void PlayVfx(Player player,CardModel card)
    {
        if(card is not FoolPrototypeCard modular){ForgeCmd.PlayCombatRoomForgeVfx(player,card);return;}
        var node=NCombatRoom.Instance?.GetCreatureNode(player.Creature);if(node==null)return;
        var blade=FoolPrototypeCard.R_SovereignBlade_GetVfxNode(player,card);var fresh=blade==null;
        if(blade==null){blade=NSovereignBladeVfx.Create(card);if(blade==null)return;node.AddChild(blade);}
        blade.Forge(modular.RoleBladeDamage,fresh);
        SfxCmd.Play(fresh?"event:/sfx/characters/regent/regent_forge":"event:/sfx/characters/regent/regent_refine");
    }
}
public abstract partial class FoolPrototypeCard
{
    internal bool HasSovereignModule=>ActiveEffects.Any(e=>e.Template=="Role.SovereignBlade.0");
    internal int RoleBladeDamage=>HasSovereignModule?RoleVars("SovereignBlade").Damage.IntValue:DynamicVars.Values.OfType<MegaCrit.Sts2.Core.Localization.DynamicVars.DamageVar>().FirstOrDefault()?.IntValue??0;
    public override TargetType TargetType=>HasScience?(Type==CardType.Attack?TargetType.AnyEnemy:TargetType.Self):!ActiveEffects.Any(e=>e.Timing==EffectTiming.OnPlay && e.Target==EffectTarget.SelectedEnemy && !e.Template.StartsWith("Role.Shiv.") && !e.Template.StartsWith("Role.SovereignBlade.")) && (ActiveEffects.Any(e=>e.Template.StartsWith("Role.Shiv.")) && R_Shiv_HasFanOfKnives || ActiveEffects.Any(e=>e.Template.StartsWith("Role.SovereignBlade.")) && R_SovereignBlade_HasSeekingEdge) ? TargetType.AllEnemies:base.TargetType;
    public override OrbEvokeType OrbEvokeType=>ActiveEffects.Any(e=>e.Template.StartsWith("Role.MultiCast.")||e.Template=="Legacy099.EvokeAll")?OrbEvokeType.All:ActiveEffects.Any(e=>e.Template=="EvokeFront")?OrbEvokeType.Front:ActiveEffects.Any(e=>e.Template.StartsWith("Role.Shatter."))?RoleCatalog.Native("Shatter").OrbEvokeType:base.OrbEvokeType;
}
[HarmonyPatch(typeof(Shiv),nameof(Shiv.CreateInHand),[typeof(Player),typeof(int),typeof(ICombatState),typeof(Player)])]
internal static class RoleShivGenerationPatch
{
    [HarmonyPrefix] private static bool Prefix(Player owner,int count,ICombatState combatState,Player? creator,ref Task<IEnumerable<CardModel>> __result)
    {if(!RoleResources.Enabled("Shiv"))return true;__result=RoleTokens.ShivsInHand(owner,count,combatState,creator);return false;}
}
[HarmonyPatch(typeof(ForgeCmd),nameof(ForgeCmd.Forge))]
internal static class RoleNativeForgePatch
{
    // Native powers/relics ignore this typed return value; modular card modules call RoleForge directly.
    [HarmonyPrefix] private static bool Prefix(decimal amount,Player player,AbstractModel? source,ref Task<IEnumerable<SovereignBlade>> __result)
    {if(!RoleForge.HandlesForge(player))return true;__result=Run(amount,player,source);return false;}
    private static async Task<IEnumerable<SovereignBlade>> Run(decimal amount,Player player,AbstractModel? source)=> (await RoleForge.Forge(amount,player,source)).OfType<SovereignBlade>();
}
[HarmonyPatch(typeof(PotOfGhouls),"OnUse")]
internal static class RoleGhoulPotionPatch
{
    [HarmonyPrefix] private static bool Prefix(PotOfGhouls __instance,Creature? target,ref Task __result)
    {if(!RoleResources.Enabled("Soul"))return true;ArgumentNullException.ThrowIfNull(target);__result=RoleTokens.SoulsInHand(target.Player!,__instance.DynamicVars.Cards.IntValue,target.CombatState!,__instance.Owner);return false;}
}
[HarmonyPatch(typeof(SoulboundPower),nameof(SoulboundPower.AfterCardGeneratedForCombat))]
internal static class RoleSoulboundPatch
{
    [HarmonyPrefix] private static bool Prefix(SoulboundPower __instance,CardModel card,Player? creator,ref Task __result)
    {
        if(card is not FoolPrototypeCard || !ModularCardTags.IsSoul(card))return true;
        __result=Run(__instance,creator);return false;
    }
    private static async Task Run(SoulboundPower power,Player? creator)
    {
        var field=AccessTools.Field(typeof(SoulboundPower),"_isAddingSoul");
        if(creator==null || creator.Creature!=power.Applier || (bool)field.GetValue(power)!)return;
        field.SetValue(power,true);
        try{AccessTools.Method(typeof(PowerModel),"Flash").Invoke(power,null);CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(RoleTokens.CreateSouls(power.Owner.Player!,power.Amount,power.CombatState!),PileType.Draw,power.Owner.Player,CardPilePosition.Random));}
        finally{field.SetValue(power,false);}
    }
}
[HarmonyPatch]
internal static class RoleTokenRecognitionPatch
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach(var t in new[]{typeof(HauntPower),typeof(DevourLifePower),typeof(ConquerorPower)})
        foreach(var method in t.GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.DeclaredOnly)){
            var state=method.GetCustomAttribute<AsyncStateMachineAttribute>()?.StateMachineType;
            yield return state==null?method:AccessTools.Method(state,"MoveNext");
        }
    }
    internal static object? Soul(object? value)=>value is CardModel c && ModularCardTags.IsSoul(c)?value:null;
    internal static object? Blade(object? value)=>value is CardModel c && RoleForge.IsBlade(c)?value:null;
    [HarmonyTranspiler] private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach(var i in instructions){
            if(i.opcode==OpCodes.Isinst && i.operand is Type t && (t==typeof(Soul)||t==typeof(SovereignBlade))){i.opcode=OpCodes.Call;i.operand=AccessTools.Method(typeof(RoleTokenRecognitionPatch),t==typeof(Soul)?nameof(Soul):nameof(Blade));}
            yield return i;
        }
    }
}
[HarmonyPatch(typeof(SwordSagePower),"TryAddReplays")]
internal static class RoleSwordSageAddPatch
{
    [HarmonyPostfix] private static void Postfix(SwordSagePower __instance,CardModel card,int amount)
    {if(card.Owner==__instance.Owner.Player && ModularCardTags.IsModularBlade(card))card.BaseReplayCount+=amount;}
}
[HarmonyPatch(typeof(SwordSagePower),nameof(SwordSagePower.AfterRemoved))]
internal static class RoleSwordSageRemovePatch
{
    [HarmonyPostfix] private static void Postfix(SwordSagePower __instance,Creature oldOwner)
    {foreach(var c in oldOwner.Player?.PlayerCombatState?.AllCards??[])if(ModularCardTags.IsModularBlade(c))c.BaseReplayCount-=__instance.Amount;}
}
