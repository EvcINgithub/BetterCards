using BetterCards.Core;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

// Separate versioned states keep ordinary 0.114 actions and previously saved profiles intact.
internal static class Roles099Gameplay
{
    internal static readonly Dictionary<string,(string Title,string Text,string Icon)> Texts=new(){
        ["TEAM_TRACKING"]=("跟踪","处于虚弱的敌人受到所有玩家及其宠物的攻击伤害增加 {Amount}%。","tracking_power"),
        ["TEAM_FLANKING"]=("夹击","本回合受到其他玩家及其宠物造成的伤害变为 {Amount} 倍。","flanking_power"),
        ["TEAM_STRANGLE"]=("紧勒","本回合每当任意玩家打出一张牌，失去 {Amount} 点生命。","strangle_power"),
        ["TEAM_HAUNT"]=("纠缠","每当任意玩家打出灵魂，使一名随机敌人失去 {Amount} 点生命。","haunt_power"),
        ["TEAM_SMOKESTACK"]=("烟囱","每当任意玩家生成一张状态牌，对所有敌人造成 {Amount} 点伤害。","smokestack_power"),
        ["TEAM_TRASH_TO_TREASURE"]=("化废为宝","每当任意玩家生成一张状态牌，为你随机生成 {Amount} 个充能球。","trash_to_treasure_power"),
        ["EARLY_MAYHEM"]=("乱战","在你的回合抽牌之前，自动打出抽牌堆顶部的 {Amount} 张牌。","mayhem_power"),
        ["SINGLE_TARGET_TAG_TEAM"]=("双打组合","其他玩家以该敌人为目标打出的下一张单体攻击牌额外生效 {Amount} 次。","tag_team_power"),
        ["RECIPIENT_PILLAR"]=("创世之柱","每当任意玩家为你生成一张卡牌，获得 {Amount} 点格挡。","pillar_of_creation_power"),
        ["FIRST_ATTACK_LETHALITY"]=("致死性","本回合第一张攻击牌的伤害增加 {Amount}%，按旧版出牌记录判断。","lethality_power")
    };
    internal static void Register(ModuleRegistry registry,EffectExecutor executor)
    {
        Add<BetterCardsRoles_099_TeamTrackingPower>("TeamTracking","TEAM_TRACKING",EffectTarget.Self);
        Add<BetterCardsRoles_099_TeamFlankingPower>("TeamFlanking","TEAM_FLANKING",EffectTarget.SelectedEnemy);
        Add<BetterCardsRoles_099_TeamStranglePower>("TeamStrangle","TEAM_STRANGLE",EffectTarget.SelectedEnemy);
        Add<BetterCardsRoles_099_TeamHauntPower>("TeamHaunt","TEAM_HAUNT",EffectTarget.Self);
        Add<BetterCardsRoles_099_TeamSmokestackPower>("TeamSmokestack","TEAM_SMOKESTACK",EffectTarget.Self);
        Add<BetterCardsRoles_099_TeamTrashToTreasurePower>("TeamTrashToTreasure","TEAM_TRASH_TO_TREASURE",EffectTarget.Self);
        Add<BetterCardsRoles_099_EarlyMayhemPower>("EarlyMayhem","EARLY_MAYHEM",EffectTarget.Self);
        Add<BetterCardsRoles_099_SingleTargetTagTeamPower>("SingleTargetTagTeam","SINGLE_TARGET_TAG_TEAM",EffectTarget.SelectedEnemy);
        Add<BetterCardsRoles_099_RecipientPillarPower>("RecipientPillar","RECIPIENT_PILLAR",EffectTarget.Self);
        Add<BetterCardsRoles_099_FirstAttackLethalityPower>("FirstAttackLethality","FIRST_ATTACK_LETHALITY",EffectTarget.Self);
        void Add<T>(string action,string text,EffectTarget target) where T:PowerModel,new()
        {
            var id="Legacy099."+action;
            FoolPowerTemplates.PowerTypes[id]=typeof(T);
            registry.Register(new(id,EffectTiming.OnPlay,new HashSet<EffectTarget>{target},[new("amount",0,999999,false)],
                (e,l)=>Texts[text].Text.Replace("{Amount}",e.Numbers["amount"].At(l).ToString(System.Globalization.CultureInfo.InvariantCulture))));
            executor.Register(id,(e,l,p,c)=>p is GameCombatPort game?game.ApplyPower<T>(e.Target,e.Numbers["amount"].At(l),c):throw new InvalidOperationException("Game adapter required."));
        }
    }
    internal static string? Icon(PowerModel power)=>Texts.GetValueOrDefault(Key(power.Id.Entry)).Icon;
    private static string Key(string id)=>id.Replace("BETTER_CARDS_ROLES_099_","").Replace("_POWER","");
    internal static bool TryText(string key,out string text)
    {
        text="";var parts=key.Split('.');
        if(parts.Length!=2||!key.StartsWith("BETTER_CARDS_ROLES_099_")||!Texts.TryGetValue(Key(parts[0]),out var entry))return false;
        text=parts[1] switch{"title"=>entry.Title+"（0.99）","description" or "smartDescription"=>entry.Text,_=>""};return text.Length>0;
    }
    internal static bool IsPlayerSource(Creature? creature)=>creature?.Player!=null||creature?.PetOwner!=null;
}

public sealed class BetterCardsRoles_099_TeamTrackingPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override decimal ModifyDamageMultiplicative(Creature? target,decimal amount,ValueProp props,Creature? dealer,CardModel? source,CardPlay? play)
        =>props.IsPoweredAttack()&&source!=null&&Roles099Gameplay.IsPlayerSource(dealer)&&target?.HasPower<WeakPower>()==true?1m+Amount/100m:1m;
}
public sealed class BetterCardsRoles_099_TeamFlankingPower:PowerModel
{
    public override PowerType Type=>PowerType.Debuff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override PowerInstanceType InstanceType=>PowerInstanceType.Instanced;
    public override decimal ModifyDamageMultiplicative(Creature? target,decimal amount,ValueProp props,Creature? dealer,CardModel? source,CardPlay? play)
        =>target==Owner&&Roles099Gameplay.IsPlayerSource(dealer)&&dealer!=Applier&&dealer?.PetOwner!=Applier?.Player?Amount:1m;
    public override Task AfterSideTurnEnd(PlayerChoiceContext context,CombatSide side,IEnumerable<Creature> participants)
        =>side==CombatSide.Player?PowerCmd.Remove(this):Task.CompletedTask;
}
public sealed class BetterCardsRoles_099_TeamStranglePower:PowerModel
{
    private sealed class Data {internal readonly Dictionary<CardPlay,int> Amounts=new();}
    public override PowerType Type=>PowerType.Debuff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    protected override object InitInternalData()=>new Data();
    public override Task BeforeCardPlayed(CardPlay play){GetInternalData<Data>().Amounts[play]=Amount;return Task.CompletedTask;}
    public override async Task AfterCardPlayed(PlayerChoiceContext context,CardPlay play)
    {if(GetInternalData<Data>().Amounts.Remove(play,out var amount)&&Owner.IsAlive)await CreatureCmd.Damage(context,new[]{Owner},amount,ValueProp.Unblockable|ValueProp.Unpowered,null,null,null);}
    public override Task AfterSideTurnEnd(PlayerChoiceContext context,CombatSide side,IEnumerable<Creature> participants)
        =>side==CombatSide.Player?PowerCmd.Remove(this):Task.CompletedTask;
}
public sealed class BetterCardsRoles_099_TeamHauntPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override async Task AfterCardPlayed(PlayerChoiceContext context,CardPlay play)
    {
        if(play.Card is not Soul&&!RoleResources.Is(play.Card,"Soul"))return;
        var enemies=CombatState.HittableEnemies;if(enemies.Count==0||Owner.Player is not {} player)return;
        var target=player.RunState.Rng.CombatTargets.NextItem(enemies);if(target==null)return;
        await CreatureCmd.Damage(context,new[]{target},Amount,ValueProp.Unblockable|ValueProp.Unpowered,null,null,null);
    }
}
public sealed class BetterCardsRoles_099_TeamSmokestackPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override async Task AfterCardGeneratedForCombat(CardModel card,Player? creator)
    {if(card.Type==CardType.Status&&creator!=null)await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(),CombatState.HittableEnemies,Amount,ValueProp.Unpowered,Owner);}
}
public sealed class BetterCardsRoles_099_TeamTrashToTreasurePower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override async Task AfterCardGeneratedForCombat(CardModel card,Player? creator)
    {
        if(card.Type!=CardType.Status||creator==null||Owner.Player is not {} player)return;
        for(var i=0;i<Amount;i++)await OrbCmd.Channel(new ThrowingPlayerChoiceContext(),OrbModel.GetRandomOrb(player.RunState.Rng.CombatOrbGeneration).ToMutable(),player);
    }
}
public sealed class BetterCardsRoles_099_EarlyMayhemPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override Task BeforeHandDrawLate(Player player,PlayerChoiceContext context,ICombatState state)
        =>player==Owner.Player?CardPileCmd.AutoPlayFromDrawPile(context,player,Amount,CardPilePosition.Top,forceExhaust:false):Task.CompletedTask;
}
public sealed class BetterCardsRoles_099_SingleTargetTagTeamPower:PowerModel
{
    public override PowerType Type=>PowerType.Debuff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override PowerInstanceType InstanceType=>PowerInstanceType.Instanced;
    public override int DisplayAmount=>1;
    public override int ModifyCardPlayCount(CardModel card,Creature? target,int count)
        =>card.Type==CardType.Attack&&card.Owner.Creature!=Applier&&target==Owner&&card.TargetType==TargetType.AnyEnemy?count+Amount:count;
    public override Task AfterModifyingCardPlayCount(CardModel card)=>PowerCmd.Remove(this);
}
public sealed class BetterCardsRoles_099_RecipientPillarPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override Task AfterCardGeneratedForCombat(CardModel card,Player? creator)
        =>creator!=null&&card.Owner==Owner.Player?CreatureCmd.GainBlock(Owner,Amount,ValueProp.Unpowered,null):Task.CompletedTask;
}
public sealed class BetterCardsRoles_099_FirstAttackLethalityPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override decimal ModifyDamageMultiplicative(Creature? target,decimal amount,ValueProp props,Creature? dealer,CardModel? source,CardPlay? play)
    {
        if(!props.IsPoweredAttack()||source==null||source.Owner.Creature!=Owner)return 1;
        var attacks=CombatManager.Instance.History.CardPlaysStarted.Count(e=>e.HappenedThisTurn(CombatState)&&e.CardPlay.Card.Type==CardType.Attack&&e.CardPlay.Player==Owner.Player);
        return attacks>(source.Pile?.Type==PileType.Play?1:0)?1:1m+Amount/100m;
    }
}
