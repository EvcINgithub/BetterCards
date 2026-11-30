using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
namespace BetterCards.Modular;
public sealed class BetterCardsFool_113_ShowOffPower:PowerModel
{
    public override PowerType Type=>PowerType.Buff;
    public override PowerStackType StackType=>PowerStackType.Counter;
    public override PowerInstanceType InstanceType=>PowerInstanceType.Instanced;
    internal FoolPrototypeCard? CardInstance {get;set;}
    internal string EffectId {get;set;}="";
    public override async Task AfterDeath(PlayerChoiceContext context,Creature target,CardModel? source,bool wasRemovalPrevented,float deathAnimLength)
    {
        if(target.Side!=Owner.Side && target.Powers.All(p=>p.ShouldOwnerDeathTriggerFatal())){
            Flash();CardInstance?.IncreasePermanentGrowth(EffectId,Amount);await PowerCmd.Remove(this);
        }
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context,CombatSide side,IEnumerable<Creature> participants)
    {if(participants.Contains(Owner))await PowerCmd.Remove(this);}
}
