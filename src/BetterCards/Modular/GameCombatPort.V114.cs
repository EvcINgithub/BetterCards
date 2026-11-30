using BetterCards.Core;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
namespace BetterCards.Modular;
internal sealed partial class GameCombatPort
{
    internal async Task Execute114(EffectDefinition effect,int level,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        decimal N(string key)=>effect.Numbers[key].At(level);int I(string key)=>checked((int)N(key));
        switch(effect.Template)
        {
            case "GenerateFreeFoolShoot":
                for(var i=0;i<I("count")&&CanContinue;i++){
                    var generated=CardFactory.GetDistinctForCombat(card.Owner,ModelDb.CardPool<FoolCardPool>().GetUnlockedCards(card.Owner.UnlockState,card.Owner.RunState.CardMultiplayerConstraint).Where(c=>c.Tags.Contains(CardTag.Shoot)),1,card.Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault();
                    if(generated!=null){generated.SetToFreeThisTurn();await CardPileCmd.AddGeneratedCardToCombat(generated,PileType.Hand,card.Owner);}
                }break;
            case "TransformHandToTheShot":
                var selected=await CardSelectCmd.FromHand(context,card.Owner,new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt,I("count")),null,card);
                foreach(var item in selected){
                    if(!CanContinue)break;
                    var shot=State.CreateCard<BetterCardsFool_113_TheShot>(card.Owner);
                    for(var i=0;i<I("upgrade")&&shot.IsUpgradable;i++)CardCmd.Upgrade(shot);
                    await CardCmd.Transform(item,shot);
                }break;
            case "TransformSadnessToSelf":
            case "TransformSadnessToJoyBatch":
                var sadness=PileType.Hand.GetPile(card.Owner).Cards.OfType<BetterCardsFool_113_Sadness>().ToList();
                if(sadness.Count==0)break;
                sadness.StableShuffle(card.Owner.RunState.Rng.CombatCardSelection);
                var transformations=sadness.Take(I("count")).Select(c=>new CardTransformation(c,effect.Template=="TransformSadnessToSelf"?card.CreateClone():State.CreateCard<BetterCardsFool_113_Joy>(card.Owner))).ToList();
                await CardCmd.Transform(transformations,null);break;
            case "ExhaustSadnessDraw":
                var exhausted=PileType.Hand.GetPile(card.Owner).Cards.OfType<BetterCardsFool_113_Sadness>().ToArray();
                foreach(var item in exhausted){if(!CanContinue)return;await CardCmd.Exhaust(context,item);}
                if(exhausted.Length>0&&CanContinue)await Draw(checked(exhausted.Length*I("perCard")),cancellation);break;
            case "DislodgeAllOwnedArrows":
                if(play.Target==null)break;
                while(CanContinue&&ArrowCmd.CreatureIsImpaledByPlayersArrow(play.Target,card.Owner))await ArrowCmd.DislodgeArrow(play.Target,card.Owner,context,card);
                break;
            case "TopDeckFromDiscard":
                var chosen=await CardSelectCmd.FromCombatPile(context,PileType.Discard.GetPile(card.Owner),card.Owner,new CardSelectorPrefs(Modular.SelectionPrompt,I("count")));
                foreach(var item in chosen)if(CanContinue)await CardPileCmd.Add(item,PileType.Draw,CardPilePosition.Top);break;
            case "ShootThenDraw":
                if(play.Target!=null&&await ArrowCmd.ShootArrowAtTarget(play.Target,card.Owner,ArrowAttack(N("amount")).Targeting(play.Target),context)&&CanContinue)await Draw(I("count"),cancellation);
                break;
            case "DamagePerChoKiCard":
                var count=card.Owner.PlayerCombatState!.AllCards.Count(c=>c.Tags.Contains(CardTag.Cho)||c.Tags.Contains(CardTag.Ki));
                await Damage(effect.Target,N("amount")+N("perCard")*count,1,cancellation);break;
            case "TimberFatalSweep114":
                if(play.Target==null)break;
                await using(var attack=await AttackCommand.CreateContextAsync(State,context,play)){
                    var results=(await CreatureCmd.Damage(context,play.Target,N("amount"),ValueProp.Move,card,play)).ToList();attack.AddHit(results);
                    if(results.Any(r=>r.WasTargetKilled)&&CanContinue){
                        var targets=State.GetOpponentsOf(card.Owner.Creature).Where(c=>c.IsHittable).ToList();
                        attack.AddHit(await CreatureCmd.Damage(context,targets,N("fatalAmount"),ValueProp.Move,card.Owner.Creature,card,play));
                    }
                }break;
            default:throw new InvalidDataException("Missing 0.114 module: "+effect.Template);
        }
    }
}
