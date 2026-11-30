using BetterCards.Core;
using MegaCrit.Sts2.Core.Models;

namespace BetterCards.Modular;

internal static class Fool114Catalog
{
    internal static EffectDefinition Effect(string template,EffectTarget target=EffectTarget.Self,params (string Key,LevelNumber Value)[] numbers)
        =>new(){InstanceId="effect1",Template=template,Target=target,Numbers=numbers.ToDictionary(x=>x.Key,x=>x.Value)};
    internal static ModularCardDefinition NewCard(string name,string title,string type,string rarity,int cost,params EffectDefinition[] effects)
        =>new(){Id="CARD.BETTER_CARDS_FOOL_114_"+name,Replaces="CARD."+name,Name=title,CardType=type,Rarity=rarity,Cost=new(cost),VisualPool="Fool",RewardPool="Fool",Effects=effects.ToList()};
    internal static ModularCardDefinition Optimism()=>NewCard("OPTIMISM","乐观","Skill","Rare",1,
        Effect("ExhaustSadnessDraw",EffectTarget.Self,("perCard",new(1)))) with {Keywords=["Exhaust"],KeywordChanges=[new(1,"Exhaust",false)]};
    internal static ModularCardDefinition TwinShot()=>NewCard("TWIN_SHOT","双重射击","Attack","Common",1,
        Effect("ShootArrow",EffectTarget.SelectedEnemy,("amount",new(7,3)),("hits",new(2)))) with {Tags=["Shoot"]};
    internal static CardConfiguration Build(CardConfiguration legacy)
    {
        var cards=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(legacy)).Cards.Where(c=>c.Replaces!="CARD.RAPID_SHOT").ToList();
        cards.Add(Optimism());cards.Add(TwinShot());
        void Change(string name,Func<ModularCardDefinition,ModularCardDefinition> change){var i=cards.FindIndex(c=>c.Replaces=="CARD."+name);cards[i]=change(cards[i]);}
        void Effects(string name,params EffectDefinition[] effects)=>Change(name,c=>c with{Effects=effects.Select((e,i)=>e with{InstanceId="effect"+(i+1)}).ToList()});
        void Number(string name,string template,string parameter,decimal value,decimal growth=0)=>Change(name,c=>{
            var e=c.Effects.Single(e=>e.Template==template);e.Numbers[parameter]=new(value,growth);return c;});
        void Power(string name,string template,decimal amount,decimal growth=0)=>Effects(name,Effect("ApplySelf."+template,EffectTarget.Self,("amount",new(amount,growth))));

        Number("ALL_IS_WELL","ApplySelf.LegacyAllIsWell","amount",4,2);
        Power("ARCHERY","ArcheryPower",6,2);
        Effects("ARROW_STAB",Effect("Damage",EffectTarget.SelectedEnemy,("amount",new(13,2)),("hits",new(1))),Effect("ApplySelf.AimPower",EffectTarget.Self,("amount",new(6,2))));
        Effects("BLOT_OUT_THE_SKY",Effect("GenerateFreeFoolShoot",EffectTarget.Self,("count",new(1))));
        Number("BOUNCE","ApplySelf.StretchPower","amount",8,3);
        Number("CHO_BARBS","GainBlock","amount",8,2);Number("CHO_BARBS","ApplySelf.ChoBarbsPower","amount",2,1);
        Number("CHO_CHORUS","GainBlock","amount",14,4);
        Number("CHO_FIRM","BlockAgainIfArrowAvailable","amount",5,2);
        Number("CHO_READY","GainBlock","amount",7,2);Number("CHO_READY","ApplySelf.AimPower","amount",3,1);
        Power("EXPLOSIVE_ARROWS","ExplosiveArrowsPower",8,3);
        Effects("FLORESCENCE",Effect("TransformHandToTheShot",EffectTarget.Self,("count",new(1)),("upgrade",new(0,1))));
        Effects("GROWTH",Effect("GainBlock",EffectTarget.Self,("amount",new(8,3))),Effect("TransformSadnessToSelf",EffectTarget.Self,("count",new(1))));
        Number("HARMONIC_SHIELD","BlockPerMelody","amount",4,2);Number("HARMONIC_SHIELD","BlockPerMelody","perMelody",4,2);
        Number("HEAVY_SHOT","ShootWithAimMultiplier","amount",16,1);Number("HEAVY_SHOT","ShootWithAimMultiplier","multiplier",3,1);
        Number("HONING","ApplySelf.HoningPower","amount",100);
        Number("JEST","GainBlock","amount",15,4);
        Number("KI_REST","ApplySelf.EnergyNextTurnPower","amount",4,1);
        Power("KI_VERSE","KiVersePower",1,1);
        Power("LULLABY","LullabyPower",12,4);
        Number("MELODIC_SHOT","ShootPerMelody","amount",12,2);
        Power("MYTHIC_FORM","MythicFormPower",1);
        Number("PUNCH_OF_JOY","Damage","amount",14,2);
        Effects("PUNCH_OF_JOY",Effect("Damage",EffectTarget.SelectedEnemy,("amount",new(14,2)),("hits",new(1))),Effect("TransformSadnessToJoyBatch",EffectTarget.Self,("count",new(1,1))));
        Number("QUIVER","GainArrowSlots","count",1);
        Power("QUIETUS","QuietusPower",2,1);
        Effects("RECALL",Effect("DislodgeAllOwnedArrows",EffectTarget.SelectedEnemy));
        Number("REPEAT_SHOT","ShootPerEnergyX","amount",13,3);
        Number("SELF_DEPRECATE","GenerateJoyForOtherAllies","count",1,1);
        Number("SERRATED_ARROWS","ApplySelf.SerratedArrowsPower","amount",50,25);
        Power("SIMPLETON","SimpletonPower",1,1);
        Number("SONG_PATH","ApplySelf.SongPathPower","amount",4,2);
        Number("SORROWFUL_STRIKE","GenerateModularSadness","count",1);
        Effects("THE_SHOT",Effect("ShootArrow",EffectTarget.SelectedEnemy,("amount",new(20,5)),("hits",new(1))));
        Effects("TIMBER",Effect("TimberFatalSweep114",EffectTarget.SelectedEnemy,("amount",new(20,5)),("fatalAmount",new(30,5))));
        Effects("TRICK_SHOT",Effect("ShootThenDraw",EffectTarget.SelectedEnemy,("amount",new(12,2)),("count",new(2,1))));
        Power("TUNE","TunePower",1,1);Power("ENSEMBLE","EnsemblePower",4,1);
        Number("VIOLENT_CHORD","ApplySelf.ViolentChordPower","amount",7,2);
        Number("VITRIOL","GenerateModularSadness","count",2);
        Effects("WAH_CHO_KI",Effect("Damage",EffectTarget.SelectedEnemy,("amount",new(8,2)),("hits",new(1))),Effect("GainBlock",EffectTarget.Self,("amount",new(8,2))),Effect("Draw",EffectTarget.Self,("count",new(1,1))));
        Number("WAH_HAMMER","DamageMultiplyIfImpaled","amount",9,2);
        Effects("WAH_KI",Effect("Damage",EffectTarget.SelectedEnemy,("amount",new(3,1)),("hits",new(2))),Effect("TopDeckFromDiscard",EffectTarget.Self,("count",new(1))));
        Effects("WAH_SYMPHONY",Effect("DamagePerChoKiCard",EffectTarget.AllEnemies,("amount",new(6)),("perCard",new(4,2))));
        // Read immutable metadata from this exact supported game build; all actions above remain modular.
        cards=cards.Select(c=>{
            var native=ModelDb.GetById<CardModel>(ModelId.Deserialize(c.Replaces!));
            var upgraded=native.ToMutable();if(upgraded.IsUpgradable)upgraded.UpgradeInternal(true);
            var keywords=native.Keywords.Select(k=>k.ToString()).ToList();var after=upgraded.Keywords.Select(k=>k.ToString()).ToList();
            return c with {Cost=new(native.EnergyCost.Canonical,upgraded.EnergyCost.GetWithModifiers(MegaCrit.Sts2.Core.Entities.Cards.CostModifiers.None)-native.EnergyCost.Canonical),
                CardType=native.Type.ToString(),Rarity=native.Rarity.ToString(),Tags=native.Tags.Select(t=>t.ToString()).ToList(),
                Keywords=keywords,KeywordChanges=keywords.Except(after).Select(k=>new KeywordChange(1,k,false)).Concat(after.Except(keywords).Select(k=>new KeywordChange(1,k,true))).ToList(),MaximumUpgradeLevel=native.MaxUpgradeLevel};
        }).OrderBy(c=>c.Id,StringComparer.Ordinal).ToList();
        return new(){RuleVersion="0.114",Cards=cards};
    }
}
public sealed class BetterCardsFool_114_Optimism():FoolPrototypeCard(Fool114Catalog.Optimism());
public sealed class BetterCardsFool_114_TwinShot():FoolPrototypeCard(Fool114Catalog.TwinShot());
