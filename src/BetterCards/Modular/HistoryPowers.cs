using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

public sealed class BetterCardsHistory_101_RecipientArsenalPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override async Task AfterCardGeneratedForCombat(CardModel card,Player? creator)
    {if(creator!=null&&card.Owner==Owner.Player)await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(),Owner,Amount,Owner,null);}
}

public sealed class BetterCardsHistory_108_OutbreakPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext context,PowerModel power,decimal amount,Creature? applier,CardModel? source)
    {
        if(power is PoisonPower && applier==Owner && amount>0)
            await CreatureCmd.Damage(context,CombatState.HittableEnemies,Amount,ValueProp.Unpowered,Owner);
    }
}
public sealed class BetterCardsHistory_109_FirstCreationPower:PowerModel
{
    private bool _triggered;
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override Task BeforeSideTurnStart(PlayerChoiceContext context,CombatSide side,IReadOnlyList<Creature> participants,ICombatState state){if(participants.Contains(Owner))_triggered=false;return Task.CompletedTask;}
    public override async Task AfterCardGeneratedForCombat(CardModel card,Player? creator)
    {
        if(creator!=Owner.Player||_triggered)return;
        _triggered=true;await CreatureCmd.GainBlock(Owner,Amount,ValueProp.Unpowered,null);
    }
}
public sealed class BetterCardsHistory_101_SwordSagePower:PowerModel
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
    {if(ReferenceEquals(power,this))foreach(var card in Owner.Player?.PlayerCombatState?.AllCards??[])AddHits(card,amount);return Task.CompletedTask;}
    public override Task AfterCardEnteredCombat(CardModel card){if(!card.IsClone)AddHits(card,Amount);return Task.CompletedTask;}
    public override Task AfterRemoved(Creature oldOwner)
    {foreach(var card in oldOwner.Player?.PlayerCombatState?.AllCards??[])AddHits(card,-Amount);return Task.CompletedTask;}
}
internal static class HistoryPresentation
{
    internal static readonly Dictionary<string,(string Title,string Text,string Icon)> Texts=new(){
        ["BETTER_CARDS_HISTORY_101_RECIPIENT_ARSENAL_POWER"]=("武库（0.101）","每当任意玩家为你生成一张牌，获得 {Amount} 点力量。","arsenal_power"),
        ["BETTER_CARDS_HISTORY_101_SWORD_SAGE_POWER"]=("剑圣（0.101）","君王之剑的攻击次数增加 {Amount}。","sword_sage_power"),
        ["BETTER_CARDS_HISTORY_108_OUTBREAK_POWER"]=("毒性爆发（0.108）","每当你施加中毒，对所有敌人造成 {Amount} 点伤害。","poison_power"),
        ["BETTER_CARDS_HISTORY_109_FIRST_CREATION_POWER"]=("创世之柱（0.109）","每回合首次生成卡牌时，获得 {Amount} 点格挡。","pillar_of_creation_power")
    };
    internal static string? Icon(PowerModel power)=>Texts.GetValueOrDefault(power.Id.Entry).Icon;
    internal static bool TryText(string key,out string text)
    {
        text="";var parts=key.Split('.');if(parts.Length!=2||!Texts.TryGetValue(parts[0],out var value))return false;
        text=parts[1]switch{"title"=>value.Title,"description" or "smartDescription"=>value.Text,_=>""};return text.Length>0;
    }
}
