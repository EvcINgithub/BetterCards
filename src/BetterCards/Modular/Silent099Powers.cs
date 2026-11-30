using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

public sealed class BetterCardsSilent_099_BladeOfInkPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    protected override IEnumerable<DynamicVar> CanonicalVars=>[new DynamicVar("StrengthApplied",0)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=>[HoverTipFactory.FromPower<StrengthPower>()];
    public override async Task AfterCardPlayed(PlayerChoiceContext context,CardPlay play)
    {
        if(play.Player!=Owner.Player || play.Card.Type!=CardType.Attack)return;
        var amount=Amount;
        await PowerCmd.Apply<StrengthPower>(context,Owner,amount,Owner,null,silent:true);
        DynamicVars["StrengthApplied"].BaseValue+=amount;
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context,CombatSide side,IEnumerable<Creature> participants)
    {
        if(!participants.Contains(Owner))return;
        await PowerCmd.Apply<StrengthPower>(context,Owner,-DynamicVars["StrengthApplied"].BaseValue,Owner,null,silent:true);
        await PowerCmd.Remove(this);
    }
}

public sealed class BetterCardsSilent_099_OutbreakPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    protected override IEnumerable<DynamicVar> CanonicalVars=>[new DynamicVar("ApplicationsLeft",3)];
    public override int DisplayAmount=>DynamicVars["ApplicationsLeft"].IntValue;
    protected override IEnumerable<IHoverTip> ExtraHoverTips=>[HoverTipFactory.FromPower<PoisonPower>()];
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext context,PowerModel power,decimal amount,Creature? applier,CardModel? source)
    {
        if(power is not PoisonPower || applier!=Owner || amount<=0)return;
        var left=DynamicVars["ApplicationsLeft"];
        left.BaseValue--;
        var trigger=left.BaseValue<=0;
        if(trigger)left.BaseValue=3; // Reset before awaiting; nested callbacks cannot corrupt the counter.
        InvokeDisplayAmountChanged();
        if(trigger)await CreatureCmd.Damage(context,CombatState.HittableEnemies,Amount,ValueProp.Unpowered,Owner);
    }
}

public sealed class BetterCardsSilent_099_WellLaidPlansPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips=>[HoverTipFactory.FromKeyword(CardKeyword.Retain)];
    public override async Task BeforeFlush(PlayerChoiceContext context,Player player)
    {
        if(player!=Owner.Player || Amount<=0)return;
        var prefs=new CardSelectorPrefs(new LocString("powers",Id.Entry+".selectionScreenPrompt"),0,Amount);
        var selected=await CardSelectCmd.FromHand(context,player,prefs,c=>!c.ShouldRetainThisTurn,this);
        foreach(var card in selected)CardCmd.ApplySingleTurnRetain(card);
    }
}

internal static class Silent099Presentation
{
    internal static string? Icon(PowerModel power)=>power switch{
        BetterCardsSilent_099_BladeOfInkPower=>"rage_power",
        BetterCardsSilent_099_OutbreakPower=>"poison_power",
        BetterCardsSilent_099_WellLaidPlansPower=>"well_laid_plans_power",_=>null};
    internal static bool TryText(string key,out string text)
    {
        text="";const string prefix="BETTER_CARDS_SILENT_099_";
        if(!key.StartsWith(prefix,StringComparison.Ordinal))return false;
        var pair=key[prefix.Length..].Split('.');if(pair.Length!=2)return false;
        var (title,description)=pair[0] switch{
            "BLADE_OF_INK_POWER"=>("墨之刃（0.99）","本回合每当你打出攻击牌，获得 {Amount} 点本回合的力量。"),
            "OUTBREAK_POWER"=>("毒性爆发（0.99）","每施加 3 次中毒，对所有敌人造成 {Amount} 点伤害。计数跨回合保留。"),
            "WELL_LAID_PLANS_POWER"=>("计划妥当（0.99）","每回合结束时，选择至多 {Amount} 张手牌保留。"),_ => ("","")};
        if(title=="")return false;
        if(pair[0]=="OUTBREAK_POWER" && pair[1]=="smartDescription"){text=description+" 还需施加 {ApplicationsLeft} 次。";return true;}
        text=pair[1] switch{"title"=>title,"description"=>description,"selectionScreenPrompt"=>"选择至多 {Amount} 张牌保留（0.99）",_=>""};
        return text.Length>0;
    }
}
