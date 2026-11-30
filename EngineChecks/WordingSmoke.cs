using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;

static class WordingSmoke
{
    internal static void Run()
    {
        var checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Reviewed wording: "+why);checks++;}
        var registry=FoolPrototypeCatalog.Modules.Registry;
        foreach(var spec in registry.All){
            foreach(var target in spec.Targets){
                var effect=new EffectDefinition{InstanceId="check",Template=spec.Id,Timing=spec.Timing,Target=target,Numbers=spec.Parameters.ToDictionary(p=>p.Name,p=>new LevelNumber(Math.Max(1,p.Minimum)))};
                var text=spec.Describe(effect,0);
                Check(!string.IsNullOrWhiteSpace(text)&&!text.Contains("9000000"),"Module picker/target "+spec.Id+" "+target);
                if(spec.Id.StartsWith("RolePower.")||spec.Id.StartsWith("Apply.")||spec.Id.StartsWith("ApplySelf."))
                    Check(!System.Text.RegularExpressions.Regex.IsMatch(WordingExport.Plain(text),@"[A-Za-z]{2,}|[{}]"),"Untranslated power grant in picker: "+spec.Id+" "+target+" "+text);
            }
        }
        var previous=ModularRuntime.Profiles.SelectedId;var cfg=ModularRuntime.AllDefaults;
        var fingerprint=RunConfiguration.Start("wording",cfg,registry).Fingerprint;
        var source=cfg.Cards.Single(c=>c.Replaces=="CARD.STRIKE_SILENT");
        var cases=new List<(ModularCardDefinition card,string baseText,string upgradeText)>();
        void Add(string template,EffectTarget target,string first,string upgraded,params (string key,decimal value,decimal growth)[] values){
            var effect=new EffectDefinition{InstanceId="text",Template=template,Target=target,Timing=registry.Get(template).Timing,Numbers=values.ToDictionary(x=>x.key,x=>new LevelNumber(x.value,x.growth))};
            var copy=CustomCards.Copy(source) with{Effects=[effect],Keywords=[],KeywordChanges=[]};cfg.Cards.Add(copy);cases.Add((copy,first,upgraded));
        }
        Add("Damage",EffectTarget.AllEnemies,"造成17点伤害3次","造成22点伤害4次",("amount",17,5),("hits",3,1));
        Add("RolePower.CacophonyPower",EffectTarget.Self,"累计抽33张牌，对随机一名敌人造成77点伤害","累计抽33张牌，对随机一名敌人造成90点伤害",("amount",77,13));
        Add("RolePower.EchoFormPower",EffectTarget.Self,"前3张牌","前4张牌",("amount",3,1));
        Add("ApplySelf.KiVersePower",EffectTarget.Self,"下3张“哇”或“啾”牌","下4张“哇”或“啾”牌",("amount",3,1));
        Add("RolePower.SpinnerPower",EffectTarget.Self,"生成3个玻璃充能球","生成5个玻璃充能球",("amount",3,2));
        Add("BlockPerMelody",EffectTarget.Self,"获得9点格挡，本回合每种不同旋律额外获得2点格挡","获得11点格挡，本回合每种不同旋律额外获得3点格挡",("amount",9,2),("perMelody",2,1));
        Add("DamagePerGeneratedSadness",EffectTarget.SelectedEnemy,"造成11点伤害。本场战斗每生成一张悲伤，额外造成3点伤害","造成13点伤害。本场战斗每生成一张悲伤，额外造成4点伤害",("amount",11,2),("perCard",3,1));
        Add("ShootPerMelody",EffectTarget.SelectedEnemy,"造成8点伤害3次；本回合每种不同旋律增加2次","造成10点伤害4次；本回合每种不同旋律增加3次",("amount",8,2),("hits",3,1),("perMelody",2,1));
        Add("RolePower.LoopPower",EffectTarget.AllEnemies,"使所有敌人获得以下效果：","被动能力3次",("amount",2,1));
        Add("RolePower.HelloWorldPower",EffectTarget.Self,"将2张随机普通牌加入你的手牌","将3张随机普通牌加入你的手牌",("amount",2,1));
        Add("RolePower.ReboundPower",EffectTarget.SelectedAlly,"使选定队友获得以下效果：将你在本回合打出的下2张牌","下3张牌放置到你的抽牌堆顶部",("amount",2,1));
        Add("RolePower.GodByrdPower",EffectTarget.Self,"在你的下个回合开始时，对所有敌人造成30点伤害","对所有敌人造成37点伤害",("amount",30,7));
        Add("RolePower.StrengthPower",EffectTarget.SelectedEnemy,"选定敌人获得2点力量。力量会增加攻击牌造成的伤害","选定敌人获得3点力量",("amount",2,1));
        Add("RolePower.StrengthPower",EffectTarget.AllEnemies,"所有敌人失去2点力量","所有敌人失去3点力量",("amount",-2,-1));
        Add("ApplySelf.AimPower",EffectTarget.Self,"你的下一支箭矢造成2点额外伤害","造成4点额外伤害",("amount",2,2));
        Add("Role.Radiate.0",EffectTarget.AllEnemies,"每获得一点星能","每获得一点星能",("Stars",1,0),("Damage",9,2),("CalculationBase",0,0),("CalculationExtra",1,0));
        var id=ModularRuntime.CreateProfile("描述动态数值检查",cfg);ModularRuntime.SelectProfile(id);
        foreach(var item in cases){
            var card=(FoolPrototypeCard)ModelDb.GetById<CardModel>(ModelId.Deserialize(item.card.Id)).ToMutable();
            var text=WordingExport.Plain(card.GetDescriptionForPile(PileType.None));Check(text.Contains(item.baseText),item.card.Effects[0].Template+" base: "+text);
            card.UpgradeInternal(true);text=WordingExport.Plain(card.GetDescriptionForPile(PileType.None));Check(text.Contains(item.upgradeText),item.card.Effects[0].Template+" upgrade: "+text);
            Check(!text.Contains("当前计算值")&&!text.Contains("永久成长：")&&!text.Contains("9000000"),"Debug suffix leaked");
        }
        var growing=(FoolPrototypeCard)ModularRuntime.Cards.Single(c=>c.Definition.Replaces=="CARD.SHOW_OFF").ToMutable();var effectId=growing.Definition.Effects.Single(e=>e.Template=="GrowingAimOnKill").InstanceId;
        growing.IncreasePermanentGrowth(effectId,9);var grown=WordingExport.Plain(growing.GetDescriptionForPile(PileType.None));
        Check(grown.Contains("获得14点瞄准")&&!grown.Contains("永久成长："),"Permanent growth must be inside main amount: "+grown);
        Check(growing.DynamicVars[effectId+"_amount"].BaseValue==5,"Display growth changed execution amount/double-counted");
        var restored=(FoolPrototypeCard)CardModel.FromSerializable(growing.ToSerializable());Check(WordingExport.Plain(restored.GetDescriptionForPile(PileType.None)).Contains("获得14点瞄准"),"Growth description after reload");
        ModularRuntime.SelectProfile(previous);ModularRuntime.DeleteProfile(id);
        Check(RunConfiguration.Start("wording",ModularRuntime.AllDefaults,registry).Fingerprint==fingerprint,"Wording changed default configuration identity");
        GD.Print($"PASS: {checks} real Godot checks for reviewed module wording, target coverage, edited values, upgrades and permanent growth display.");
    }
}
