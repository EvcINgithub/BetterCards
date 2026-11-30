using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

public sealed class BetterCardsRoles_099_BeaconOfHopePower:PowerModel
{
    private bool _sharing;
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override async Task AfterBlockGained(Creature creature,decimal amount,ValueProp props,CardModel? source)
    {
        if(creature!=Owner||amount<1||CombatState.CurrentSide!=Owner.Side||_sharing)return;
        var shared=amount*0.5m*Amount;if(shared<1)return;
        _sharing=true;
        try{foreach(var ally in CombatState.GetTeammatesOf(Owner).Where(c=>c!=Owner&&c.IsPlayer&&c.IsAlive))await CreatureCmd.GainBlock(ally,shared,ValueProp.Unpowered,null);}
        finally{_sharing=false;}
    }
}

public sealed class BetterCardsRoles_099_DrumOfBattlePower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override async Task BeforeHandDrawLate(Player player,PlayerChoiceContext context,ICombatState state)
    {
        if(player!=Owner.Player)return;
        for(var i=0;i<Amount;i++){
            await CardPileCmd.ShuffleIfNecessary(context,player);
            if(PileType.Draw.GetPile(player).Cards.FirstOrDefault() is {} top)await CardCmd.Exhaust(context,top);
        }
    }
}
public sealed class BetterCardsRoles_099_GrapplePower:PowerModel
{
    public override PowerType Type=>PowerType.Debuff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override PowerInstanceType InstanceType=>PowerInstanceType.Instanced;
    public override async Task AfterBlockGained(Creature creature,decimal amount,ValueProp props,CardModel? source)
    {
        if(creature==Applier&&amount>0&&Owner.IsAlive)
            await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(),Owner,Amount,ValueProp.Unpowered,Owner);
    }
    public override Task AfterSideTurnEnd(PlayerChoiceContext context,CombatSide side,IEnumerable<Creature> participants)=>PowerCmd.Remove(this);
}
public sealed class BetterCardsRoles_099_ArsenalPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override async Task AfterCardPlayed(PlayerChoiceContext context,CardPlay play)
    {
        if(play.Player==Owner.Player&&play.Card.VisualCardPool.IsColorless)
            await PowerCmd.Apply<StrengthPower>(context,Owner,Amount,Owner,null);
    }
}
public sealed class BetterCardsRoles_099_TankPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Single;
    protected override IEnumerable<DynamicVar> CanonicalVars=>[new DynamicVar("Multiplier",2)];
    public override async Task AfterApplied(Creature? applier,CardModel? cardSource)
    {
        foreach(var ally in CombatState.GetTeammatesOf(Owner).Where(c=>c.IsAlive&&c.IsPlayer&&c!=Owner))
            await PowerCmd.Apply<GuardedPower>(new ThrowingPlayerChoiceContext(),ally,1,Owner,null);
    }
    public override async Task AfterRemoved(Creature oldOwner)
    {
        if(oldOwner.CombatState==null)return;
        foreach(var p in oldOwner.CombatState.GetTeammatesOf(oldOwner).SelectMany(c=>c.GetPowerInstances<GuardedPower>()).Where(p=>p.Applier==oldOwner).ToArray())await PowerCmd.Remove(p);
    }
    public override decimal ModifyDamageMultiplicative(Creature? target,decimal amount,ValueProp props,Creature? dealer,CardModel? source,CardPlay? play)
        =>target==Owner&&props.IsPoweredAttack()?DynamicVars["Multiplier"].BaseValue:1;
}
public sealed class BetterCardsRoles_099_ParryPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    // The blade calls this after its attack, before later card modules execute.
    internal Task AfterBladeAttack()=>CreatureCmd.GainBlock(Owner,Amount,ValueProp.Unpowered,null);
}
public sealed class BetterCardsRoles_099_SwordSagePower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    private void AddHits(CardModel card,decimal amount)
    {
        if(card.Owner!=Owner.Player||card is not FoolPrototypeCard modular||!RoleResources.Is(card,"SovereignBlade"))return;
        foreach(var e in modular.ActiveEffects.Where(e=>e.Template=="Role.SovereignBlade.0"))
            modular.ForRoleEffects("SovereignBlade",()=>modular.R_SovereignBlade_SetRepeats(modular.Value(e,"HitCount")+amount),e.InstanceId);
    }
    public override Task AfterPowerAmountChanged(PlayerChoiceContext context,PowerModel power,decimal amount,Creature? applier,CardModel? source)
    {
        if(ReferenceEquals(power,this))foreach(var card in Owner.Player?.PlayerCombatState?.AllCards??[])AddHits(card,amount);
        return Task.CompletedTask;
    }
    public override Task AfterCardEnteredCombat(CardModel card)
    {if(!card.IsClone)AddHits(card,Amount);return Task.CompletedTask;}
    public override Task AfterRemoved(Creature oldOwner)
    {
        foreach(var card in oldOwner.Player?.PlayerCombatState?.AllCards??[]){
            if(card is not FoolPrototypeCard modular||!RoleResources.Is(card,"SovereignBlade"))continue;
            foreach(var e in modular.ActiveEffects.Where(e=>e.Template=="Role.SovereignBlade.0"))
                modular.ForRoleEffects("SovereignBlade",()=>modular.R_SovereignBlade_SetRepeats(modular.Value(e,"HitCount")-Amount),e.InstanceId);
        }
        return Task.CompletedTask;
    }
    public override bool TryModifyEnergyCostInCombat(CardModel card,decimal originalCost,out decimal modifiedCost)
    {
        modifiedCost=originalCost;
        if(card.Owner!=Owner.Player||!RoleResources.Is(card,"SovereignBlade"))return false;
        modifiedCost+=Amount;return true;
    }
}
internal static class Roles099Presentation
{
    internal static string? Icon(PowerModel power)=>power switch{
        BetterCardsRoles_099_BeaconOfHopePower=>"beacon_of_hope_power",
        BetterCardsRoles_099_DrumOfBattlePower=>"dark_embrace_power",BetterCardsRoles_099_GrapplePower=>"vulnerable_power",
        BetterCardsRoles_099_ArsenalPower=>"arsenal_power",BetterCardsRoles_099_ParryPower=>"parry_power",BetterCardsRoles_099_SwordSagePower=>"sword_sage_power",BetterCardsRoles_099_TankPower=>"tank_power",_=>Roles099Gameplay.Icon(power)};
    internal static bool TryText(string key,out string text)
    {
        if(Roles099Gameplay.TryText(key,out text))return true;
        text="";const string prefix="BETTER_CARDS_ROLES_099_";
        if(!key.StartsWith(prefix,StringComparison.Ordinal))return false;
        var parts=key[prefix.Length..].Split('.');if(parts.Length!=2)return false;
        var (title,body)=parts[0] switch{
            "BEACON_OF_HOPE_POWER"=>("希望灯塔（0.99）","你在己方回合每获得格挡，其他玩家获得本次格挡 × 50% × {Amount} 的格挡。"),
            "DRUM_OF_BATTLE_POWER"=>("战鼓（0.99）","在你的回合开始时，消耗抽牌堆顶的 {Amount} 张牌。"),
            "GRAPPLE_POWER"=>("擒拿（0.99）","本回合每当施加者获得格挡，受到 {Amount} 点伤害。"),
            "TANK_POWER"=>("肉盾（0.99）","受到攻击的伤害变为 {Multiplier} 倍，队友受到的攻击伤害减半。"),
            "ARSENAL_POWER"=>("武器库（0.99）","每当你打出无色牌，获得 {Amount} 点力量。"),
            "PARRY_POWER"=>("招架（0.99）","君王之剑攻击后，获得 {Amount} 点格挡。不受敏捷影响。"),
            "SWORD_SAGE_POWER"=>("剑圣（0.99）","君王之剑的费用增加 {Amount}，攻击次数增加 {Amount}。"),_ => ("","")};
        if(parts[0]=="TANK_POWER"&&parts[1]=="description"){text="受到的攻击伤害增加，队友受到的攻击伤害减半。";return true;}
        text=parts[1] switch{"title"=>title,"description" or "smartDescription"=>body,_=>""};return text.Length>0;
    }
}
