using BetterCards.Core;
namespace BetterCards.Modular;
internal static class Fool114Templates
{
    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        void Add(string id,string description,string parameters="",EffectTarget target=EffectTarget.Self)
        {
            var names=parameters.Split(',',StringSplitOptions.RemoveEmptyEntries);
            registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{target},names.Select(n=>new NumberParameter(n,0,int.MaxValue)).ToArray(),
                (e,l)=>names.Aggregate(description,(text,n)=>text.Replace("{"+n+"}",e.Numbers[n].At(l).ToString(System.Globalization.CultureInfo.InvariantCulture)))));
            executor.Register(id,(e,l,p,c)=>p is GameCombatPort port?port.Execute114(e,l,c):throw new InvalidOperationException("Game adapter required."));
        }
        Add("GenerateFreeFoolShoot","随机生成 {count} 张愚者射击牌加入手牌，本回合费用为零。","count");
        Add("TransformHandToTheShot","选择手牌中的 {count} 张牌，变为绝响之箭；生成牌升级 {upgrade} 次。","count,upgrade");
        Add("TransformSadnessToSelf","将手牌中随机 {count} 张模块化悲伤变为此牌的复制。","count");
        Add("ExhaustSadnessDraw","消耗手牌中所有模块化悲伤，每消耗一张抽 {perCard} 张牌。","perCard");
        Add("TransformSadnessToJoyBatch","将手牌中随机 {count} 张模块化悲伤同时变为模块化喜悦。","count");
        Add("DislodgeAllOwnedArrows","拔出目标身上你的所有箭矢。",target:EffectTarget.SelectedEnemy);
        Add("TopDeckFromDiscard","从弃牌堆选择 {count} 张牌放到抽牌堆顶。","count");
        Add("ShootThenDraw","射出一支箭，造成 {amount} 点伤害；成功射出后抽 {count} 张牌。","amount,count",EffectTarget.SelectedEnemy);
        Add("TimberFatalSweep114","造成 {amount} 点伤害。击杀时对所有敌人造成 {fatalAmount} 点伤害；整个动作作为一次攻击结算。","amount,fatalAmount",EffectTarget.SelectedEnemy);
        Add("DamagePerChoKiCard","对所有敌人造成 {amount} 点伤害，战斗牌组中每张 Cho 或 Ki 音律牌额外增加 {perCard} 点伤害。","amount,perCard",EffectTarget.AllEnemies);
    }
}
