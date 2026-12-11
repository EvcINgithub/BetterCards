using BetterCards.Core;
namespace BetterCards.Modular;

internal static class FoolSpecialTemplates
{
    internal static void Register(ModuleRegistry registry, EffectExecutor executor)
    {
        void Add(string id, string description, string parameters="", EffectTarget target=EffectTarget.Self, EffectTiming timing=EffectTiming.OnPlay)
        {
            var names=parameters.Split(',',StringSplitOptions.RemoveEmptyEntries);
            registry.Register(new(id,timing,new HashSet<EffectTarget>{target},names.Select(n=>new NumberParameter(n,0,int.MaxValue)).ToArray(),
                (e,l)=>names.Aggregate(description,(text,n)=>text.Replace("{"+n+"}",e.Numbers[n].At(l).ToString(System.Globalization.CultureInfo.InvariantCulture)))));
            if(timing==EffectTiming.OnPlay) executor.Register(id,(e,l,p,c)=>p is GameCombatPort port ? port.ExecuteSpecial(e,l,c) : throw new InvalidOperationException("Game adapter required."));
        }
        void Enemy(string id,string text,string parameters="")=>Add(id,text,parameters,EffectTarget.SelectedEnemy);
        void Rule(string id,string text,string parameters="")=>Add(id,text,parameters,timing:EffectTiming.CardRule);
        Enemy("DamagePerGeneratedSadness","造成 {amount} 点伤害。本场战斗每生成一张悲伤，额外造成 {perCard} 点伤害。","amount,perCard");
        Add("RetrieveShootIfArrowAvailable","如果仍有可用箭矢，从弃牌堆选择一张射击牌加入手牌。");
        Enemy("ShootAndStretch","射出一支箭，造成 {amount} 点伤害。获得等同本次伤害（含过量伤害）的延展。","amount");
        Add("GenerateFreeShoot","随机生成 {count} 张射击牌加入手牌，本回合其费用为零。","count");
        Rule("ReturnNextTurnAfterPlay","如果上回合打出过此牌，下回合抽牌前将其返回手牌。");
        Enemy("DamageImpaledGainEnergy","造成 {amount} 点伤害。如果攻击前目标被箭矢刺穿，获得 {energy} 点能量。","amount,energy");
        Add("AimPerEnergyX","每消耗一点能量，获得 {amount} 层瞄准。","amount");
        Add("AutoplayHandWahKi","依次自动打出手牌中所有 Wah 或 Ki 音律牌。");
        Add("BlockAgainIfArrowAvailable","获得 {amount} 点格挡。如果有可用箭矢，再获得一次。","amount");
        Add("BlockPreserveStretch","获得 {amount} 点格挡，并补回本次出牌开始时已有的延展。","amount");
        Rule("ReduceCostAfterWahOrKi","本回合演奏过 Wah 或 Ki 后，此牌费用减少 {amount}。","amount");
        Rule("ReduceCostPerMelody","本回合每演奏一种不同音律，此牌费用减少 {amount}。","amount");
        Add("ApplyEnnui","每回合额外抽 {amount} 张牌，并在抽牌前生成 {sadness} 张悲伤。","amount,sadness");
        Rule("EnergyOnArrowDislodged","此牌拔出你的箭矢时，获得 {amount} 点能量。","amount");
        Add("ExhaustShotsCreateTheShot","消耗战斗中所有未消耗的射击牌，生成绝响之箭。生成牌升级 {upgrade} 次；每张消耗牌增加其伤害。","upgrade");
        registry.Register(new("BlockRepeatedPerMelody",EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self},
            [new("amount",0,int.MaxValue),new("hits",0,999),new("perMelody",0,999)],
            (e,l)=>$"获得{e.Numbers["amount"].At(l)}点格挡{e.Numbers["hits"].At(l)}次，每种旋律额外获得{e.Numbers["perMelody"].At(l)}次。"));
        executor.Register("BlockRepeatedPerMelody",(e,l,p,c)=>((GameCombatPort)p).ExecuteSpecial(e,l,c));
        Add("LoseAllMelodies","失去所有旋律。");
        Add("GiveHandEthereal","选择手牌中的{count}张牌，使其获得虚无。","count");
        Add("GrowingAimOnShotKill","获得{amount}点瞄准。如果你的下一次射击击杀敌人，此牌的瞄准永久增加{growth}点。","amount,growth");
        Add("BlockPerMelody","获得 {amount} 点格挡，本回合每种不同音律额外获得 {perMelody} 点格挡。","amount,perMelody");
        Enemy("ShootWithAimMultiplier","射出一支箭，造成 {amount} 点伤害。瞄准加成乘以 {multiplier}。","amount,multiplier");
        Enemy("ShootWeakVulnerable","射出一支箭，造成 {amount} 点伤害；成功射出后给予目标 {power} 层虚弱与易伤。","amount,power");
        Add("ChooseTopDeckDiscardOthers","查看抽牌堆顶 {count} 张牌，选择一张加入手牌，丢弃其余牌。","count");
        Enemy("DamageImpaledDraw","造成 {amount} 点伤害。如果攻击前目标被箭矢刺穿，抽 {count} 张牌。","amount,count");
        Add("RetainHandAfterWahOrCho","本回合演奏过 Wah 或 Cho 时，获得 {amount} 层保留手牌。","amount");
        Add("RetrieveShootFromDraw","从抽牌堆选择一张射击牌加入手牌。");
        Enemy("ShootPerMelody","射出一支箭，造成 {amount} 点伤害 {hits} 次；本回合每种不同音律增加 {perMelody} 次。","amount,hits,perMelody");
        Add("TransformSelfToSadness","最后一次重复打出后，此牌变为独立的悲伤。");
        Rule("ReturnToHandAfterPlay","本次打出结算若进入弃牌堆，改为加入手牌。");
        Add("ApplyLegacyMythicForm","每回合抽牌前随机生成 {amount} 张塔罗牌，其中 {upgraded} 张升级。","amount,upgraded");
        Enemy("ImpaledDamageWeakVulnerable","如果目标已被箭矢刺穿，造成 {amount} 点伤害，并给予 {power} 层虚弱与易伤。","amount,power");
        Add("TransformRandomSadnessToJoy","将手牌中随机 {count} 张模块化悲伤转化为模块化喜悦。","count");
        Add("GainArrowSlots","获得 {count} 个箭矢槽。","count");
        Enemy("ShootSplashActualDamage","射出一支箭，造成 {amount} 点伤害，并向其他敌人造成等同本次伤害（含过量伤害）的伤害。","amount");
        Enemy("DislodgeAndTopDiscard","拔出目标身上你的所有箭矢，然后从弃牌堆选择一张牌置于抽牌堆顶。没有你的箭矢时无效。");
        Enemy("ShootPerEnergyX","射出一支箭，每消耗一点能量造成一次 {amount} 点伤害。","amount");
        Enemy("DamagePerMelodyHits","造成 {amount} 点伤害 {hits} 次，本回合每种不同音律增加 {perMelody} 次。","amount,hits,perMelody");
        Add("GenerateJoyForOtherAllies","为其他存活队友各生成 {count} 张模块化喜悦。","count",EffectTarget.AllAllies);
        Add("GrowingAimOnKill","获得 {amount} 层瞄准（加上此牌永久成长）。本回合下一次有效击杀使此牌永久增加 {growth} 层瞄准。","amount,growth");
        Add("DrawPerMelody","抽 {amount} 张牌，本回合每种不同音律额外抽 {perMelody} 张。","amount,perMelody");
        Rule("ReturnIfArrowAvailable","打出结算时若仍有可用箭矢，将此牌从弃牌去向改为返回手牌。");
        Enemy("DislodgeAndVulnerable","拔出目标身上你的所有箭矢，然后给予 {amount} 层易伤。没有你的箭矢时无效。","amount");
        Add("DamageAgainAfterChoOrKi","对所有敌人造成 {amount} 点伤害。本回合演奏过 Cho 或 Ki 时攻击两次。","amount",EffectTarget.AllEnemies);
        Enemy("DamageMultiplyIfImpaled","造成 {amount} 点伤害。目标被箭矢刺穿时最终伤害乘以 {multiplier}。","amount,multiplier");
        Add("DamagePerMelodyCard","对所有敌人造成 {amount} 点伤害，战斗牌组中每张音律牌额外增加 {perCard} 点伤害。","amount,perCard",EffectTarget.AllEnemies);
        Rule("ReturnDiscardAfterArrowShot","射出实际箭矢后，如果此牌在弃牌堆，将其返回手牌。");
        Enemy("DislodgeAndDraw","拔出目标身上你的所有箭矢，然后抽 {count} 张牌。没有你的箭矢时无效。","count");
        Enemy("ShootPerFlorescenceExhaust","射出一支箭，造成 {amount} 点伤害，生成此牌时每消耗一张射击牌额外增加 {perCard} 点伤害。","amount,perCard");
    }
}
