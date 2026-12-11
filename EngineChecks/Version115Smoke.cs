using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

internal static class Version115Smoke
{
    internal static async Task Run()
    {
        void Check(bool ok,string reason)
        {
            if(!ok)throw new Exception("0.115: "+reason);
        }
        ModularRuntime.SelectProfile("builtin-history-115");
        var current=ModularRuntime.Draft;
        var old=BundledProfileCatalog.Current().Single(p=>p.Id=="builtin-history-114").Configuration;
        var previous=old.Cards.ToDictionary(c=>c.Id);
        var changed=current.Cards.Where(c=>BetterCards.Core.ConfigurationJson.Write(c)!=BetterCards.Core.ConfigurationJson.Write(previous[c.Id])).ToList();
        Check(changed.Count==28,"unexpected number of revised definitions");
        foreach(var def in changed){
            var native=ModelDb.GetById<CardModel>(ModelId.Deserialize(def.Replaces!)).ToMutable();
            var card=ModelDb.GetById<CardModel>(ModelId.Deserialize(def.Id)).ToMutable();
            foreach(var level in new[]{0,1}){
                if(level==1){native.UpgradeInternal(true);card.UpgradeInternal(true);}
                Check(card.Type==native.Type && card.TargetType==native.TargetType && card.Rarity==native.Rarity,def.Name+" type, target or rarity");
                Check(card.EnergyCost.GetWithModifiers(CostModifiers.None)==native.EnergyCost.GetWithModifiers(CostModifiers.None),def.Name+" cost");
                Check(card.Keywords.ToHashSet().SetEquals(native.Keywords),def.Name+" keywords");
                var text=card.GetDescriptionForPile(PileType.None);
                Check(!text.Contains('{') && !string.IsNullOrWhiteSpace(text),def.Name+" description");
                GD.Print(def.Name+" +"+level+" "+text.Replace("\n"," / "));
                _=card.HoverTips.ToArray();
            }
        }
        using(var battle=new RoleMechanismSmoke.Battle("melodies115","Fool")){
            battle.Reset();
            await battle.Play("Tune");
            await battle.Play("WahChoKi");
            Check(MelodyCmd.MelodyCount(battle.Player)==3,"three melodies");
            Check(battle.Player.Creature.GetPower<AimPower>()?.Amount==8,"tune on Ki");
            for(var i=0;i<4;i++)battle.Add("StrikeFool",PileType.Draw);
            var block=battle.Player.Creature.Block;
            await battle.Play("HarmonicShield");
            Check(battle.Player.Creature.Block==block+20,"four block gains");
            var count=PileType.Hand.GetPile(battle.Player).Cards.Count;
            await battle.Play("SteadyCadence");
            Check(PileType.Hand.GetPile(battle.Player).Cards.Count==count+3 && MelodyCmd.MelodyCount(battle.Player)==0,"draw before reset");
            await battle.Play("WahChoKi");
            Check(battle.Player.Creature.GetPower<AimPower>()?.Amount==16,"reacquire Ki after reset");
        }
        using(var battle=new RoleMechanismSmoke.Battle("ethereal115")){
            battle.Reset();
            var first=battle.Add("StrikeNecrobinder");
            var second=battle.Add("DefendNecrobinder");
            var attack=battle.Add("SculptingStrike",PileType.Play);
            attack.UpgradeInternal(true);
            battle.Select(0,1);
            await battle.Play(attack);
            Check(first.Keywords.Contains(CardKeyword.Ethereal) && second.Keywords.Contains(CardKeyword.Ethereal),"upgraded sculpting strike");
            var hp=battle.Enemy.CurrentHp;
            await battle.Play("Fear");
            Check(battle.Enemy.CurrentHp==hp && battle.Enemy.GetPower<VulnerablePower>()?.Amount==2,"fear applies only vulnerable");
        }
        using(var battle=new RoleMechanismSmoke.Battle("shot115","Fool")){
            battle.Reset();
            ArrowCmd.GainArrowSlot(battle.Player);
            var show=await battle.Play("ShowOff");
            var id=show.Definition.Effects.Single().InstanceId;
            await battle.Play("StrikeFool");
            Check(battle.Player.Creature.HasPower<BetterCardsFool_115_ShowOffPower>(),"ordinary attack consumed Show Off");
            battle.Enemy.SetCurrentHpInternal(1);
            await battle.Play("TwinShot");
            Check(show.GetPermanentGrowth(id)==3,"shot kill growth");
        }
        ModularRuntime.SelectProfile("builtin-history-114");
        using(var battle=new RoleMechanismSmoke.Battle("melodies114","Fool")){
            battle.Reset();
            var strike=battle.Add("StrikeFool");
            await battle.Play("Tune");
            await battle.Play("WahChoKi");
            Check(strike.IsUpgraded,"old tune upgrades a card");
        }
        GD.Print($"PASS: {changed.Count} revised cards, both levels, melody reset, 0.114 and 0.115 Tune.");
    }
}
