using BetterCards.Core;
using BetterCards.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

internal sealed class ExtensionResultVar(EffectDefinition effect,ActionModule module,ActionValue value):DynamicVar(effect.InstanceId+"_"+value.Id,0)
{
    public override void UpdateCardPreview(CardModel card,CardPreviewMode mode,Creature? target,bool runGlobalHooks)
    {
        var result=ActionExtensions.Calculate(module,value.Id,ActionValueContext.Capture(card,effect,card.CurrentUpgradeLevel,target,true));
        BaseValue=result;
        DynamicVar preview=value.Kind switch{
            ActionValueKind.Damage=>new ModuleDamageVar(Name,result,ValueProp.Move,effect),
            ActionValueKind.Block=>new BlockVar(Name,result,ValueProp.Move),
            _=>new DynamicVar(Name,result)};
        preview.UpdateCardPreview(card,mode,target,runGlobalHooks);
        PreviewValue=preview.PreviewValue;EnchantedValue=preview.EnchantedValue;
    }
}

internal sealed partial class GameCombatPort
{
    internal ActionExecutionContext ExtensionContext(ActionModule module,EffectDefinition effect,int level)=>new(module,effect,level,this,card,context,play);
}
