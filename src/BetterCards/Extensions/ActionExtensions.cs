using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using BetterCards.Core;
using BetterCards.Modular;

namespace BetterCards.Extensions;

public sealed record ExtensionInfo(string Id, string Name, string Version, int ApiVersion = 1);
public enum ActionValueKind { Number, Damage, Block }
public sealed record ActionValue(string Id, ActionValueKind Kind, Func<ActionValueContext, decimal> Calculate);

/// <summary>V1 supports OnPlay only. Description receives a parameter/result name and returns text containing its value token.</summary>
public sealed record ActionModule(string Id, string Name, IReadOnlySet<EffectTarget> Targets,
    IReadOnlyList<NumberParameter> Parameters, IReadOnlyList<ActionValue> Values,
    Func<Func<string, string>, string> Description,
    Func<ActionExecutionContext, CancellationToken, Task> Execute);

/// <summary>Register once from your ModInitializer, before ModelDb.Init. Registrations are frozen for the process.</summary>
public static class ActionExtensions
{
    public const int ApiVersion = 1;
    private static readonly Dictionary<string, RegisteredAction> Actions = new(StringComparer.Ordinal);
    private static readonly HashSet<string> Owners = new(StringComparer.Ordinal);
    private static bool _sealed;
    internal sealed record RegisteredAction(ExtensionInfo Owner, ExtensionDependency Dependency, ActionModule Module);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Register(ExtensionInfo extension, params ActionModule[] modules)
    {
        if(_sealed)throw new InvalidOperationException("BetterCards 动作注册已结束。请在 ModInitializer 中注册，并重启游戏。");
        ArgumentNullException.ThrowIfNull(extension);ArgumentNullException.ThrowIfNull(modules);
        bool Identifier(string? value)=>value!=null&&Regex.IsMatch(value,@"\A[A-Za-z][A-Za-z0-9_]{0,63}\z");
        if(!Identifier(extension.Id)||string.IsNullOrWhiteSpace(extension.Name)||!Version.TryParse(extension.Version,out _)||extension.ApiVersion!=ApiVersion)
            throw new ArgumentException($"扩展身份、版本无效，或 API 不匹配；当前支持 API {ApiVersion}。");
        if(Owners.Contains(extension.Id)||modules.Length==0)throw new ArgumentException("扩展身份重复，或未提供动作。");
        var pending=new List<ActionModule>();var names=new HashSet<string>(StringComparer.Ordinal);
        foreach(var module in modules){
            if(module==null||!Identifier(module.Id)||!names.Add(module.Id)||string.IsNullOrWhiteSpace(module.Name)||module.Description==null||module.Execute==null||module.Targets==null||module.Targets.Count==0||module.Targets.Any(t=>!Enum.IsDefined(t))||module.Parameters==null||module.Values==null)
                throw new ArgumentException("扩展动作定义无效或重复。");
            var keys=new HashSet<string>(StringComparer.Ordinal);
            foreach(var p in module.Parameters)
                if(p==null||!Identifier(p.Name)||!keys.Add(p.Name)||p.Minimum>p.Maximum||p.DisplayScale<=0||!p.Integer)
                    throw new ArgumentException("扩展参数名称、范围无效；V1 参数须按整数或整百分比编辑。");
            foreach(var v in module.Values)
                if(v==null||!Identifier(v.Id)||!keys.Add(v.Id)||v.Calculate==null||!Enum.IsDefined(v.Kind))throw new ArgumentException("动态数值名称重复、与参数重名或定义无效。");
            // Exercise description references now, before any action is installed.
            string DescribeKey(string key)=>keys.Contains(key)?key:throw new ArgumentException("描述引用了不存在的数值："+key);
            if(string.IsNullOrWhiteSpace(module.Description(DescribeKey)))throw new ArgumentException("动作描述不能为空。");
            pending.Add(module with{Targets=module.Targets.ToHashSet(),Parameters=Array.AsReadOnly(module.Parameters.ToArray()),Values=Array.AsReadOnly(module.Values.ToArray())});
        }
        var assembly=Assembly.GetCallingAssembly();
        if(string.IsNullOrEmpty(assembly.Location))throw new InvalidOperationException("扩展必须由独立 DLL 注册。");
        var dependency=new ExtensionDependency(extension.Id,extension.Version,ApiVersion,Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))));
        foreach(var module in pending)Actions.Add($"Ext.{extension.Id}.{module.Id}",new(extension,dependency,module));
        Owners.Add(extension.Id);
    }

    /// <summary>Create a serializable effect with dependency metadata. Register must have completed first.</summary>
    public static EffectDefinition CreateEffect(string templateId,string instanceId)
    {
        var entry=Get(templateId)??throw new ArgumentException("未注册的扩展动作："+templateId);
        if(!Regex.IsMatch(instanceId,@"\A[A-Za-z][A-Za-z0-9_]*\z"))throw new ArgumentException("动作实例编号无效。");
        return new(){InstanceId=instanceId,Template=templateId,Timing=EffectTiming.OnPlay,Target=entry.Module.Targets.Order().First(),Extension=entry.Dependency,
            Numbers=entry.Module.Parameters.ToDictionary(p=>p.Name,p=>new LevelNumber(Math.Clamp(1m,p.Minimum,p.Maximum)))};
    }

    internal static RegisteredAction? Get(string id)=>Actions.GetValueOrDefault(id);
    internal static IEnumerable<string> NetworkIdentities()=>Actions.Values.Select(a=>a.Dependency).Distinct()
        .OrderBy(d=>d.Id,StringComparer.Ordinal).Select(d=>$"BetterCards扩展:{d.Id}-{d.Version}-API{d.ApiVersion}-{d.Sha256}");
    internal static void Install()
    {
        if(_sealed)return;
        var (registry,executor)=FoolPrototypeCatalog.Modules;
        foreach(var (id,entry) in Actions){
            if(registry.All.Any(s=>s.Id==id)||executor.Supports(id))throw new InvalidOperationException("扩展动作冲突："+id);
        }
        foreach(var (id,entry) in Actions){
            registry.Register(new TemplateSpec(id,EffectTiming.OnPlay,entry.Module.Targets,entry.Module.Parameters,
                (effect,level)=>entry.Module.Name+"："+entry.Module.Description(key=>effect.Numbers.TryGetValue(key,out var n)?n.At(level).ToString(CultureInfo.InvariantCulture):"〈动态"+ValueLabel(entry.Module.Values.Single(v=>v.Id==key).Kind)+"〉")){Extension=entry.Dependency});
            executor.Register(id,(effect,level,port,cancellation)=>port is GameCombatPort game
                ? entry.Module.Execute(game.ExtensionContext(entry.Module,effect,level),cancellation)
                : throw new InvalidOperationException("扩展动作需要游戏战斗上下文。"));
        }
        _sealed=true;
    }
    private static string ValueLabel(ActionValueKind kind)=>kind switch{ActionValueKind.Damage=>"伤害",ActionValueKind.Block=>"格挡",_=>"数值"};
    internal static decimal Calculate(ActionModule module,string id,ActionValueContext context)
    {
        var result=module.Values.Single(v=>v.Id==id).Calculate(context);
        if(result<0||result>int.MaxValue||decimal.Truncate(result)!=result)throw new InvalidDataException($"扩展动作 {module.Id} 的动态数值 {id} 必须是 0～{int.MaxValue} 的整数，实际为 {result}。");
        return result;
    }
}
