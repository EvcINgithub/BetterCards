using BetterCards.Core;

namespace BetterCards.Modular;

internal static class Version115
{
    // Derive a separate preset without mutating the 0.114 baseline used by old share codes.
    internal static CardConfiguration Apply(CardConfiguration original) => original with {
        RuntimeVersion=CardConfiguration.CurrentRuntime, RuleVersion="0.115",
        Cards=original.Cards.Select(Update).ToList()
    };

    private static ModularCardDefinition Update(ModularCardDefinition card)
    {
        ModularCardDefinition Number(string key,int value,int upgrade=0)
        {
            var effects=card.Effects.ToList();
            var effect=effects[0];
            if(!effect.Numbers.ContainsKey(key))throw new InvalidDataException($"0.115 底版缺少参数 {card.Id} / {key}");
            effects[0]=effect with {Numbers=new(effect.Numbers){[key]=new(value,upgrade)}};
            return card with {Effects=effects};
        }

        ModularCardDefinition Power(string name,int value,int upgrade=0) =>
            card with {Effects=[EmotionDefinitions.Effect("power","ApplySelf."+name,"amount",value,upgrade)]};

        switch(card.Replaces){
            case "CARD.ANGUISH":
                card=Number("amount",6,2);
                return Number("perCard",6,2);
            case "CARD.ARROW_STAB":return Number("amount",14,3);
            case "CARD.BLOSSOM_SHOT":return Number("amount",14,4);
            case "CARD.CHO_CHORUS":return Number("amount",10,4) with {Cost=new(2)};
            case "CARD.CODA":return Number("amount",45,15);
            case "CARD.EPIC_RETRIEVAL":return Number("amount",16,5);
            case "CARD.GROWTH":return Number("amount",9,3);
            case "CARD.HARMONIC_SHIELD":
                return card with {Effects=[new(){InstanceId="block",Template="BlockRepeatedPerMelody",
                    Numbers=new(){["amount"]=new(5,2),["hits"]=new(1),["perMelody"]=new(1)}}]};
            case "CARD.HOBBLING_SHOT":return Number("amount",12,2);
            case "CARD.KI_VERSE":return Power("KiVerse115",1,1);
            case "CARD.LOCKED_IN":
                return card with {Cost=new(0),Keywords=["Exhaust"],KeywordChanges=[new(1,"Exhaust",false)]};
            case "CARD.LULLABY":return Number("amount",16,4);
            case "CARD.NAIL":return Number("amount",25,5);
            case "CARD.OPTIMISM":return Number("perCard",1,1) with {Keywords=[],KeywordChanges=[]};
            case "CARD.SHOW_OFF":
                var show=Number("growth",3,1);
                return show with {Effects=[show.Effects[0] with {Template="GrowingAimOnShotKill"}]};
            case "CARD.SIMPLETON":return card with {Cost=new(1)};
            case "CARD.STEADY_CADENCE":
                return card with {Cost=new(0),CardType="Skill",Keywords=["Exhaust"],KeywordChanges=[new(1,"Exhaust",false)],
                    Effects=[card.Effects.Single(e=>e.Template=="DrawPerMelody"),
                        new(){InstanceId="reset",Template="LoseAllMelodies",Target=EffectTarget.Self}]};
            case "CARD.TIMBER":return Number("amount",22,5);
            case "CARD.TRICK_SHOT":return Number("amount",13,2);
            case "CARD.TUNE":return Power("Tune115",8,3) with {Cost=new(2)};
            case "CARD.TWIN_SHOT":return Number("amount",8,3);
            case "CARD.VIOLENT_CHORD":return Power("ViolentChord115",7,2) with {Cost=new(0)};
            case "CARD.YAH":return Power("Yah115",1) with {Cost=new(1,-1)};
            case "CARD.BLIGHT_STRIKE":return Number("Damage",9,2);
            case "CARD.DEATH_MARCH":return Number("CalculationBase",4,2) with {Cost=new(0)};
            case "CARD.FEAR":
                return card with {CardType="Skill",Effects=[new(){InstanceId="vulnerable",Template="RolePower.VulnerablePower",
                    Target=EffectTarget.SelectedEnemy,Numbers=new(){["amount"]=new(2,1)}}]};
            case "CARD.SCULPTING_STRIKE":
                return card with {Effects=[card.Effects[0],EmotionDefinitions.Effect("ethereal","GiveHandEthereal","count",1,1)]};
            case "CARD.SOW":return Number("amount",12,4) with {Cost=new(2)};
            default:return card;
        }
    }
}
