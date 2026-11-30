using BetterCards.Core;
namespace BetterCards.Modular;
internal static class EmotionTemplates
{
    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        Add("GenerateModularSadness","count",n=>$"将 {n} 张悲伤加入手牌。",(p,n,c)=>p.GenerateEmotion(false,(int)n,c),registry,executor);
        Add("GenerateModularJoy","count",n=>$"将 {n} 张喜悦加入手牌。",(p,n,c)=>p.GenerateEmotion(true,(int)n,c),registry,executor);
        Add("ExhaustModularSadnessForStretch","perCard",n=>$"消耗手牌中的所有悲伤，每张获得 {n} 层伸展。",(p,n,c)=>p.ExhaustSadnessForStretch(n,c),registry,executor);
    }
    private static void Add(string id,string parameter,Func<decimal,string> text,Func<GameCombatPort,decimal,CancellationToken,Task> execute,ModuleRegistry registry,EffectExecutor executor)
    {
        registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self},[new(parameter,0,999)],(e,l)=>text(e.Numbers[parameter].At(l))));
        executor.Register(id,(e,l,p,c)=>execute((GameCombatPort)p,e.Numbers[parameter].At(l),c));
    }
}
