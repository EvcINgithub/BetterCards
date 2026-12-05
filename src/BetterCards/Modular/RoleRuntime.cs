using System.Reflection;
using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace BetterCards.Modular;

internal sealed record RoleAction(string Name,int Step,string Pool,string? Common=null,string? Recipient=null,Dictionary<string,string>? Bindings=null,bool UpgradeMode=false,bool GrantsBlock=false,string[]? Used=null);
internal static partial class RoleCatalog
{
    internal static IEnumerable<RoleAction> Actions=>CharacterActions.Concat(ColorlessActions).Concat(SpecialActions).Concat(HistoryExtraActions);
    internal static CardConfiguration SpecialDefaults()=>new(){RuleVersion="0.114",Cards=SpecialActions.Select(a=>a.Name).Distinct().Select(Card).ToList()};
    internal static CardConfiguration ColorlessDefaults()=>new(){RuleVersion="0.114",Cards=ColorlessActions.Select(a=>a.Name).Distinct().Select(Card).ToList()};
    internal static CardConfiguration Build(CardConfiguration fool)=>fool with{Scope="AllCharacters",Cards=fool.Cards.Concat(CharacterActions.Select(a=>a.Name).Distinct().Select(Card)).OrderBy(c=>c.Id,StringComparer.Ordinal).ToList()};
    internal static CardModel Native(string name){var type=typeof(CardModel).Assembly.GetType("MegaCrit.Sts2.Core.Models.Cards."+name)!;var model=ModelDb.GetByIdOrNull<CardModel>(ModelDb.GetId(type));if(model!=null)return model;ModelDb.Inject(type);return ModelDb.GetById<CardModel>(ModelDb.GetId(type));}
    internal static string Key(RoleAction action)=>"Role."+action.Name+"."+action.Step;
    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        SpecialText.Register();
        HistoryExtraText.Register();
        RoleResources.Register(registry,executor);
        foreach(var action in Actions){
            if(action.Common!=null)continue;
            var native=Native(action.Name);
            var parameters=EditableVariables(action,native.DynamicVars.Values).Select(v=>new NumberParameter(v.Name,v.Name=="DoomThreshold" || action.Name=="MyShinies"&&v.Name=="Gold"?1:v.BaseValue<0?-999999999:0,999999999,false)).ToList();
            if(action.Name=="MadScience")parameters.Add(new("legacy099",0,1));
            if(action.UpgradeMode)parameters.Add(new("upgradeMode",0,1));
            var key=Key(action);
            registry.Register(new(key,EffectTiming.OnPlay,new HashSet<EffectTarget>{action.Recipient=="Self"?EffectTarget.Self:Target(native)},parameters,
                (e,l)=>RolePresentation.Describe(action,e,l)));
            executor.Register(key,(e,l,p,c)=>p is GameCombatPort game?game.RunRoleAction(action,c):throw new InvalidOperationException("Game adapter required."));
        }
        foreach(var power in Actions.Where(a=>a.Common?.StartsWith("RolePower.")==true).Select(a=>a.Common!).Distinct()){
            var type=typeof(CardModel).Assembly.GetType("MegaCrit.Sts2.Core.Models.Powers."+power.Split('.')[1])!;
            typeof(RoleCatalog).GetMethod(nameof(RegisterPower),BindingFlags.Static|BindingFlags.NonPublic)!.MakeGenericMethod(type).Invoke(null,[power,registry,executor]);
        }
        foreach(var orb in Actions.Where(a=>a.Common?.StartsWith("Channel.")==true).Select(a=>a.Common!).Distinct()){
            var type=typeof(CardModel).Assembly.GetType("MegaCrit.Sts2.Core.Models.Orbs."+orb.Split('.')[1])!;
            typeof(RoleCatalog).GetMethod(nameof(RegisterOrb),BindingFlags.Static|BindingFlags.NonPublic)!.MakeGenericMethod(type).Invoke(null,[orb,registry,executor]);
        }
    }
    private static void RegisterOrb<T>(string id,ModuleRegistry registry,EffectExecutor executor) where T:OrbModel
    {
        var name=typeof(T).Name switch{"LightningOrb"=>"闪电","FrostOrb"=>"冰霜","DarkOrb"=>"黑暗","PlasmaOrb"=>"等离子","GlassOrb"=>"玻璃",_=>typeof(T).Name};
        registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self},[new("count",0,999)],(e,l)=>$"生成 {e.Numbers["count"].At(l)} 个{name}充能球。"));
        executor.Register(id,(e,l,p,c)=>p is GameCombatPort game?game.ChannelRoleOrb<T>((int)e.Numbers["count"].At(l),c):throw new InvalidOperationException("Game adapter required."));
    }
    private static void RegisterPower<T>(string id,ModuleRegistry registry,EffectExecutor executor) where T:PowerModel,new()
    {
        FoolPowerTemplates.PowerTypes[id]=typeof(T);
        if(RoleText.PowerTitles.TryGetValue(ModelDb.GetId<T>().Entry,out var title))ModularPresentation.PowerNames[typeof(T).Name]=title;
        registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self,EffectTarget.SelectedEnemy,EffectTarget.SelectedAlly,EffectTarget.AllEnemies,EffectTarget.AllAllies},[new("amount",-999999,999999,false)],
            (e,l)=>$"使 {e.Target} 获得 {e.Numbers["amount"].At(l)} 层 {typeof(T).Name}。"));
        executor.Register(id,(e,l,p,c)=>p is GameCombatPort game?game.ApplyPower<T>(e.Target,e.Numbers["amount"].At(l),c):throw new InvalidOperationException("Game adapter required."));
    }
    internal static EffectTarget Target(CardModel native)=>native.TargetType switch{
        TargetType.AnyEnemy=>EffectTarget.SelectedEnemy,TargetType.AllEnemies=>EffectTarget.AllEnemies,TargetType.RandomEnemy=>EffectTarget.RandomEnemy,
        TargetType.AnyAlly=>EffectTarget.SelectedAlly,TargetType.AllAllies=>EffectTarget.AllAllies,_=>EffectTarget.Self};
    internal static ModularCardDefinition Card(string name)
    {
        var native=Native(name);var up=native.ToMutable();if(up.IsUpgradable)up.UpgradeInternal(true);
        var actions=Actions.Where(a=>a.Name==name).ToArray();
        var keywords=native.Keywords.Select(k=>k.ToString()).ToList();var after=up.Keywords.Select(k=>k.ToString()).ToList();
        if(native.EnergyCost.Canonical<0 && !native.EnergyCost.CostsX && !keywords.Contains("Unplayable")){keywords.Add("Unplayable");after.Add("Unplayable");}
        return SplitCardActions.ForDefaults(new ModularCardDefinition{Id=ModelDb.GetId(typeof(FoolPrototypeCard).Assembly.GetType("BetterCards.Modular.BetterCardsRole_114_"+name)!).ToString(),
            Replaces=native.Id.ToString(),Name=RoleText.Titles.GetValueOrDefault(native.Id.Entry,name),CardType=(name=="MadScience"?CardType.Attack:native.Type).ToString(),Rarity=native.Rarity.ToString(),
            VisualPool=name switch{"Caltrops" or "Distraction" or "Outmaneuver"=>"Silent","Clash" or "DualWield" or "Entrench"=>"Ironclad","HelloWorld" or "Rebound" or "RipAndTear" or "Stack"=>"Defect",_=>actions.FirstOrDefault()?.Pool??"Token"},RewardPool=actions.FirstOrDefault()?.Pool??"Token",
            Cost=new(native.EnergyCost.Canonical,up.EnergyCost.GetWithModifiers(CostModifiers.None)-native.EnergyCost.Canonical),
            XCost=native.EnergyCost.CostsX,StarCost=native.CanonicalStarCost<0?null:new(native.CanonicalStarCost,up.CurrentStarCost-native.CanonicalStarCost),StarXCost=native.HasStarCostX,MaximumUpgradeLevel=native.MaxUpgradeLevel,Tags=native.Tags.Select(t=>t.ToString()).ToList(),Keywords=keywords,
            KeywordChanges=keywords.Except(after).Select(k=>new KeywordChange(1,k,false)).Concat(after.Except(keywords).Select(k=>new KeywordChange(1,k,true))).ToList(),
            Effects=name=="DingyDagger"?[new(){InstanceId="effect1",Template="History113.ScalingDagger",Target=EffectTarget.SelectedEnemy,Numbers=new(){["amount"]=new(7),["perUpgrade"]=new(3),["acceleration"]=new(1)}}]:actions.Where(a=>!SpecialBridge.EmptyActions.Contains(Key(a))).Select(a=>new EffectDefinition{InstanceId="effect"+(a.Step+1),Template=a.Common??Key(a),Target=a.Recipient is null or "Native"?Target(native):Enum.Parse<EffectTarget>(a.Recipient),
                Numbers=Numbers(a,native,up)}).ToList()});
    }
    private static Dictionary<string,LevelNumber> Numbers(RoleAction action,CardModel native,CardModel up)
    {
        var numbers=action.Bindings?.ToDictionary(p=>p.Key,p=>p.Value.StartsWith('#')?new LevelNumber(decimal.Parse(p.Value[1..],System.Globalization.CultureInfo.InvariantCulture)):new LevelNumber(native.DynamicVars[p.Value].BaseValue,up.DynamicVars[p.Value].BaseValue-native.DynamicVars[p.Value].BaseValue))??EditableVariables(action,native.DynamicVars.Values).ToDictionary(v=>v.Name,v=>new LevelNumber(v.BaseValue,up.DynamicVars[v.Name].BaseValue-v.BaseValue));
        if(action.Name=="MadScience")numbers["legacy099"]=new(0);
        if(action.UpgradeMode)numbers["upgradeMode"]=new(0,1,Maximum:1);
        return numbers;
    }
    internal static IEnumerable<DynamicVar> Variables(RoleAction action,IEnumerable<DynamicVar> vars)
    {
        var values=vars.ToArray();
        return action.Name=="MadScience" || action.Used==null || values.Any(v=>v is CalculatedVar)?values:values.Where(v=>action.Used.Contains(v.Name));
    }
    private static IEnumerable<DynamicVar> EditableVariables(RoleAction action,IEnumerable<DynamicVar> vars)
    {
        var values=vars.ToArray();var usesCalculation=action.Name=="MadScience" || action.Used==null || values.Any(v=>v is CalculatedVar && action.Used.Contains(v.Name));
        return Variables(action,values).Where(v=>v is not CalculatedVar && (usesCalculation || action.Used!.Contains(v.Name)));
    }
}
internal sealed partial class GameCombatPort
{
    internal Task RunRoleAction(RoleAction action,CancellationToken cancel)
    {cancel.ThrowIfCancellationRequested();return ((FoolPrototypeCard)card).RunRoleAction(action,context,play);}
}
public abstract partial class FoolPrototypeCard
{
    private string _roleModuleState="{}";
    [SavedProperty] public string RoleModuleState {get=>_roleModuleState;set{_roleModuleState=value;RestoreRoleGrowth();RestoreSpecialAdjustments();}}
    private EffectDefinition RoleEffect(string name)=>ExecutingEffect is {} current && (current.Template.StartsWith("Role."+name+".",StringComparison.Ordinal) || current.Template=="Hit."+name)?current:
        ActiveEffects.First(e=>e.Template.StartsWith("Role."+name+".",StringComparison.Ordinal));
    private decimal RoleConfiguredValue(string name,string parameter){var effect=RoleEffect(name);return _definition.Effects.Single(e=>e.InstanceId==effect.InstanceId).Numbers[parameter].At(CurrentUpgradeLevel);}
    internal void ForRoleEffects(string name,Action action,string? instanceId=null)
    {foreach(var effect in ActiveEffects.Where(e=>e.Template.StartsWith("Role."+name+".",StringComparison.Ordinal) && (instanceId==null || e.InstanceId==instanceId))){var previous=ExecutingEffect;ExecutingEffect=effect;try{action();}finally{ExecutingEffect=previous;}}}
    internal bool RoleGainsBlock=>ActiveEffects.Any(e=>e.Template=="Role.SovereignBlade.0"?R_SovereignBlade_GetOwnerParryAmount(this)>0:RoleCatalog.Actions.Any(a=>a.Common==null && RoleCatalog.Key(a)==e.Template && a.GrantsBlock));
    internal IEnumerable<string> RoleAssetPaths=>ActiveEffects
        .Where(e=>e.Template.StartsWith("Role.") || e.Template.StartsWith("Hit.") || e.Template=="ShivsHitAll")
        .Select(e=>e.Template=="ShivsHitAll"?"FanOfKnives":e.Template.Split('.')[1]).Distinct()
        .SelectMany(name=>(IEnumerable<string>)AccessTools.Property(RoleCatalog.Native(name).GetType(),"ExtraRunAssetPaths").GetValue(RoleCatalog.Native(name))!);
    private decimal RoleState(string name,string key,decimal initial=0)=>ConfigurationJson.Read<Dictionary<string,decimal>>(RoleModuleState).GetValueOrDefault(RoleEffect(name).InstanceId+"."+key,initial);
    private void SetRoleState(string name,string key,decimal value){var values=ConfigurationJson.Read<Dictionary<string,decimal>>(RoleModuleState);values[RoleEffect(name).InstanceId+"."+key]=value;_roleModuleState=ConfigurationJson.Write(values);}
    private void RestoreRoleGrowth()
    {
        var stored=ConfigurationJson.Read<Dictionary<string,decimal>>(_roleModuleState);
        foreach(var effect in ActiveEffects){
            var growth=effect.Template switch{
                "Role.GeneticAlgorithm.0"=>("Block","_increasedBlock"),"Role.TheScythe.0"=>("Damage","_increasedDamage"),
                "Role.Claw.0"=>("Damage","_extraDamageFromClawPlays"),"Role.Rampage.0"=>("Damage","_extraDamageFromPlays"),
                "Role.Thrash.0" or "Role.KinglyPunch.0"=>("Damage","_extraDamage"),"Role.Maul.0"=>("Damage","_extraDamageFromMaulPlays"),_=>((string?)null,(string?)null)};
            if(growth.Item1!=null && stored.TryGetValue(effect.InstanceId+"."+growth.Item2,out var amount))DynamicVars[effect.InstanceId+"_"+growth.Item1].BaseValue=effect.Numbers[growth.Item1].At(CurrentUpgradeLevel)+amount;
            if(effect.Template=="Role.SovereignBlade.0")foreach(var (key,field) in new[]{("Damage","_currentDamage"),("HitCount","_currentRepeats")})
                if(stored.TryGetValue(effect.InstanceId+"."+field,out var value))DynamicVars[effect.InstanceId+"_"+key].BaseValue=value;
        }
    }
    private DynamicVarSet RoleVars(string name)
    {
        var effect=RoleEffect(name);var set=new DynamicVarSet([]);
        var dictionary=(Dictionary<string,DynamicVar>)AccessTools.Field(typeof(DynamicVarSet),"_vars").GetValue(set)!;
        foreach(var pair in DynamicVars.Where(p=>p.Key.StartsWith(effect.InstanceId+"_",StringComparison.Ordinal)))dictionary[pair.Key[(effect.InstanceId.Length+1)..]]=pair.Value;
        return set;
    }
    private static DynamicVarSet RoleDynamicVarsOf(CardModel card)
    {
        if(card is not FoolPrototypeCard modular)return card.DynamicVars;
        var set=new DynamicVarSet([]);var aliases=(Dictionary<string,DynamicVar>)AccessTools.Field(typeof(DynamicVarSet),"_vars").GetValue(set)!;
        foreach(var value in card.DynamicVars.Values){
            var key=value switch{CalculatedDamageVar=>"CalculatedDamage",OstyDamageVar=>"OstyDamage",DamageVar=>"Damage",_=>null};
            if(key!=null)aliases.TryAdd(key,value);
        }
        if(!aliases.ContainsKey("Damage") && !aliases.ContainsKey("CalculatedDamage")){
            var calculated=modular.ActiveEffects.FirstOrDefault(e=>e.Template is "DamagePerGeneratedSadness" or "DamagePerChoKiCard" or "DamagePerMelodyCard");
            if(calculated!=null)aliases["Damage"]=new DamageVar(ModularPresentation.Calculate(modular,calculated),MegaCrit.Sts2.Core.ValueProps.ValueProp.Move);
        }
        return set;
    }
    internal IEnumerable<DynamicVar> RoleCanonicalVars(EffectDefinition effect)
    {
        var name=effect.Template.Split('.')[1];
        DynamicVar[] values;var previous=ExecutingEffect;ExecutingEffect=effect;
        try{values=RoleCatalog.Variables(RoleCatalog.Actions.Single(a=>RoleCatalog.Key(a)==effect.Template),(IEnumerable<DynamicVar>?)typeof(FoolPrototypeCard).GetProperty("R_"+name+"_Vars",BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(this)??[]).ToArray();}
        finally{ExecutingEffect=previous;}
        var defined=values.Select(v=>v.Name).ToHashSet();
        foreach(var variable in values){
            var parameter=variable.Name;
            var scoped=variable is CalculatedVar calculated?ScopedRoleVar.Create(calculated,effect):variable;
            AccessTools.Field(typeof(DynamicVar),"<Name>k__BackingField").SetValue(scoped,effect.InstanceId+"_"+parameter);
            if(effect.Numbers.TryGetValue(parameter,out var number))scoped.BaseValue=number.At(0);
            yield return scoped;
        }
        foreach(var pair in effect.Numbers.Where(p=>!defined.Contains(p.Key)))yield return new DynamicVar(effect.InstanceId+"_"+pair.Key,pair.Value.At(0));
    }
}

// Native calculated values resolve their dependencies within the owning module's namespace.
[HarmonyPatch]
internal static class RoleCalculatedDependencyPatch
{
    private static IEnumerable<MethodBase> TargetMethods()=>new[]{typeof(CalculatedVar),typeof(CalculatedDamageVar),typeof(CalculatedBlockVar)}
        .SelectMany(t=>t.GetMethods(BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.DeclaredOnly)).Where(m=>m.Name is "GetBaseVar" or "GetExtraVar");
    [HarmonyPrefix] private static bool Prefix(CalculatedVar __instance,MethodBase __originalMethod,ref DynamicVar __result)
    {
        if(AccessTools.Field(typeof(DynamicVar),"_owner").GetValue(__instance) is not FoolPrototypeCard card)return true;
        var effect=card.Definition.Effects.FirstOrDefault(e=>e.Template.StartsWith("Role.") && __instance.Name.StartsWith(e.InstanceId+"_",StringComparison.Ordinal));
        if(effect==null)return true;
        var key=__originalMethod.Name=="GetBaseVar"?"CalculationBase":__instance is CalculatedDamageVar?"ExtraDamage":"CalculationExtra";
        __result=card.DynamicVars[effect.InstanceId+"_"+key];return false;
    }
}
internal static class ScopedRoleVar
{
    internal static CalculatedVar Create(CalculatedVar original,EffectDefinition effect)
    {
        CalculatedVar result=original switch{
            CalculatedDamageVar damage=>new ScopedRoleDamage(damage,effect.InstanceId),
            CalculatedBlockVar block=>new ScopedRoleBlock(block,effect.InstanceId),
            _=>new ScopedRoleCalculation(original.Name,effect.InstanceId)};
        var calc=(Func<CardModel,MegaCrit.Sts2.Core.Entities.Creatures.Creature?,decimal>)AccessTools.Field(typeof(CalculatedVar),"_multiplierCalc").GetValue(original)!;
        result.WithMultiplier((card,target)=>{
            var modular=(FoolPrototypeCard)card;var previous=modular.ExecutingEffect;modular.ExecutingEffect=effect;
            try{return calc(card,target);}finally{modular.ExecutingEffect=previous;}
        });return result;
    }
}
internal sealed class ScopedRoleDamage:CalculatedDamageVar
{
    private readonly string _prefix;
    internal ScopedRoleDamage(CalculatedDamageVar source,string prefix):base(source.Props){_prefix=prefix;if(source.IsFromOsty)FromOsty();}
    protected override DynamicVar GetBaseVar()=>((CardModel)_owner!).DynamicVars[_prefix+"_CalculationBase"];
    protected override DynamicVar GetExtraVar()=>((CardModel)_owner!).DynamicVars[_prefix+"_ExtraDamage"];
}
internal sealed class ScopedRoleBlock(CalculatedBlockVar source,string prefix):CalculatedBlockVar(source.Props)
{
    protected override DynamicVar GetBaseVar()=>((CardModel)_owner!).DynamicVars[prefix+"_CalculationBase"];
    protected override DynamicVar GetExtraVar()=>((CardModel)_owner!).DynamicVars[prefix+"_CalculationExtra"];
}
internal sealed class ScopedRoleCalculation(string name,string prefix):CalculatedVar(name)
{
    protected override DynamicVar GetBaseVar()=>((CardModel)_owner!).DynamicVars[prefix+"_CalculationBase"];
    protected override DynamicVar GetExtraVar()=>((CardModel)_owner!).DynamicVars[prefix+"_CalculationExtra"];
}
