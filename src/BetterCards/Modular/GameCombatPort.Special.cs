using MegaCrit.Sts2.Core.Hooks;
using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BetterCards.Modular;

internal sealed partial class GameCombatPort
{
    private FoolPrototypeCard Modular => (FoolPrototypeCard)card;
    internal async Task ApplyPower<T>(EffectTarget target,decimal amount,CancellationToken cancellation) where T:PowerModel,new()
    {
        if(typeof(T)==typeof(StrengthPower) && target==EffectTarget.Self && Modular.ExecutingEffect?.Template=="RolePower.StrengthPower"){
            if(VisualSource=="CARD.FRIENDSHIP")await CreatureCmd.TriggerAnim(card.Owner.Creature,"PowerUp",card.Owner.Character.PowerUpAnimDelay);
            else if(VisualSource is "CARD.SHARED_FATE" or "CARD.RESONANCE")
                await CreatureCmd.TriggerAnim(card.Owner.Creature,"Cast",card.Owner.Character.CastAnimDelay);
        }
        if (typeof(T)==typeof(WeakPower) && target==EffectTarget.SelectedEnemy &&
            Modular.ExecutingEffect?.Template=="RolePower.WeakPower" &&
            (Modular.Definition.Replaces ?? Modular.Definition.SourceCard) is "CARD.PUTREFY" or "CARD.THE_EMPRESS")
            await CreatureCmd.TriggerAnim(card.Owner.Creature,"Cast",card.Owner.Character.CastAnimDelay);
        var recipients=target switch {
            EffectTarget.Self=>new[]{card.Owner.Creature},
            EffectTarget.SelectedAlly or EffectTarget.SelectedEnemy=>new[]{play.Target!},
            EffectTarget.AllAllies=>Allies().ToArray(),
            EffectTarget.AllEnemies=>State.HittableEnemies.ToArray(),
            _=>throw new InvalidDataException("Invalid power recipient.")};
        foreach(var recipient in recipients){cancellation.ThrowIfCancellationRequested();if(CanContinue && recipient.IsAlive)await PowerCmd.Apply<T>(context,recipient,amount,card.Owner.Creature,card);}
    }
    private async Task SelectToHand(PileType pile, bool shootOnly)
    {
        if(PileType.Hand.GetPile(card.Owner).Cards.Count>=CardPile.MaxCardsInHand)return;
        var selected=await CardSelectCmd.FromCombatPile(context,pile.GetPile(card.Owner),card.Owner,
            new CardSelectorPrefs(Modular.SelectionPrompt,1),c=>!shootOnly || c.Tags.Contains(CardTag.Shoot));
        foreach(var item in selected) if(CanContinue)await CardPileCmd.Add(item,PileType.Hand);
    }
    internal async Task ExecuteSpecial(EffectDefinition effect,int level,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        decimal N(string key)=>effect.Numbers[key].At(level);
        int I(string key)=>checked((int)N(key));
        var target=play.Target;
        var previous=Modular.ExecutingEffect;
        Modular.ExecutingEffect=effect;
        try
        {
            switch(effect.Template)
            {
                case "DamagePerGeneratedSadness":
                    var generated=CombatManager.Instance.History.Entries.OfType<CardGeneratedEntry>().Count(x=>x.Creator==card.Owner && SadnessToken.Is(x.Card));
                    await Damage(effect.Target,N("amount")+N("perCard")*generated,1,cancellation);break;
                case "DamagePerMelodyCard":
                    var melodies=card.Owner.PlayerCombatState!.AllCards.Count(c=>c.Tags.Any(t=>t is CardTag.Wah or CardTag.Cho or CardTag.Ki));
                    await Damage(effect.Target,N("amount")+N("perCard")*melodies,1,cancellation);break;
                case "RetrieveShootIfArrowAvailable":
                    if(ArrowCmd.PlayerHasAnyArrows(card.Owner))await SelectToHand(PileType.Discard,true);break;
                case "RetrieveShootFromDraw":await SelectToHand(PileType.Draw,true);break;
                case "GenerateFreeShoot":
                    for(var i=0;i<I("count") && CanContinue;i++){
                        var created=CardFactory.GetDistinctForCombat(card.Owner,card.Owner.Character.CardPool.GetUnlockedCards(card.Owner.UnlockState,card.Owner.RunState.CardMultiplayerConstraint).Where(c=>c.Tags.Contains(CardTag.Shoot)),1,card.Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault();
                        if(created!=null){created.SetToFreeThisTurn();await CardPileCmd.AddGeneratedCardToCombat(created,PileType.Hand,card.Owner);}
                    }break;
                case "DamageImpaledGainEnergy":
                case "DamageImpaledDraw":
                    var impaled=target!=null && ArrowCmd.CreatureIsImpaledByArrow(target);
                    await Damage(effect.Target,N("amount"),1,cancellation);
                    if(impaled && CanContinue){if(effect.Template=="DamageImpaledDraw")await Draw(I("count"),cancellation);else await GainEnergy(I("energy"),cancellation);}break;
                case "AimPerEnergyX":
                    for(var i=0;i<Modular.EnergyX && CanContinue;i++)await ApplySelfPower<AimPower>(N("amount"),cancellation);break;
                case "AutoplayHandWahKi":
                    var hand=PileType.Hand.GetPile(card.Owner).Cards.Where(c=>c.Tags.Contains(CardTag.Wah)||c.Tags.Contains(CardTag.Ki)).ToList();
                    foreach(var item in hand){if(!CanContinue)break;await CardCmd.AutoPlay(context,item,null);}break;
                case "BlockAgainIfArrowAvailable":
                    var repeats=ArrowCmd.PlayerHasAnyArrows(card.Owner)?2:1;
                    for(var i=0;i<repeats && CanContinue;i++)await GainBlock(EffectTarget.Self,N("amount"),cancellation);break;
                case "BlockPreserveStretch":
                    var stretch=card.Owner.Creature.GetPowerAmount<StretchPower>();
                    await GainBlock(EffectTarget.Self,N("amount"),cancellation);
                    if(stretch>0 && CanContinue)await ApplySelfPower<StretchPower>(stretch,cancellation);break;
                case "ApplyEnnui":
                    var ennui=await PowerCmd.Apply<BetterCardsFool_113_EnnuiPower>(context,card.Owner.Creature,N("amount"),card.Owner.Creature,card);
                    if(ennui!=null)ennui.DynamicVars.Cards.BaseValue+=N("sadness");break;
                case "ExhaustShotsCreateTheShot":
                    var shots=card.Owner.PlayerCombatState!.AllCards.Where(c=>c.Tags.Contains(CardTag.Shoot)&&c.Pile?.Type!=PileType.Exhaust).ToList();
                    foreach(var item in shots){if(!CanContinue)return;await CardCmd.Exhaust(context,item);}
                    if(!CanContinue)return;
                    var ultimate=State.CreateCard<BetterCardsFool_113_TheShot>(card.Owner);
                    for(var i=0;i<I("upgrade") && ultimate.IsUpgradable;i++)CardCmd.Upgrade(ultimate);
                    ultimate.FlorescenceCount=shots.Count;
                    await CardPileCmd.AddGeneratedCardToCombat(ultimate,PileType.Hand,card.Owner);break;
                case "LoseAllMelodies":
                    MelodyCmd.LoseAll(card.Owner);
                    break;
                case "BlockRepeatedPerMelody":
                    var blockGains=I("hits")+I("perMelody")*MelodyCmd.MelodyCount(card.Owner);
                    for(var i=0;i<blockGains && CanContinue;i++)
                        await GainBlock(EffectTarget.Self,N("amount"),cancellation);
                    break;
                case "GiveHandEthereal":
                    if(I("count")==0)break;
                    var prefs=new CardSelectorPrefs(Modular.SelectionPrompt,I("count"));
                    var chosen=await CardSelectCmd.FromHand(context,card.Owner,prefs,
                        c=>!c.GetKeywordsWithSources(KeywordSources.Local).Contains(CardKeyword.Ethereal),card);
                    foreach(var choice in chosen)CardCmd.ApplyKeyword(choice,CardKeyword.Ethereal);
                    break;
                case "GrowingAimOnShotKill":
                    await ApplySelfPower<AimPower>(N("amount")+Modular.GetPermanentGrowth(effect.InstanceId),cancellation);
                    var shot=await PowerCmd.Apply<BetterCardsFool_115_ShowOffPower>(context,card.Owner.Creature,N("growth"),card.Owner.Creature,card);
                    if(shot!=null){shot.CardInstance=Modular;shot.EffectId=effect.InstanceId;}
                    break;
                case "BlockPerMelody":await GainBlock(EffectTarget.Self,N("amount")+N("perMelody")*MelodyCmd.MelodyCount(card.Owner),cancellation);break;
                case "ShootWithAimMultiplier":await Shoot(N("amount"),1,cancellation);break;
                case "ShootWeakVulnerable":
                    if(target!=null && await ArrowCmd.ShootArrowAtTarget(target,card.Owner,ArrowAttack(N("amount")).Targeting(target),context) && target.IsAlive && CanContinue){
                        await ApplyPower<WeakPower>(EffectTarget.SelectedEnemy,N("power"),cancellation);
                        await ApplyPower<VulnerablePower>(EffectTarget.SelectedEnemy,N("power"),cancellation);
                    }break;
                case "ShootAndStretch":
                    if(target==null)return;
                    await ArrowCmd.ShootArrowAtTarget(target,card.Owner,context,card,async()=>{
                        var result=await ArrowAttack(N("amount")).Targeting(target).Execute(context);
                        var amount=result.Results.SelectMany(x=>x).Sum(x=>x.TotalDamage+x.OverkillDamage);
                        if(CanContinue)await ApplySelfPower<StretchPower>(amount,cancellation);
                    });break;
                case "ChooseTopDeckDiscardOthers":
                    var drawPile=PileType.Draw.GetPile(card.Owner);
                    if(drawPile.Cards.Count==0)await CardPileCmd.ShuffleIfNecessary(context,card.Owner);
                    else if(drawPile.Cards.Count<I("count") && PileType.Discard.GetPile(card.Owner).Cards.Any()){
                        var inDraw=drawPile.Cards.ToList();await CardPileCmd.Shuffle(context,card.Owner);
                        await CardPileCmd.Add(inDraw.Where(c=>c.Pile==drawPile).Reverse(),drawPile,CardPilePosition.Top,null,skipVisuals:true);
                    }
                    var top=drawPile.Cards.Take(I("count")).ToList();if(top.Count==0)return;
                    var picked=(await CardSelectCmd.FromCombatPile(context,drawPile,card.Owner,new CardSelectorPrefs(Modular.SelectionPrompt,1),top.Contains)).ToList();
                    foreach(var item in picked)await CardPileCmd.Add(item,PileType.Hand);
                    await CardCmd.Discard(context,top.Except(picked).Where(c=>c.Pile==drawPile));break;
                case "RetainHandAfterWahOrCho":
                    if(MelodyCmd.HasWahMelody(card.Owner)||MelodyCmd.HasChoMelody(card.Owner))await ApplySelfPower<RetainHandPower>(N("amount"),cancellation);break;
                case "ShootPerMelody":await Shoot(N("amount"),I("hits")+I("perMelody")*MelodyCmd.MelodyCount(card.Owner),cancellation);break;
                case "TransformSelfToSadness":if(play.IsLastInSeries)Modular.SetTransformation(SadnessToken.Create(State, card.Owner));break;
                case "ApplyLegacyMythicForm":
                    var mythic=await PowerCmd.Apply<BetterCardsFool_113_MythicFormPower>(context,card.Owner.Creature,N("amount"),card.Owner.Creature,card);
                    if(mythic!=null)mythic.DynamicVars["Upgraded"].BaseValue+=N("upgraded");break;
                case "ImpaledDamageWeakVulnerable":
                    if(target!=null && ArrowCmd.CreatureIsImpaledByArrow(target)){
                        await Damage(effect.Target,N("amount"),1,cancellation);
                        if(target.IsAlive && CanContinue){await ApplyPower<WeakPower>(effect.Target,N("power"),cancellation);await ApplyPower<VulnerablePower>(effect.Target,N("power"),cancellation);}
                    }break;
                case "TransformRandomSadnessToJoy":
                    var sad=PileType.Hand.GetPile(card.Owner).Cards.Where(SadnessToken.Is).ToList();
                    if(sad.Count>0){sad.StableShuffle(card.Owner.RunState.Rng.CombatCardSelection);foreach(var item in sad.Take(I("count")))await CardCmd.Transform(item,State.CreateCard<BetterCardsFool_113_Joy>(card.Owner));}break;
                case "GainArrowSlots":for(var i=0;i<I("count");i++)ArrowCmd.GainArrowSlot(card.Owner);break;
                case "ShootSplashActualDamage":await ShootSplash(N("amount"));break;
                case "DislodgeAndTopDiscard":
                case "DislodgeAndVulnerable":
                case "DislodgeAndDraw":
                    if(target==null || !ArrowCmd.CreatureIsImpaledByPlayersArrow(target,card.Owner))return;
                    while(CanContinue && ArrowCmd.CreatureIsImpaledByPlayersArrow(target,card.Owner))await ArrowCmd.DislodgeArrow(target,card.Owner,context,card);
                    if(!CanContinue)return;
                    if(effect.Template=="DislodgeAndDraw")await Draw(I("count"),cancellation);
                    else if(effect.Template=="DislodgeAndVulnerable")await ApplyPower<VulnerablePower>(effect.Target,N("amount"),cancellation);
                    else{
                        var selected=(await CardSelectCmd.FromCombatPile(context,PileType.Discard.GetPile(card.Owner),card.Owner,new CardSelectorPrefs(Modular.SelectionPrompt,1))).FirstOrDefault();
                        if(selected!=null)await CardPileCmd.Add(selected,PileType.Draw,CardPilePosition.Top);
                    }break;
                case "ShootPerEnergyX":if(Modular.EnergyX>0)await Shoot(N("amount"),Modular.EnergyX,cancellation);break;
                case "DamagePerMelodyHits":await Damage(effect.Target,N("amount"),I("hits")+I("perMelody")*MelodyCmd.MelodyCount(card.Owner),cancellation);break;
                case "GenerateJoyForOtherAllies":
                    foreach(var ally in Allies().Where(x=>x.Player!=card.Owner)){
                        var joys=Enumerable.Range(0,I("count")).Select(_=>(CardModel)State.CreateCard<BetterCardsFool_113_Joy>(ally.Player!)).ToList();
                        await CardPileCmd.AddGeneratedCardsToCombat(joys,PileType.Hand,card.Owner);
                    }break;
                case "GrowingAimOnKill":
                    await ApplySelfPower<AimPower>(N("amount")+Modular.GetPermanentGrowth(effect.InstanceId),cancellation);
                    var show=await PowerCmd.Apply<BetterCardsFool_113_ShowOffPower>(context,card.Owner.Creature,N("growth"),card.Owner.Creature,card);
                    if(show!=null){show.CardInstance=Modular;show.EffectId=effect.InstanceId;}break;
                case "DrawPerMelody":await Draw(I("amount")+I("perMelody")*MelodyCmd.MelodyCount(card.Owner),cancellation);break;
                case "DamageAgainAfterChoOrKi":await Damage(effect.Target,N("amount"),MelodyCmd.HasChoMelody(card.Owner)||MelodyCmd.HasKiMelody(card.Owner)?2:1,cancellation);break;
                case "DamageMultiplyIfImpaled":await Damage(effect.Target,N("amount"),1,cancellation);break;
                case "ShootPerFlorescenceExhaust":await Shoot(N("amount")+N("perCard")*Modular.FlorescenceCount,1,cancellation);break;
                default:throw new InvalidDataException("Missing finite template handler: "+effect.Template);
            }
        }
        finally{Modular.ExecutingEffect=previous;}
    }

    private async Task ShootSplash(decimal amount)
    {
        if(play.Target is not {IsAlive:true} target)return;
        var arrow=await ArrowCmd.TryShootArrow(card.Owner,context,card);if(arrow==null)return;
        await using var attackContext=await AttackCommand.CreateContextAsync(State,context,play);
        await ArrowCmd.ImpaleTarget(target,arrow,async()=>{
            var results=(await CreatureCmd.Damage(context,target,amount,ValueProp.Move|ValueProp.FromArrow,card,play)).ToList();
            attackContext.AddHit(results);
            await PowerCmd.Remove<AimPower>(card.Owner.Creature);
            await PowerCmd.Remove<BetterCardsFool_113_QuietusPower>(card.Owner.Creature);
            await PowerCmd.Remove<QuietusPower>(card.Owner.Creature);
            var first=results.FirstOrDefault();if(first==null)return;
            var others=State.GetTeammatesOf(first.Receiver).Where(c=>c!=target && c.IsHittable).ToList();
            if(others.Count>0 && CanContinue)attackContext.AddHit(await CreatureCmd.Damage(context,others,first.TotalDamage+first.OverkillDamage,ValueProp.Move,card.Owner.Creature,card,play,ModifyDamageHookType.Cap));
        },context,card);
    }
}

