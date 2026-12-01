using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

internal static class SoulTagSmoke
{
    internal static async Task Run()
    {
        var checks=0;
        void Check(bool value,string reason){if(!value)throw new Exception("Soul tag: "+reason);checks++;}
        var previous=ModularRuntime.Profiles.SelectedId;
        ModularRuntime.SelectProfile("builtin-all-0114");
        var baseline=ModularRuntime.Draft;
        var stormEffect=baseline.Cards.Single(c=>c.Replaces=="CARD.SOUL_STORM").Effects.Single(e=>e.Template=="Role.SoulStorm.0");
        var moved=stormEffect with{InstanceId="movedStorm",Numbers=new(stormEffect.Numbers){["CalculationBase"]=new(7,2),["ExtraDamage"]=new(3,1)}};
        var config=baseline with{Cards=baseline.Cards.Select(c=>c.Replaces switch{
            "CARD.DEFEND_NECROBINDER"=>c with{Tags=[..c.Tags,"Soul"],Effects=[]},
            "CARD.DEFEND_IRONCLAD"=>c with{Name="灵魂",Effects=[]},
            "CARD.STRIKE_IRONCLAD"=>c with{Effects=[moved]},
            _=>c
        }).ToList()};
        Check(FoolPrototypeCatalog.Modules.Registry.Validate(config).Count==0,"Soul tag rejected by configuration validation");
        var roundTrip=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(config));
        Check(roundTrip.Cards.Single(c=>c.Replaces=="CARD.DEFEND_NECROBINDER").Tags.Contains("Soul"),"Tag lost in JSON round trip");
        Check(ModularCardTags.InheritedSoul(baseline.Cards.Single(c=>c.Replaces=="CARD.SOUL")),"Old profiles lost Soul identity");
        var copy=CustomCards.ArtPreview(baseline.Cards.Single(c=>c.Replaces=="CARD.SOUL") with{Replaces=null,SourceCard="CARD.SOUL"},"SOUL_COPY");
        Check(ModularCardTags.IsSoul(copy),"Copied native Soul lost identity");
        var profile=ModularRuntime.CreateProfile("灵魂标签检查",config);
        ModularRuntime.SelectProfile(profile);
        try{
            using var b=new RoleMechanismSmoke.Battle("soul-tag");
            b.Reset();
            b.Add("Soul",PileType.Exhaust);
            var tagged=b.Add("DefendNecrobinder",PileType.Exhaust);
            var native=b.State.CreateCard(ModelDb.Card<Soul>(),b.Player);
            PileType.Exhaust.GetPile(b.Player).AddInternal(native,silent:true);
            var untagged=b.Add("DefendIronclad",PileType.Exhaust);
            b.Add("DefendNecrobinder",PileType.Hand);
            b.Add("DefendNecrobinder",PileType.Discard);
            Check(ModularCardTags.IsSoul(tagged)&&!ModularCardTags.IsSoul(untagged),"Recognition uses names instead of tags");
            Check(ModularCardTags.IsSoul(CardModel.FromSerializable(tagged.ToSerializable())),"Tag lost after card reload");
            var storm=b.Add("SoulStorm");
            var expected=stormEffect.Numbers["CalculationBase"].At(0)+3*stormEffect.Numbers["ExtraDamage"].At(0);
            foreach(var variable in storm.DynamicVars.Values)variable.UpdateCardPreview(storm,CardPreviewMode.Normal,b.Enemy,true);
            var face=WordingExport.Plain(storm.GetDescriptionForPile(PileType.Hand));
            Check(face.Contains("造成"+expected+"点伤害")&&face.Contains("灵魂标签"),"Dynamic preview or wording incorrect: "+face);
            var hp=b.Enemy.CurrentHp;await b.Play(storm);
            Check(hp-b.Enemy.CurrentHp==expected,"Soul Storm did not count exactly three exhausted Souls");
            storm.UpgradeInternal(true);
            expected=stormEffect.Numbers["CalculationBase"].At(1)+3*stormEffect.Numbers["ExtraDamage"].At(1);
            hp=b.Enemy.CurrentHp;await b.Play(storm);
            Check(hp-b.Enemy.CurrentHp==expected,"Upgraded Soul Storm mismatch");
            hp=b.Enemy.CurrentHp;var other=await b.Play("StrikeIronclad");
            Check(hp-b.Enemy.CurrentHp==16,"Moved module ignored edited parameters or Soul tags");
            other.UpgradeInternal(true);hp=b.Enemy.CurrentHp;await b.Play(other);
            Check(hp-b.Enemy.CurrentHp==21,"Moved module upgrade mismatch");
            b.Reset();
            await OstyCmd.Summon(b.Context,b.Player,20,null);
            await PowerCmd.Apply<HauntPower>(b.Context,b.Player.Creature,6,b.Player.Creature,null);
            await PowerCmd.Apply<DevourLifePower>(b.Context,b.Player.Creature,3,b.Player.Creature,null);
            hp=b.Enemy.CurrentHp;var osty=b.Player.Osty!.CurrentHp;
            await b.Play("DefendNecrobinder");
            Check(hp-b.Enemy.CurrentHp==6&&b.Player.Osty.CurrentHp==osty+3,"Native Soul powers ignored tagged card");
            hp=b.Enemy.CurrentHp;osty=b.Player.Osty.CurrentHp;await b.Play("DefendIronclad");
            Check(hp==b.Enemy.CurrentHp&&osty==b.Player.Osty.CurrentHp,"Soul powers triggered for untagged card");
            b.Reset();
            await PowerCmd.Apply<BetterCardsRoles_099_TeamHauntPower>(b.Context,b.Player.Creature,5,b.Player.Creature,null);
            hp=b.Enemy.CurrentHp;await b.Play("DefendNecrobinder");
            Check(hp-b.Enemy.CurrentHp==5,"0.99 Haunt ignored Soul tag");
            b.Reset();
            await PowerCmd.Apply<SoulboundPower>(b.Context,b.Player.Creature,1,b.Player.Creature,null);
            tagged=(FoolPrototypeCard)b.State.CreateCard(ModularRuntime.Replace(RoleCatalog.Native("DefendNecrobinder")),b.Player);
            await CardPileCmd.AddGeneratedCardToCombat(tagged,PileType.Hand,b.Player);
            Check(PileType.Draw.GetPile(b.Player).Cards.Count(ModularCardTags.IsSoul)==1,"Soulbound failed or recursed for tagged generated card");
        }finally{ModularRuntime.SelectProfile(previous);ModularRuntime.DeleteProfile(profile);}
        GD.Print($"PASS: {checks} Soul tag checks (old profiles, copies, JSON, card reload, exhausted pile filtering, live preview, upgrades, moved module, native and 0.99 powers, Soulbound).");
    }
}
