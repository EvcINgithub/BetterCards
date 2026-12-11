using System.Globalization;
using System.Text.RegularExpressions;
using BetterCards.Core;
namespace BetterCards.Modular;

// Wording only. Parameters, execution, identity and saved configurations remain untouched.
internal static partial class ReviewedModuleText
{
    internal static void Register(ModuleRegistry registry)
    {
        foreach(var spec in registry.All.ToArray()){
            var original=spec.Describe;
            registry.ReplaceDescription(spec.Id,(e,l)=>{
                var text=TryDescribe(e,l,k=>e.Numbers[k].At(l).ToString(CultureInfo.InvariantCulture))??Normalize(original(e,l));
                return text.Length==0?"当前参数下不触发效果。":text;
            });
        }
    }
    internal static string Normalize(string text)
    {
        foreach(var (old,value) in new[]{("模块化悲伤","悲伤"),("模块化喜悦","喜悦"),("延展","拉伸"),("伸展","拉伸"),("音律","旋律"),("绝响之箭","全力射击"),("万事皆好","万事无忧"),("痴愚","傻瓜"),("铸剑","铸造")})text=text.Replace(old,value);
        text=Regex.Replace(text,@"(?<=[\u4e00-\u9fff\d。，；：、])[ \t]+|[ \t]+(?=[\u4e00-\u9fff\d。，；：、])","");
        text=Regex.Replace(text,@"(?m)^ +| +$","");
        text=Regex.Replace(text,@"(?<![。！？；：\n])\r?\n(?=[\u4e00-\u9fff\d\[{])","");
        return Regex.Replace(text,@"^\[0\.99\]\s*","[0.99] ");
    }
    internal static string NormalizeRole(string raw,string id)
    {
        if(id=="Role.Radiate.0")raw=raw.Replace("{Stars:starIcons()}","星能");
        if(id=="Role.Transfigure.0")raw=raw.Replace("1{Energy:energyIcons()}","{Energy:diff()}能量");
        if(id=="Role.KnockoutBlow.0")raw=raw.Replace("{Stars:starIcons()}","{Stars:diff()}星能");
        if(id=="Role.RightHandHand.0")raw=raw.Replace("{Energy:energyIcons()}","{Energy:diff()}能量");
        if(id=="Role.CalculatedGamble.0")raw=raw.Replace(",","，");
        raw=Regex.Replace(raw,@"\{([A-Za-z0-9_]+):energyIcons\(\)\}","{$1:diff()}点能量");
        raw=Regex.Replace(raw,@"\{([A-Za-z0-9_]+):starIcons\(\)\}","{$1:diff()}点星能");
        raw=raw.Replace("{energyPrefix:energyIcons(1)}","能量");
        return Normalize(raw).Replace("丢弃你的所有手牌,","丢弃你的所有手牌，");
    }
    internal static string? TryDescribe(EffectDefinition e,int level,Func<string,string> number,Func<string,decimal>? value=null,bool cardText=false)
    {
        decimal V(string k)=>value?.Invoke(k)??e.Numbers[k].At(level);string N(string k)=>number(k);
        switch(e.Template){
            case "BlockRepeatedPerMelody":
                var repeats=V("hits")==1?"":N("hits")+"次";
                var extra=V("perMelody")==1?"一次":N("perMelody")+"次";
                return $"获得{N("amount")}点格挡{repeats}。每拥有一种旋律，额外获得{extra}。";
            case "ApplySelf.Tune115":return $"每当你获得叽旋律时，获得{N("amount")}点瞄准。";
            case "ApplySelf.KiVerse115":return $"你打出的下{N("amount")}张哇或啾牌会额外打出一次。";
            case "ApplySelf.Yah115":return $"每当你让箭矢松脱时，获得{N("amount")}点能量。";
            case "ApplySelf.ViolentChord115":return $"每当你获得哇旋律时，对随机敌人造成{N("amount")}点伤害。";
            case "GrowingAimOnShotKill":return $"获得{N("amount")}点瞄准。\n如果你的下一次射击击杀敌人，此牌的瞄准永久增加{N("growth")}点。";
        }
        if(e.Template=="SoulsPerEnergyX")return V("upgradeMode")>0?"将X张已升级的灵魂随机加入抽牌堆。":"将X张灵魂随机加入抽牌堆。";
        if(e.Template is "StrengthLossPerEnergyX" or "WeakPerEnergyX"){
            var amount=V("bonus")==0?"X":"X+"+N("bonus");
            return e.Template=="WeakPerEnergyX"?$"给予目标{amount}层虚弱。":$"使目标失去{amount}点力量。";
        }
        if(e.Template=="Role.MyShinies.0"){
            var hits=V("CalculationBase");
            var extra=V("CalculationExtra");
            var damage=N("Damage");
            var baseAttack=hits==1?$"造成{damage}点伤害。":$"命中{N("CalculationBase")}次，每次造成{damage}点伤害。";
            if(extra==0)return baseAttack;
            var gold=N("Gold");
            if(extra==1)return hits==0?$"每拥有{gold}金币，就命中一次，每次造成{damage}点伤害。":baseAttack+$"每拥有{gold}金币，就额外命中一次。";
            var scaled=$"金币数 × {N("CalculationExtra")} ÷ {gold}，向下取整";
            return hits==0?$"每次命中造成{damage}点伤害。命中次数为（{scaled}）。":baseAttack+$"额外命中次数为（{scaled}）。";
        }
        if(ApprovedModuleText.Describe(e,N,V,cardText) is {} approved)return approved;
        if ((e.Template.StartsWith("RolePower.",StringComparison.Ordinal) || e.Template.StartsWith("Apply.",StringComparison.Ordinal)
            || e.Template.StartsWith("ApplySelf.",StringComparison.Ordinal)) && PowerGrantText.Describe(e,V("amount"),N("amount")) is {} powerText)
            return powerText;
        if(e.Template is "Legacy099.Begone" or "Legacy099.Charge" or "Legacy099.SoulToDraw" or "Legacy099.Seance"){
            var cardName=e.Template switch{"Legacy099.Begone"=>"仆从俯冲轰炸","Legacy099.Charge"=>"仆从打击",_=>"灵魂"};
            if(V("upgradeMode")>0)cardName+="+";
            if(e.Template=="Legacy099.SoulToDraw")return "将"+N("count")+"张"+cardName+"加入你的抽牌堆。";
            return "将"+(e.Template=="Legacy099.Begone"?"手牌":"抽牌堆")+"中的"+N("count")+"张牌变化为"+cardName+"。";
        }
        string Hits()=>V("hits")==1?"":V("hits")==2?"两次":N("hits")+"次";
        var isPower=e.Template.StartsWith("RolePower.")||e.Template.StartsWith("Apply.");
        if(isPower&&!Text.ContainsKey(e.Template+"|"+e.Target)){
            var known=Text.Keys.FirstOrDefault(k=>k.StartsWith(e.Template+"|",StringComparison.Ordinal));
            if(known!=null){var originalTarget=Enum.Parse<EffectTarget>(known.Split('|')[1]);
                var who=e.Target switch{EffectTarget.Self=>"自身",EffectTarget.SelectedEnemy=>"选定敌人",EffectTarget.AllEnemies=>"所有敌人",EffectTarget.SelectedAlly=>"选定队友",EffectTarget.AllAllies=>"所有玩家",_=>"随机敌人"};
                return "使"+who+"获得以下效果："+TryDescribe(e with{Target=originalTarget},level,number,value);
            }
        }
        // Singular Chinese wording in the review must not freeze editable stack counts.
        if(e.Numbers.ContainsKey("amount")&&V("amount")!=1){
            var a=N("amount");var plural=e.Template switch{
                "RolePower.FreePowerPower"=>"你打出的下"+a+"张能力牌耗能变为0能量。",
                "RolePower.FreeAttackPower"=>"你打出的下"+a+"张攻击牌耗能变为0能量。",
                "RolePower.FreeSkillPower"=>"你打出的下"+a+"张技能牌耗能变为0能量。",
                "RolePower.VeilpiercerPower"=>"你打出的下"+a+"张虚无牌耗能变为0能量。",
                "RolePower.SignalBoostPower"=>"你打出的下"+a+"张能力牌会额外打出一次。",
                "RolePower.EchoFormPower"=>"你每回合打出的前"+a+"张牌会多打出一次。",
                "RolePower.UnmovablePower"=>"翻倍你每回合前"+a+"次从卡牌中获得的格挡。",
                "RolePower.ConsumingShadowPower"=>"在你的回合结束时，激发你最左侧的充能球"+a+"次。",
                "RolePower.JugglingPower"=>"将你在每回合打出的第三张攻击牌的"+a+"张复制品加入你的手牌。",
                "RolePower.FeralPower"=>"你每回合打出的前"+a+"张耗能为0能量的攻击牌，会放回你的手牌。",
                "RolePower.AggressionPower"=>"在你的回合开始时，将你弃牌堆的"+a+"张随机攻击牌放入你的手牌并将其在本场战斗中升级。",
                "ApplySelf.LostLutePower"=>"每当你获得旋律时，打出你抽牌堆顶的"+a+"张牌。",
                "RolePower.NecroMasteryPower"=>"每当奥斯提失去生命值时，所有敌人失去其"+a+"倍的生命值。",
                "RolePower.ReaperFormPower"=>"每当你的攻击造成伤害时，同时给予其"+a+"倍的灾厄。",
                "RolePower.UnderworldPower"=>"本回合每当其他玩家造成攻击伤害时，给予其"+a+"倍的灾厄。",
                "RolePower.ShadowmeldPower"=>"本回合你获得的格挡值连续翻倍"+a+"次。",
                "RolePower.ShadowStepPower"=>"在下个回合，攻击伤害连续翻倍"+a+"次。",
                "RolePower.SoulboundPower"=>"选择一名队友。每当你生成一张灵魂时，将"+a+"张灵魂加入其抽牌堆。",
                "RolePower.ForbiddenGrimoirePower"=>"在战斗结束时，你可以从你的牌组中选一张牌移除，重复"+a+"次。",
                "RolePower.ReflectPower"=>"在接下来的"+a+"个回合内，将你格挡掉的攻击伤害反弹给攻击者。",
                "RolePower.ColossusPower"=>"在接下来的"+a+"个回合中，有易伤状态的敌人对你造成的伤害降低50%。",
                "RolePower.BlurPower"=>"接下来的"+a+"个回合开始时，你的格挡不会消失。",
                "RolePower.RetainHandPower"=>"接下来的"+a+"个回合保留你的手牌。",
                "ApplySelf.LegacyTune"=>"在你的回合结束时，如果你拥有叽旋律，则你下"+a+"张打出的牌耗能为0。",
                _=>null};
            if(plural!=null)return plural;
        }
        switch(e.Template){
            case "Role.SoulStorm.0":return "造成"+N(cardText?"CalculatedDamage":"CalculationBase")+"点伤害。\n你的消耗牌堆中每有一张带有灵魂标签的牌，伤害增加"+N("ExtraDamage")+"。";
            case "Role.Hang.1":return "本牌具有吊杀标签。使带有吊杀标签的牌对该敌人造成的伤害翻倍。";
            case "Role.Claw.0":return "造成"+N("Damage")+"点伤害。本场战斗中，你所有牌上的爪击动作伤害增加"+N("Increase")+"点。";
            case "Role.Spinner.0":return V("upgradeMode")>0?"生成1个玻璃充能球。":"";
            case "Damage":return (e.Target==EffectTarget.AllEnemies?"对所有敌人":e.Target==EffectTarget.RandomEnemy?"随机对敌人":"")+"造成"+N("amount")+"点伤害"+Hits()+"。";
            case "ShootArrow":return "发射。造成"+N("amount")+"点伤害"+Hits()+"。";
            case "GainBlock":return (e.Target==EffectTarget.SelectedAlly?"使另一名玩家":e.Target==EffectTarget.AllAllies?"所有玩家":"")+"获得"+N("amount")+"点格挡。";
            case "BlockPerMelody":return V("amount")==0?"本回合你每拥有一种旋律，获得"+N("perMelody")+"点格挡。":"获得"+N("amount")+"点格挡，本回合每种不同旋律额外获得"+N("perMelody")+"点格挡。";
            case "DrawPerMelody":return V("amount")==0?"本回合你每拥有一种旋律，抽"+N("perMelody")+"张牌。":"抽"+N("amount")+"张牌，本回合每种不同旋律额外抽"+N("perMelody")+"张牌。";
            case "ApplySelf.HoningPower":return V("amount")==100?"箭矢造成双倍伤害。":"箭矢造成"+N("amount")+"%额外伤害。";
            case "ApplySelf.SimpletonPower":return "在你的回合结束时，打出你手牌中耗能最低的"+(V("amount")==1?"":N("amount")+"张")+"牌。";
            case "ApplySelf.KiVersePower":case "ApplySelf.LegacyKiVerse":return "本回合你打出的下"+(V("amount")==1?"一":N("amount"))+"张"+(e.Template.EndsWith("LegacyKiVerse")?"“哇”、“啾”或“叽”":"“哇”或“啾”")+"牌会被额外打出一次。";
            case "ApplySelf.QuietusPower":return "本回合，你的下一张射击造成"+(V("amount")==2?"双":V("amount")==3?"三":N("amount"))+"倍伤害。";
            case "RolePower.BurstPower":return "在这个回合，你打出的下"+(V("amount")==1?"一":N("amount"))+"张技能牌会被额外打出一次。";
            case "RolePower.LoopPower":return "在你的回合开始时，触发你最右侧充能球的被动能力"+(V("amount")==1?"":N("amount")+"次")+"。";
            case "RolePower.AccelerantPower":return "中毒会多触发"+(V("amount")==1?"一":N("amount"))+"次。";
            case "RolePower.FlankingPower":return V("amount")==2?"一名敌人在本回合受到的来自其他玩家的攻击伤害翻倍。":"一名敌人在本回合受到的来自其他玩家的攻击伤害变为"+N("amount")+"倍。";
            case "TransformHandToTheShot":return "选择你手牌中的"+N("count")+"张牌，将其变化为全力射击"+(V("upgrade")>0?"+":"")+"。";
            case "ExhaustShotsCreateTheShot":return "消耗你所有射击牌并生成一张全力射击"+(V("upgrade")>0?"+":"")+"。";
            case "DamageMultiplyIfImpaled":return "造成"+N("amount")+"点伤害。如果该敌人处于扎穿状态，造成"+(V("multiplier")==2?"双":N("multiplier"))+"倍伤害。";
            case "ApplyLegacyMythicForm":return V("upgraded")==0?"在你的回合开始时，将"+N("amount")+"张随机塔罗牌加入你的手牌。":V("upgraded")>=V("amount")?"在你的回合开始时，将"+N("amount")+"张随机已升级的塔罗牌加入你的手牌。":"在你的回合开始时，将"+N("amount")+"张随机塔罗牌加入你的手牌，其中"+N("upgraded")+"张已升级。";
        }
        if(Text.TryGetValue(e.Template+"|"+e.Target,out var template))return Fill(template);
        return null;
        string Fill(string text)=>Regex.Replace(text,@"\{([A-Za-z][A-Za-z0-9_]*)\}",m=>N(m.Groups[1].Value));
    }
}
