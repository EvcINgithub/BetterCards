using BetterCards.Core;
using MegaCrit.Sts2.Core.Entities.Cards;
namespace BetterCards.Modular;
internal static class ArrowTemplates
{
    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        registry.Register(new("ShootArrow",EffectTiming.OnPlay,new HashSet<EffectTarget>{EffectTarget.SelectedEnemy},
            [new("amount",0,int.MaxValue),new("hits",1,999)],(e,l)=>$"射出一支箭，造成 {e.Numbers["amount"].At(l)} 点伤害，共 {e.Numbers["hits"].At(l)} 次。"));
        executor.Register("ShootArrow",(e,l,p,c)=>((GameCombatPort)p).Shoot(e.Numbers["amount"].At(l),(int)e.Numbers["hits"].At(l),c));
    }
}
internal static class ArrowDefinitions
{
    internal static ModularCardDefinition Card(string id,int cost,string rarity,decimal damage,decimal damageGrowth,int hits=1,int hitGrowth=0,List<string>? keywords=null)=>
        EmotionDefinitions.Card(id,id,"Attack",rarity,cost,[new(){InstanceId="shot",Template="ShootArrow",Target=EffectTarget.SelectedEnemy,
            Numbers=new(){["amount"]=new(damage,damageGrowth),["hits"]=new(hits,hitGrowth)}}],keywords) with {Tags=["Shoot"]};
}
public sealed class BetterCardsFool_113_QuickShot() : FoolPrototypeCard(ArrowDefinitions.Card("QUICK_SHOT",0,"Common",10,3));
public sealed class BetterCardsFool_113_DivineShot() : FoolPrototypeCard(ArrowDefinitions.Card("DIVINE_SHOT",0,"Ancient",40,10,keywords:["Retain"]));
public sealed class BetterCardsFool_113_SkyShot() : FoolPrototypeCard(ArrowDefinitions.Card("SKY_SHOT",1,"Rare",30,10,keywords:["Exhaust","Innate"]));
public sealed class BetterCardsFool_113_FoolishShot() : FoolPrototypeCard(ArrowDefinitions.Card("FOOLISH_SHOT",1,"Basic",15,5));
public sealed class BetterCardsFool_113_RapidShot() : FoolPrototypeCard(ArrowDefinitions.Card("RAPID_SHOT",1,"Uncommon",3,0,3,1));
