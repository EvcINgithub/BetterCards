using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

internal static class CardActionReviewSmoke
{
    private sealed record Entry(string Version,string Key,string Name,string Pool,string Actions,bool Changed);
    internal static async Task Run()
    {
        var selected=ModularRuntime.Profiles.SelectedId;
        var raw=BundledProfileCatalog.Current(false).ToDictionary(p=>p.Id);
        var seen=new HashSet<string>();
        var rows=new List<Entry>();
        var comparisons=0;
        try{
            await CheckIndependentParts();
            foreach(var profile in BundledProfileCatalog.Current().OrderByDescending(p=>p.Name,StringComparer.Ordinal)){
                var priorConfig=raw[profile.Id].Configuration;
                var old=priorConfig with {Cards=priorConfig.Cards.Select(c=>IndependentCardActions.ForDefaults(SplitCardActions.For01619(c))).ToList()};
                var original=old.Cards.ToDictionary(c=>c.Id);
                ModularRuntime.ValidateComplete(profile.Configuration);
                var sample=new List<ModularCardDefinition>();
                foreach(var card in profile.Configuration.Cards){
                    var prior=original[card.Id];
                    var changed=ConfigurationJson.Write(prior.Effects)!=ConfigurationJson.Write(card.Effects);
                    // Include upgrades, X cost, tags and card type in the regression case identity.
                    if(changed && seen.Add(ConfigurationJson.Write(prior)))sample.Add(card);
                    var titles=card.Effects.Select(e=>ModularEditorOverlay.ModuleTitle(FoolPrototypeCatalog.Modules.Registry.Get(e.Template))
                        +"（`"+e.Template+"`）");
                    rows.Add(new(profile.Name.Split(' ')[0],card.Replaces??card.Id,card.Name,card.VisualPool,string.Join(" → ",titles),changed));
                }
                if(sample.Count==0)continue;
                var oldId=ModularRuntime.CreateProfile("复核旧底版",old);
                try{
                    var before=await Outcomes(oldId,sample);
                    var after=await Outcomes(profile.Id,sample);
                    foreach(var (key,expected) in before){
                        if(after[key]!=expected)throw new Exception(profile.Name+" "+key+"\n旧："+expected+"\n新："+after[key]);
                        comparisons++;
                    }
                }finally{ModularRuntime.SelectProfile(selected);ModularRuntime.DeleteProfile(oldId);}
            }
        }finally{ModularRuntime.SelectProfile(selected);}
        var groups=rows.GroupBy(r=>r.Key).ToList();
        var report=new List<string>{"# 内置底版卡牌动作复核（0.16.23）","",
            $"范围包括全部 15 套公开底版，共 {rows.Count} 条卡牌记录。按原牌身份合并后有 {groups.Count} 张，其中 {groups.Count(g=>g.Any(r=>r.Changed))} 张在至少一个版本调整了动作组合。独立新增牌按自身身份统计。",
            "",$"与 0.16.21 对比，实际引擎完成 {comparisons} 组打出结算对照。相同的旧卡牌定义只测试一次；各底版均单独通过配置校验。测试使用本地单人战场。",
            "","同一张牌在不同版本有不同动作时分行列出。表内列出动作及其顺序，独立的参数和升级数值以相应版本底版为准。旧自定义方案保留原定义。",
            "","震荡波逐个敌人施加虚弱和易伤。闪躲翻滚取本次实际获得的格挡。命运之轮在抽牌后才自动打出因弃牌触发的狡黠牌。这些结算保留原有顺序。",
            "","| 卡牌 | 牌池 | 适用底版 | 本次处理 | 工坊动作（按配置顺序） |","|---|---|---|---|---|"};
        foreach(var g in groups.OrderBy(g=>g.First().Pool).ThenBy(g=>g.First().Name,StringComparer.Ordinal))
            foreach(var variant in g.GroupBy(r=>(r.Name,r.Pool,r.Actions,r.Changed))){
                var versions=variant.Select(v=>v.Version).Distinct().OrderBy(v=>int.Parse(v.Split('.')[1])).ToArray();
                report.Add($"| {variant.Key.Name} | {variant.Key.Pool} | {(versions.Length==15?"全部":string.Join("、",versions))} | {(variant.Key.Changed?"复用或拆分":"沿用")} | {(variant.Key.Actions.Length==0?"无动作":variant.Key.Actions.Replace("|","\\|"))} |");
            }
        var path=System.Environment.GetEnvironmentVariable("BETTERCARDS_REVIEW_REPORT");
        if(!string.IsNullOrEmpty(path))System.IO.File.WriteAllLines(path,report);
        GD.Print(report[2]);GD.Print($"PASS: {comparisons} before/after combat comparisons; {seen.Count} distinct changed definitions.");
    }

    private static async Task CheckIndependentParts()
    {
        const string current="builtin-history-114";
        ModularRuntime.SelectProfile(current);
        var config=ModularRuntime.Draft;
        EffectDefinition Part(string source,string id)=>config.Cards.Single(c=>c.Replaces==source).Effects.Single(e=>e.Template==id);
        var souls=Part("CARD.DIRGE","SoulsPerEnergyX") with {Numbers=new(){["upgradeMode"]=new(1)}};
        var rule=Part("CARD.RIGHT_HAND_HAND","ReturnAfterCostlyPlay") with {Numbers=new(){["Energy"]=new(3)}};
        var move=config with {Cards=config.Cards.Select(c=>c.Replaces switch{
            "CARD.DEFEND_IRONCLAD"=>c with {Effects=[Part("CARD.EXPOSE","RemoveArtifact")]},
            "CARD.STRIKE_IRONCLAD"=>c with {XCost=true,Effects=[souls]},
            "CARD.STRIKE_SILENT"=>c with {XCost=true,Effects=[Part("CARD.MALAISE","WeakPerEnergyX")]},
            "CARD.DEFEND_SILENT"=>c with {Effects=[rule]},
            _=>c}).ToList()};
        var id=ModularRuntime.CreateProfile("独立效果移植复核",move);
        try{
            ModularRuntime.SelectProfile(id);
            using var b=new RoleMechanismSmoke.Battle("transfer-reviewed-actions");
            b.Reset();
            await CreatureCmd.GainBlock(b.Enemy,7,MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered,null);
            await PowerCmd.Apply<ArtifactPower>(b.Context,b.Enemy,2,b.Enemy,null);
            await b.Play("DefendIronclad");
            if(b.Enemy.HasPower<ArtifactPower>()||b.Enemy.HasPower<VulnerablePower>()||b.Enemy.Block!=7)throw new Exception("移植清除人工制品");
            var x=b.Add("StrikeIronclad",PileType.Play);
            x.EnergyCost.CapturedXValue=3;
            await b.Play(x);
            var generated=PileType.Draw.GetPile(b.Player).Cards.Where(ModularCardTags.IsSoul).ToList();
            if(generated.Count!=3||generated.Any(c=>!c.IsUpgraded)||b.Player.Osty!=null && b.Player.Osty.CurrentHp>0)
                throw new Exception("移植X张升级灵魂");
            var weak=b.Add("StrikeSilent",PileType.Play);
            weak.EnergyCost.CapturedXValue=3;
            await b.Play(weak);
            if(b.Enemy.GetPowerAmount<WeakPower>()!=3||b.Enemy.HasPower<StrengthPower>())throw new Exception("移植X层虚弱");
            var returned=b.Add("DefendSilent",PileType.Discard);
            CardPlay Play(int cost)=>new(){Card=x,Player=b.Player,Target=b.Enemy,ResultPile=PileType.Discard,
                Resources=new(){EnergySpent=cost,EnergyValue=cost,StarsSpent=0,StarValue=0},IsAutoPlay=false,PlayIndex=0,PlayCount=1};
            await returned.AfterCardPlayedLate(b.Context,Play(2));
            if(returned.Pile?.Type!=PileType.Discard)throw new Exception("费用未达门槛却回手");
            await returned.AfterCardPlayedLate(b.Context,Play(3));
            if(returned.Pile?.Type!=PileType.Hand)throw new Exception("移植回手规则");
            var registry=FoolPrototypeCatalog.Modules.Registry;
            if(!CardActionReview.WorkshopParts(registry.Get("Role.Survivor.1")).SequenceEqual(["History100.Discard"]))
                throw new Exception("弃牌搜索别名");
        }finally{ModularRuntime.SelectProfile(current);ModularRuntime.DeleteProfile(id);}
    }

    private static async Task<Dictionary<string,string>> Outcomes(string profile,IEnumerable<ModularCardDefinition> cards)
    {
        ModularRuntime.SelectProfile(profile);
        var result=new Dictionary<string,string>();
        using var b=new RoleMechanismSmoke.Battle("card-action-review","Necrobinder");
        foreach(var def in cards){
            for(int level=0;level<=(def.MaximumUpgradeLevel==0?0:1);level++){
                try{
                    b.Reset();
                    b.Add("DefendIronclad",PileType.Hand);
                    b.Add("StrikeIronclad",PileType.Draw);
                    b.Add("DefendSilent",PileType.Discard);
                    var card=(FoolPrototypeCard)b.State.CreateCard(ModelDb.GetById<CardModel>(ModelId.Deserialize(def.Id)),b.Player);
                    PileType.Play.GetPile(b.Player).AddInternal(card,silent:true);
                    if(level>0)card.UpgradeInternal(true);
                    if(card.EnergyCost.CostsX)card.EnergyCost.CapturedXValue=3;
                    if(def.Replaces=="CARD.EXPOSE"){
                        await CreatureCmd.GainBlock(b.Enemy,7,MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered,null);
                        await PowerCmd.Apply<ArtifactPower>(b.Context,b.Enemy,2,b.Enemy,null);
                    }
                    var player=b.Player.PlayerCombatState!;
                    var face=WordingExport.Plain(card.GetDescriptionForPile(PileType.Hand));
                    if(face.Contains('{'))throw new Exception("卡面存在未替换的变量："+face);
                    await b.Play(card);
                    string Pile(PileType p)=>string.Join(",",p.GetPile(b.Player).Cards.Select(c=>c.Id.Entry+"+"+c.CurrentUpgradeLevel));
                    result[def.Id+"+"+level]=string.Join("/",b.Enemy.CurrentHp,b.Player.Creature.CurrentHp,
                        b.Enemy.Block,b.Player.Creature.Block,player.Energy,player.Stars,b.Player.Osty?.CurrentHp,
                        card.EnergyCost.GetWithModifiers(CostModifiers.All),Pile(PileType.Draw),Pile(PileType.Discard),Pile(PileType.Hand),Pile(PileType.Exhaust),
                        string.Join(",",b.Enemy.Powers.Concat(b.Player.Creature.Powers).Select(p=>p.Id.Entry+"="+p.Amount)),
                        string.Join(",",player.OrbQueue.Orbs.Select(o=>o.Id.Entry)));
                }catch(Exception ex){throw new Exception(def.Name+"+"+level+" ("+def.Id+")",ex);}
            }
        }
        return result;
    }
}
