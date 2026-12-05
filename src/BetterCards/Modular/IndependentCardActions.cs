using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BetterCards.Modular;

internal static class IndependentCardActions
{
    // The hit executes the same attack command, including its audiovisual effects.
    private static readonly Dictionary<string,string> HitRules = new() {
        ["Bolas"]="ReturnNextTurnAfterPlay", ["ThrummingHatchet"]="ReturnNextTurnAfterPlay",
        ["Bombardment"]="PlayExhaustAtTurnStart", ["HowlFromBeyond"]="PlayExhaustAtTurnEnd",
        ["KinglyKick"]="DiscountWhenDrawn", ["Stomp"]="DiscountPerAttackThisTurn",
        ["Pinpoint"]="DiscountPerSkillThisTurn", ["Midnight"]="DiscountPerExhaustThisCombat",
        ["GrandFinale"]="RequireEmptyDrawPile", ["Clash"]="RequireOnlyAttacksInHand",
        ["RocketPunch"]="DiscountOnStatusGenerated", ["ShiningStrike"]="ReturnToDrawTopAfterPlay"
    };

    internal static void Register(ModuleRegistry registry, EffectExecutor executor)
    {
        foreach (var name in HitRules.Keys) {
            var action = RoleCatalog.Actions.Single(a => a.Name == name && a.Step == 0);
            var target = RoleCatalog.Target(RoleCatalog.Native(name));
            string id = "Hit." + name;
            registry.Register(new(id, EffectTiming.OnPlay, new HashSet<EffectTarget> { target },
                [new("Damage",0,999999999)], (e,l) => (target == EffectTarget.AllEnemies ? "对所有敌人" : "") + $"造成{e.Numbers["Damage"].At(l)}点伤害。"));
            executor.Register(id,(e,l,p,c) => ((GameCombatPort)p).RunIndependentHit(action,c));
        }
        void Rule(string id,string text) =>
            registry.Register(new(id,EffectTiming.CardRule,new HashSet<EffectTarget>{EffectTarget.Self},[],(_,_)=>text));
        Rule("RequireOnlyAttacksInHand","只有当手牌全部为攻击牌时才能打出。");
        Rule("RequireEmptyDrawPile","只有当抽牌堆为空时才能打出。");
        Rule("PlayExhaustAtTurnStart","回合开始时，若此牌在消耗牌堆中，自动打出它。");
        Rule("PlayExhaustAtTurnEnd","回合结束时，若此牌在消耗牌堆中，自动打出它。");
        Rule("PlayDrawTopAtTurnEnd","回合结束时，若此牌在抽牌堆顶，自动打出它。");
        Rule("DiscountWhenDrawn","每当抽到此牌，本场战斗中其能量费用减少1。");
        Rule("DiscountPerAttackThisTurn","你本回合每打出一张攻击牌，此牌本回合的能量费用减少1。");
        Rule("DiscountPerSkillThisTurn","你本回合每打出一张技能牌，此牌本回合的能量费用减少1。");
        Rule("DiscountPerExhaustThisCombat","本场战斗中，任意玩家每消耗一张牌，此牌的能量费用减少1。");
        Rule("DiscountOnStatusGenerated","每当你为自己生成一张状态牌，此牌在下次打出前的能量费用减少1。");
        Rule("ReturnToDrawTopAfterPlay","打出后若将进入弃牌堆，改为放到抽牌堆顶。");
        foreach(var (id,description) in new[]{
            ("DiscountWhenCreatureDies","每当有生物死亡，本场战斗中此牌的能量费用减少{0}。"),
            ("EnergyWhenExhausted","此牌被消耗时，获得{0}点能量。")})
            registry.Register(new(id,EffectTiming.CardRule,new HashSet<EffectTarget>{EffectTarget.Self},
                [new("Energy",0,999)],(e,l)=>string.Format(description,e.Numbers["Energy"].At(l))));
        void Ally(string id,string text,Func<GameCombatPort,int,Task> run) {
            registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.SelectedAlly},
                [new("count",0,999)],(e,l)=>text.Replace("{count}",e.Numbers["count"].At(l).ToString())));
            executor.Register(id,(e,l,p,c)=>run((GameCombatPort)p,(int)e.Numbers["count"].At(l)));
        }
        Ally("DrawForAlly","使选定队友抽{count}张牌。",(p,n)=>p.DrawForAlly(n));
        Ally("GainEnergyForAlly","使选定队友获得{count}点能量。",(p,n)=>p.GainEnergyForAlly(n));
        // Read-only workshop compatibility for configurations created with 0.16.20.
        registry.Register(new("CastWeak",EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.SelectedEnemy},
            [new("amount",0,999999)],(e,l)=>$"给予{e.Numbers["amount"].At(l)}层虚弱。"));
        executor.Register("CastWeak",(e,l,p,c)=>((GameCombatPort)p).CastWeak(e.Numbers["amount"].At(l),c));
        registry.Register(new("ShivsHitAll",EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self},[],
            (_,_)=>"本场战斗中，你的小刀攻击所有敌人。"));
        executor.Register("ShivsHitAll",(_,_,p,c)=>((GameCombatPort)p).ApplySelfPower<FanOfKnivesPower>(1,c));
        FoolPowerTemplates.PowerTypes["ShivsHitAll"]=typeof(FanOfKnivesPower);
        registry.Register(new("GenerateShivsInHand",EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self},
            [new("count",0,999)],(e,l)=>$"将{e.Numbers["count"].At(l)}张小刀加入手牌。"));
        executor.Register("GenerateShivsInHand",(e,l,p,c)=>((GameCombatPort)p).GenerateShivs((int)e.Numbers["count"].At(l),c));
        registry.Register(new("DiscountSelfThisCombat",EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.Self},
            [new("amount",0,999)],(e,l)=>$"本场战斗中，此牌的能量费用减少{e.Numbers["amount"].At(l)}。"));
        executor.Register("DiscountSelfThisCombat",(e,l,p,c)=>((GameCombatPort)p).DiscountSelfThisCombat((int)e.Numbers["amount"].At(l)));
    }

    internal static ModularCardDefinition ForDefaults(ModularCardDefinition card, bool use01620Templates = false)
    {
        if (!card.Effects.Any(e => e.Template.StartsWith("Role.",StringComparison.Ordinal))) return card;
        return card with { Effects=card.Effects.SelectMany(e=>Decompose(e,use01620Templates)).ToList() };
    }

    private static IEnumerable<EffectDefinition> Decompose(EffectDefinition e, bool use01620Templates)
    {
        EffectDefinition Part(string id,string suffix,EffectTarget target,string key,string source) =>
            e with {Template=id,InstanceId=e.InstanceId+suffix,Target=target,Numbers=new(){[key]=e.Numbers[source]}};
        EffectDefinition Rule(string id) => e with {Template=id,InstanceId=e.InstanceId+"Rule",Timing=EffectTiming.CardRule,Target=EffectTarget.Self,Numbers=new()};
        const EffectTarget self = EffectTarget.Self;
        var parts=e.Template.Split('.');
        if(parts.Length==3 && parts[0]=="Role" && parts[2]=="0" && HitRules.TryGetValue(parts[1],out var rule)) {
            yield return Part("Hit."+parts[1],"",e.Target,"Damage","Damage");
            if(parts[1]=="RocketPunch") yield return Part("Draw","Draw",self,"count","Cards");
            if(parts[1]=="ShiningStrike") yield return Part("GainStars","Stars",self,"amount","Stars");
            yield return Rule(rule);
            yield break;
        }
        switch(e.Template) {
            case "Role.FanOfKnives.0":
                yield return e with { Template="ShivsHitAll", Numbers=new() };
                yield return Part("GenerateShivsInHand","Shivs",self,"count","Shivs");
                break;
            case "Role.UpMySleeve.0":
                yield return Part("Role.BladeDance.0","",self,"Cards","Cards");
                yield return e with {InstanceId=e.InstanceId+"Discount",Template="DiscountSelfThisCombat",Numbers=new(){["amount"]=new(1)}};
                break;
            case "Role.ParticleWall.0":
            case "Role.IAmInvincible.0":
                yield return Part("GainBlock","",self,"amount","Block");
                yield return Rule(e.Template=="Role.ParticleWall.0"?"ReturnToHandAfterPlay":"PlayDrawTopAtTurnEnd");
                break;
            case "Role.Melancholy.0":
            case "Role.DrumOfBattle.0":
                var draws=e.Template=="Role.DrumOfBattle.0";
                yield return draws?Part("Draw","",self,"count","Cards"):Part("GainBlock","",self,"amount","Block");
                yield return Rule(draws?"EnergyWhenExhausted":"DiscountWhenCreatureDies") with { Numbers=new(){["Energy"]=e.Numbers["Energy"]} };
                break;
            case "Role.Uppercut.1":
            case "Role.Putrefy.0":
            case "Role.TheEmpress.0":
                var weak = use01620Templates && e.Template!="Role.Uppercut.1" ? "CastWeak" : "RolePower.WeakPower";
                yield return Part(weak,"",e.Target,"amount","Power");
                yield return Part("RolePower.VulnerablePower","Vulnerable",e.Target,"amount","Power");
                break;
            case "Role.Constellation.0":
                yield return Part("DrawForAlly","",e.Target,"count","Cards");
                yield return Part("GainEnergyForAlly","Energy",e.Target,"count","Energy");
                yield return Part("GainBlock","Block",e.Target,"amount","Block");
                break;
            default: yield return e; break;
        }
    }
}

internal sealed partial class GameCombatPort
{
    internal Task RunIndependentHit(RoleAction action,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var source=(FoolPrototypeCard)card;
        return action.Name switch {
            "RocketPunch"=>source.RocketPunchHit(context,play),
            "ShiningStrike"=>source.ShiningStrikeHit(context,play),
            _=>source.RunRoleAction(action,context,play)
        };
    }
    internal async Task DrawForAlly(int count)
    {
        await CreatureCmd.TriggerAnim(card.Owner.Creature,"Cast",card.Owner.Character.CastAnimDelay);
        await CreatureCmd.TriggerAnim(play.Target!,"Cast",card.Owner.Character.CastAnimDelay);
        await CardPileCmd.Draw(context,count,play.Target!.Player!);
    }
    internal Task GainEnergyForAlly(int count)=>PlayerCmd.GainEnergy(count,play.Target!.Player!);
    internal async Task GenerateShivs(int count,CancellationToken cancellation)
    {
        var source=Modular.Definition.Replaces??Modular.Definition.SourceCard;
        var cast=source is "CARD.BLADE_DANCE" or "CARD.UP_MY_SLEEVE";
        if(cast)await CreatureCmd.TriggerAnim(card.Owner.Creature,"Cast",card.Owner.Character.CastAnimDelay);
        for(int i=0;i<count && CanContinue;i++){
            cancellation.ThrowIfCancellationRequested();
            await Shiv.CreateInHand(card.Owner,State);
            if(cast)await Cmd.Wait(0.1f);
            else if(source is "CARD.LEADING_STRIKE" or "CARD.CLOAK_AND_DAGGER")await Cmd.Wait(0.25f);
            else await Cmd.CustomScaledWait(0.1f,0.2f);
        }
    }
    internal Task DiscountSelfThisCombat(int amount)
    {
        card.EnergyCost.AddThisCombat(-amount);
        return Task.CompletedTask;
    }
    internal async Task CastWeak(decimal amount,CancellationToken cancellation)
    {
        await CreatureCmd.TriggerAnim(card.Owner.Creature,"Cast",card.Owner.Character.CastAnimDelay);
        await ApplyPower<WeakPower>(EffectTarget.SelectedEnemy,amount,cancellation);
    }
}
