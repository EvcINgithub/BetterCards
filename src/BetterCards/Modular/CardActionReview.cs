using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BetterCards.Modular;

internal static class CardActionReview
{
    // Same target, parameters, choice semantics and game commands (including audiovisual style).
    private static readonly Dictionary<string,string> Aliases = new() {
        ["Role.Undeath.1"]="Role.Anger.1", ["Role.Graveblast.1"]="Role.Hologram.1",
        ["Role.Brand.1"]="Role.BurningPact.0", ["Role.Scavenge.0"]="Role.BurningPact.0",
        ["Role.Brand.0"]="Role.Bloodletting.0", ["Role.DemonicShield.0"]="Role.BloodWall.0",
        ["Role.TheHangedMan.0"]="Role.Hemokinesis.0", ["Role.Offering.0"]="Role.Hemokinesis.0",
        ["Role.Modded.0"]="Role.Capacitor.0", ["Role.TheMagician.0"]="Role.Capacitor.0",
        ["Role.FranticEscape.1"]="Role.Modded.2", ["Role.Glimmer.1"]="Role.PhotonCut.2",
        ["Role.FlashOfSteel.0"]="Role.Neutralize.0", ["Role.Suppress.0"]="Role.Neutralize.0",
        ["Role.SicEm.0"]="Role.Snap.0", ["Hit.ThrummingHatchet"]="Hit.RocketPunch"
    };

    internal static ModularCardDefinition ForDefaults(ModularCardDefinition card, bool use01622Reboot=false) =>
        card with { Effects=card.Effects.SelectMany(e=>Expand(e,use01622Reboot)).ToList() };

    // The chooser can index the old card name against the actions that now implement it.
    internal static string[] WorkshopParts(TemplateSpec spec)
    {
        var sample=new EffectDefinition{InstanceId="sample",Template=spec.Id,Target=spec.Targets.First(),
            Numbers=spec.Parameters.ToDictionary(p=>p.Name,p=>new LevelNumber(p.Minimum))};
        return Expand(sample).Select(e=>e.Template).ToArray();
    }

    private static IEnumerable<EffectDefinition> Expand(EffectDefinition e, bool use01622Reboot=false)
    {
        if(Aliases.TryGetValue(e.Template,out var alias)) return [e with { Template=alias }];
        EffectDefinition Part(string template,string suffix="",string? key=null,LevelNumber? number=null,
            EffectTarget? target=null,EffectTiming timing=EffectTiming.OnPlay) => e with {
                Template=template,InstanceId=e.InstanceId+suffix,Timing=timing,Target=target??e.Target,
                Numbers=key==null ? new() : new(){[key]=number!}
            };
        EffectDefinition Param(string id,string key,string source) => Part(id,key:key,number:e.Numbers[source]);
        EffectDefinition Rule(string id,string? key=null) => Part(id,"Rule",key,key==null?null:e.Numbers[key],EffectTarget.Self,EffectTiming.CardRule);
        EffectDefinition Hit() => e with {Template="Damage", Numbers=new(){["amount"]=e.Numbers["Damage"],["hits"]=new(1)}};
        return e.Template switch {
            "Role.Acrobatics.1" or "Role.Survivor.1" or "Role.DaggerThrow.2" =>
                [Part("History100.Discard",key:"count",number:new(1))],
            "Role.HiddenDaggers.0" => [Param("History100.Discard","count","Cards")],
            "Role.Headbutt.1" => [Part("TopDeckFromDiscard",key:"count",number:new(1))],
            "Role.ThinkingAhead.1" => [Part("Role.PhotonCut.2",key:"PutBack",number:new(1))],
            "Role.LeadingStrike.1" => [Param("GenerateShivsInHand","count","Shivs")],
            "Role.CloakAndDagger.1" or "Role.BladeDance.0" => [Param("GenerateShivsInHand","count","Cards")],
            "Role.Lift.0" or "Role.Rally.0" => [Param("GainBlock","amount","Block")],
            "Role.BelieveInYou.0" => [Param("GainEnergyForAlly","count","Energy")],
            "Role.Adrenaline.0" => [Param("GainEnergy","amount","Energy")],
            "Role.Slimed.0" => [Param("Draw","count","Cards")],
            "Role.Resonance.0" => [Part("RolePower.StrengthPower",key:"amount",number:e.Numbers["StrengthPower"],target:EffectTarget.Self)],
            "Role.Resonance.1" => [Part("RolePower.StrengthPower",key:"amount",number:new(-1),target:EffectTarget.AllEnemies)],
            "Role.Friendship.0" => [Part("RolePower.StrengthPower",key:"amount",number:Negate(e.Numbers["StrengthPower"]),target:EffectTarget.Self)],
            "Role.SharedFate.0" => [Part("RolePower.StrengthPower",key:"amount",number:Negate(e.Numbers["PlayerStrengthLoss"]),target:EffectTarget.Self)],
            "Role.SharedFate.1" => [Part("RolePower.StrengthPower",key:"amount",number:Negate(e.Numbers["EnemyStrengthLoss"]))],
            "Hit.Clash" or "Hit.Pinpoint" => [Hit()],
            "Role.Flatten.0" => [Param("Role.Snap.0","OstyDamage","OstyDamage"),Rule("FreeAfterOstyAttack")],
            "Role.RightHandHand.0" => [Param("Role.Snap.0","OstyDamage","OstyDamage"),Rule("ReturnAfterCostlyPlay","Energy")],
            "Role.BansheesCry.0" => [Hit(),Rule("DiscountPerEtherealPlayed","Energy")],
            "Role.MakeItSo.0" => [Param("Hit.ShiningStrike","Damage","Damage"),Rule("ReturnAfterSkillCount","Cards")],
            "Role.Expose.0" => [Part("RemoveEnemyBlock"),Part("RemoveArtifact","Artifact"),
                Part("RolePower.VulnerablePower","Vulnerable","amount",e.Numbers["Power"])],
            "Role.Reboot.0" when use01622Reboot => [Part("MoveHandToDraw"),Part("ShuffleDrawPile","Shuffle")],
            "Role.Dirge.0" => [Param("SummonPerEnergyX","amount","Summon"),
                Part("SoulsPerEnergyX","Souls","upgradeMode",e.Numbers["upgradeMode"])],
            "Role.Malaise.0" => [Param("StrengthLossPerEnergyX","bonus","upgradeMode"),
                Part("WeakPerEnergyX","Weak","bonus",e.Numbers["upgradeMode"])],
            _ => [e]
        };
    }

    private static LevelNumber Negate(LevelNumber n) => new(-n.Base,-n.PerLevel,-n.Maximum,-n.Minimum);

    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        void Add(string id,EffectTarget target,string text,NumberParameter? parameter=null,bool rule=false)
        {
            registry.Register(new(id,rule?EffectTiming.CardRule:EffectTiming.OnPlay,new HashSet<EffectTarget>{target},
                parameter==null?[]:[parameter],(e,l)=>parameter==null?text:text.Replace("{n}",e.Numbers[parameter.Name].At(l).ToString())));
            if(!rule)executor.Register(id,(e,l,p,c)=>((GameCombatPort)p).RunReviewedAction(e,l,c));
        }
        const EffectTarget self=EffectTarget.Self, enemy=EffectTarget.SelectedEnemy;
        Add("FreeAfterOstyAttack",self,"如果奥斯提本回合攻击过，此牌本回合耗能为0。",rule:true);
        Add("ReturnAfterCostlyPlay",self,"每当你打出耗能至少为{n}点能量的牌，将此牌从弃牌堆返回手牌。",new("Energy",0,999),true);
        Add("DiscountPerEtherealPlayed",self,"本场战斗中每打出过一张虚无牌，此牌的耗能就减少{n}点能量。",new("Energy",0,999),true);
        Add("ReturnAfterSkillCount",self,"本回合每打出{n}张技能牌，将此牌返回手牌。",new("Cards",1,999),true);
        Add("RemoveEnemyBlock",enemy,"移除目标的所有格挡。");
        Add("RemoveArtifact",enemy,"移除目标的所有人工制品。");
        Add("MoveHandToDraw",self,"将所有手牌放入抽牌堆。");
        Add("ShuffleDrawPile",self,"将弃牌堆洗入抽牌堆。");
        Add("SummonPerEnergyX",self,"召唤{n}，重复X次。",new("amount",0,999999));
        Add("SoulsPerEnergyX",self,"将X张灵魂随机加入抽牌堆。",new("upgradeMode",0,1));
        Add("StrengthLossPerEnergyX",enemy,"使目标失去X+{n}点力量。",new("bonus",0,999));
        Add("WeakPerEnergyX",enemy,"给予目标X+{n}层虚弱。",new("bonus",0,999));
    }
}

internal sealed partial class GameCombatPort
{
    // One game-resolved X per play, including modifiers, even if an earlier module changes combat state.
    private int? _reviewedX;
    private int ReviewedX => _reviewedX ??= card.EnergyCost.CostsX ? card.ResolveEnergyXValue() : 0;
    private string? VisualSource => Modular.Definition.Replaces ?? Modular.Definition.SourceCard;

    internal async Task RunReviewedAction(EffectDefinition effect,int level,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        decimal N(string key)=>effect.Numbers[key].At(level);
        async Task Cast()=>await CreatureCmd.TriggerAnim(card.Owner.Creature,"Cast",card.Owner.Character.CastAnimDelay);
        switch(effect.Template){
            case "RemoveEnemyBlock":
                await Cast();
                VfxCmd.PlayOnCreatureCenter(card.Owner.Creature,"vfx/vfx_flying_slash");
                await CreatureCmd.LoseBlock(context,play.Target!,play.Target!.Block,card.Owner.Creature);
                break;
            case "RemoveArtifact":
                if(play.Target!.HasPower<ArtifactPower>())await PowerCmd.Remove<ArtifactPower>(play.Target);
                break;
            case "MoveHandToDraw":
                await Cast();
                foreach(var item in PileType.Hand.GetPile(card.Owner).Cards.ToList())await CardPileCmd.Add(item,PileType.Draw);
                break;
            case "ShuffleDrawPile":
                await CardPileCmd.Shuffle(context,card.Owner);
                break;
            case "SummonPerEnergyX":
                await Cast();
                var repeats=ReviewedX;
                for(var i=0;i<repeats && CanContinue;i++)await OstyCmd.Summon(context,card.Owner,N("amount"),card);
                break;
            case "SoulsPerEnergyX":
                var souls=RoleTokens.CreateSouls(card.Owner,ReviewedX,State);
                if(N("upgradeMode")>0)foreach(var soul in souls)CardCmd.Upgrade(soul);
                CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(souls,PileType.Draw,card.Owner,CardPilePosition.Random));
                break;
            case "StrengthLossPerEnergyX":
                var loss=ReviewedX+N("bonus");
                await Cast();
                await ApplyPower<StrengthPower>(effect.Target,-loss,cancellation);
                break;
            case "WeakPerEnergyX":
                await ApplyPower<WeakPower>(effect.Target,ReviewedX+N("bonus"),cancellation);
                break;
            default: throw new InvalidDataException("未知动作 "+effect.Template);
        }
    }
}
