using BetterCards.Modular;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models.Powers;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

internal static class CardDescriptionSmoke
{
    internal static async Task Run()
    {
        var failures=new List<string>();
        var views=0;
        var foolViews=0;
        void Check(bool pass,string message){if(!pass)failures.Add(message);}
        ModularRuntime.SelectProfile("builtin-history-115");
        foreach(var canonical in ModularRuntime.Cards){
            var id=canonical.Definition.Replaces;
            var isFool=canonical.Definition.RewardPool=="Fool" || id is "CARD.SADNESS" or "CARD.JOY" or "CARD.THE_SHOT";
            var native=isFool && id!=null?ModelDb.GetById<CardModel>(ModelId.Deserialize(id)).ToMutable():null;
            var card=(FoolPrototypeCard)canonical.ToMutable();
            for(var level=0;level<2;level++){
                if(level>0){
                    if(!card.IsUpgradable)break;
                    card.UpgradeInternal(true);
                }
                var text=card.GetDescriptionForPile(PileType.None);
                var name=card.Definition.Name+"+"+level;
                views++;
                if(native!=null){
                    if(level>0)native.UpgradeInternal(true);
                    foolViews++;
                    var original=native.GetDescriptionForPile(PileType.None);
                    Check(FoolOfficialText.Description(card)!=null,name+" 未找到官方文本");
                    Check(text==original,name+" "+original+" / "+text);
                }
                Check(!text.Contains('{')&&!text.Contains("900000000"),name+" 未解析的变量 "+text);
                if(level==1){
                    foreach(var effect in card.ActiveEffects)
                    foreach(var (key,n) in effect.Numbers){
                        var variable=card.DynamicVars[effect.InstanceId+"_"+key];
                        Check(n.At(1)!=n.At(0)||!variable.WasJustUpgraded,name+" 未变化的参数被标绿 "+key);
                    }
                    if(card.Definition.Replaces=="CARD.TWIN_SHOT")
                        Check(text.Contains("[green]11[/green]")&&!text.Contains("[green]2[/green]"),name+" "+text);
                }
            }
        }
        Check(foolViews==187,"0.115 愚者卡面覆盖不完整 "+foolViews);
        var source=ModularRuntime.Draft.Cards.Single(c=>c.Replaces=="CARD.DISLIKE_YOU");
        var debuff=source.Effects[1];
        var edited=source with{Effects=[source.Effects[0],debuff with{Numbers=new(){["amount"]=new(61,12)}}]};
        var preview=CustomCards.ArtPreview(edited);
        preview.SetWorkshopPreviewLevel(1);
        Check(FoolOfficialText.Description(preview)!=null && WordingExport.Plain(preview.GetDescriptionForPile(PileType.None)).Contains("73%"),"编辑增伤后数值未绑定");
        var removed=CustomCards.ArtPreview(source with{Effects=[source.Effects[0]]});
        Check(FoolOfficialText.Description(removed)==null&&!removed.GetDescriptionForPile(PileType.None).Contains('%'),"已删除的增伤仍在卡面上");
        var draw=ModularRuntime.Draft.Cards.Single(c=>c.Replaces=="CARD.JOY").Effects.Last();
        var added=CustomCards.ArtPreview(source with{Effects=[..source.Effects,draw with{InstanceId="added"}]});
        Check(FoolOfficialText.Description(added)==null&&WordingExport.Plain(added.GetDescriptionForPile(PileType.None)).Contains("抽1张牌"),"新增动作未显示");
        foreach(var type in new[]{"Attack","Skill","Power"}){
            var def=PoolCompatibility.Definitions.First(d=>d.CardType==type);
            var card=ModelDb.GetById<CardModel>(ModelId.Deserialize(def.Id)).ToMutable();
            var text=WordingExport.Plain(card.GetDescriptionForPile(PileType.None));
            Check(text.Contains("抽1张牌")&&text.Contains("消耗")&&text.Contains("虚无")&&!text.Contains("无实际效果"),type+" "+text);
        }
        using(var b=new RoleMechanismSmoke.Battle("description115","Fool")){
            b.Reset();
            string Face(FoolPrototypeCard card){
                foreach(var variable in card.DynamicVars.Values)variable.UpdateCardPreview(card,CardPreviewMode.Normal,b.Enemy,true);
                return WordingExport.Plain(card.GetDescriptionForPile(PileType.Hand));
            }
            var shield=b.Add("HarmonicShield");
            var cadence=b.Add("SteadyCadence");
            var shot=b.Add("MelodicShot");
            await b.Play("WahChoKi");
            Check(Face(shield).Contains("格挡4次"),Face(shield));
            Check(Face(cadence).Contains("抽3张"),Face(cadence));
            Check(Face(shot).Contains("命中4次"),Face(shot));
            var symphony=b.Add("WahSymphony");
            b.Add("ChoChorus");
            var expected=ModularPresentation.Calculate(symphony,symphony.ActiveEffects.Single());
            Check(expected>6&&Face(symphony).Contains($"造成{expected}点伤害"),Face(symphony));
            await b.Play("SteadyCadence");
            Check(Face(shield).Contains("格挡1次")&&Face(cadence).Contains("抽0张"),"失去旋律后预览未刷新");
        }
        using(var b=new RoleMechanismSmoke.Battle("fool-text-115","Fool")){
            for(int level=0;level<=1;level++){
                b.Reset();
                var dislike=b.Add("DislikeYou",PileType.Play);
                var compost=b.Add("Compost",PileType.Play);
                if(level>0){dislike.UpgradeInternal(true);compost.UpgradeInternal(true);}
                var percent=level==0?50:75;
                var face=WordingExport.Plain(dislike.GetDescriptionForPile(PileType.Play));
                Check(face.Contains($"下一次射击中额外受到{percent}%伤害")&&!face.Contains("本回合"),face);
                await b.Play(dislike);
                await b.Play("StrikeFool");
                await b.Enemy.GetPower<DislikeYouPower>()!.AfterSideTurnEnd(b.Context,MegaCrit.Sts2.Core.Combat.CombatSide.Player,[b.Player.Creature]);
                Check(b.Enemy.GetPowerAmount<DislikeYouPower>()==percent,"普通攻击和回合结束不应消耗射击增伤");
                ArrowCmd.GainArrowSlot(b.Player);
                var hp=b.Enemy.CurrentHp;
                await b.Play("TwinShot");
                Check(hp-b.Enemy.CurrentHp==16*(100+percent)/100&&!b.Enemy.HasPower<DislikeYouPower>(),"下一次射击的两次命中均应增伤，随后移除");
                var text=compost.GetDescriptionForPile(PileType.Play);
                Check(text.Split("[img]").Length==level+2,text);
                await b.Play(compost);
                var power=b.Player.Creature.GetPower<CompostPower>()!;
                var energy=b.Player.PlayerCombatState!.Energy;
                await power.AfterDeath(b.Context,b.Player.Creature,null,true,0);
                Check(b.Player.PlayerCombatState.Energy==energy,"避免死亡不应触发堆肥");
                await power.AfterDeath(b.Context,b.Player.Creature,null,false,0);
                Check(b.Player.PlayerCombatState.Energy==energy+1+level,"友方死亡也应触发堆肥");
            }
        }
        foreach(var error in failures)GD.Print("DIFF "+error.Replace("\n","/"));
        if(failures.Count>0)throw new Exception($"{failures.Count} description errors: "+string.Join(" / ",failures.TakeLast(12)));
        GD.Print($"PASS: {views} card descriptions, {foolViews} Fool comparisons, upgrades, fillers, previews, Dislike You and Compost.");
    }
}