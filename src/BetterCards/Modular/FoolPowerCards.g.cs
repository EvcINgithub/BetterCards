// Generated from the local 0.113 comparison baseline. Regenerate using tools/generate-power-pilots.mjs.
using BetterCards.Core;
using MegaCrit.Sts2.Core.Entities.Cards;
namespace BetterCards.Modular;

public sealed class BetterCardsFool_113_Archery() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_ARCHERY",Replaces="CARD.ARCHERY",Name="Archery",
    CardType="Power",Rarity="Uncommon",VisualPool="Fool",RewardPool="Fool",Cost=new(1,0),
    Effects=[new(){InstanceId="power",Template="ApplySelf.ArcheryPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(4,1)}}]
})
{
}

public sealed class BetterCardsFool_113_HiddenRoots() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_HIDDEN_ROOTS",Replaces="CARD.HIDDEN_ROOTS",Name="HiddenRoots",
    CardType="Power",Rarity="Uncommon",VisualPool="Fool",RewardPool="Fool",Cost=new(1,0),
    Effects=[new(){InstanceId="power",Template="ApplySelf.HiddenRootsPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(3,1)}}]
})
{
}

public sealed class BetterCardsFool_113_SongPath() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_SONG_PATH",Replaces="CARD.SONG_PATH",Name="SongPath",
    CardType="Power",Rarity="Uncommon",VisualPool="Fool",RewardPool="Fool",Cost=new(1,0),
    Effects=[new(){InstanceId="power",Template="ApplySelf.SongPathPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(5,2)}}]
})
{
}

public sealed class BetterCardsFool_113_ViolentChord() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_VIOLENT_CHORD",Replaces="CARD.VIOLENT_CHORD",Name="ViolentChord",
    CardType="Power",Rarity="Uncommon",VisualPool="Fool",RewardPool="Fool",Cost=new(1,0),
    Effects=[new(){InstanceId="power",Template="ApplySelf.ViolentChordPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(9,3)}}]
})
{
}

public sealed class BetterCardsFool_113_Simpleton() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_SIMPLETON",Replaces="CARD.SIMPLETON",Name="Simpleton",
    CardType="Power",Rarity="Rare",VisualPool="Fool",RewardPool="Fool",Cost=new(2,-1),
    Effects=[new(){InstanceId="power",Template="ApplySelf.SimpletonPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(1,0)}}]
})
{
}

public sealed class BetterCardsFool_113_Yah() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_YAH",Replaces="CARD.YAH",Name="Yah",
    CardType="Power",Rarity="Rare",VisualPool="Fool",RewardPool="Fool",Cost=new(1,0),
    Effects=[new(){InstanceId="power",Template="ApplySelf.YahPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(1,1)}}]
})
{
}

public sealed class BetterCardsFool_113_SerratedArrows() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_SERRATED_ARROWS",Replaces="CARD.SERRATED_ARROWS",Name="SerratedArrows",
    CardType="Power",Rarity="Uncommon",VisualPool="Fool",RewardPool="Fool",Cost=new(1,0),
    Effects=[new(){InstanceId="power",Template="ApplySelf.SerratedArrowsPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(25,25)}}]
})
{
}

public sealed class BetterCardsFool_113_Motif() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_MOTIF",Replaces="CARD.MOTIF",Name="Motif",
    CardType="Power",Rarity="Uncommon",VisualPool="Fool",RewardPool="Fool",Cost=new(2,-1),
    Effects=[new(){InstanceId="power",Template="ApplySelf.MotifPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(1,0)}}]
})
{
}

public sealed class BetterCardsFool_113_LostLute() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_LOST_LUTE",Replaces="CARD.LOST_LUTE",Name="LostLute",
    CardType="Power",Rarity="Ancient",VisualPool="Fool",RewardPool="Fool",Cost=new(3,-1),
    Effects=[new(){InstanceId="power",Template="ApplySelf.LostLutePower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(1,0)}}]
})
{
}

public sealed class BetterCardsFool_113_Honing() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_HONING",Replaces="CARD.HONING",Name="Honing",
    CardType="Power",Rarity="Rare",VisualPool="Fool",RewardPool="Fool",Cost=new(3,-1),
    Effects=[new(){InstanceId="power",Template="ApplySelf.HoningPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(50,0)}}]
})
{
}

public sealed class BetterCardsFool_113_CoveringFire() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_COVERING_FIRE",Replaces="CARD.COVERING_FIRE",Name="CoveringFire",
    CardType="Power",Rarity="Rare",VisualPool="Fool",RewardPool="Fool",Cost=new(1,0),
    Effects=[new(){InstanceId="power",Template="ApplySelf.CoveringFirePower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(8,3)}}]
})
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
}

public sealed class BetterCardsFool_113_Nock() : FoolPrototypeCard(new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_NOCK",Replaces="CARD.NOCK",Name="Nock",
    CardType="Skill",Rarity="Common",VisualPool="Fool",RewardPool="Fool",Cost=new(0,0),
    Effects=[new(){InstanceId="power",Template="ApplySelf.AimPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(5,2)}}]
})
{
}

