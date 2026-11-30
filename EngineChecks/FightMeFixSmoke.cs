using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

static class FightMeFixSmoke
{
    internal static async Task Run()
    {
        int checks=0;
        void Check(bool ok,string why){if(!ok)throw new Exception("Fight Me fix: "+why);checks++;}
        var bundles=HistoricalProfiles.Read().ToArray();
        Check(bundles.Length==14,"All historical versions covered");
        foreach(var (id,doc) in bundles){
            ModularRuntime.SelectProfile(id);
            using var battle=new RoleMechanismSmoke.Battle("fightme-fix-"+id);
            foreach(var level in new[]{0,1}){
                battle.Reset();var card=battle.Add("FightMe",PileType.Play);
                if(level==1)card.UpgradeInternal(true);
                var hp=battle.Enemy.CurrentHp;
                await battle.Play(card);
                Check(hp-battle.Enemy.CurrentHp==(5+level)*2,id+" attack damage level "+level);
                Check(battle.Player.Creature.GetPowerAmount<StrengthPower>()==3+level,id+" player strength level "+level);
                Check(battle.Enemy.GetPowerAmount<StrengthPower>()==1,id+" enemy strength level "+level);
            }
        }
        // Simulate an upgraded installation, including an edited built-in and an imported profile.
        var path=Path.Combine(Path.GetTempPath(),"BetterCards-fightme-"+Guid.NewGuid()+".json");
        var old=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(bundles[0].Document.Configuration));
        old.Cards.Single(c=>c.Replaces=="CARD.FIGHT_ME").Effects.Single(e=>e.Template=="RolePower.StrengthPower" && e.Target==EffectTarget.SelectedEnemy).Numbers["amount"]=new(3,1);
        var library=new ConfigurationProfiles(path,old,ModularRuntime.ValidateComplete);
        foreach(var (id,doc) in bundles){
            var previous=ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(doc.Configuration));
            previous.Cards.Single(c=>c.Replaces=="CARD.FIGHT_ME").Effects.Single(e=>e.Template=="RolePower.StrengthPower" && e.Target==EffectTarget.SelectedEnemy).Numbers["amount"]=new(3,1);
            library.EnsureBuiltIn(id,doc.Name,previous,doc.Description);
        }
        library.Select(bundles[0].Id);
        var edited=library.Selected.Configuration;
        edited.Cards.Single(c=>c.Replaces=="CARD.FIGHT_ME").Effects.Single(e=>e.Template=="Damage").Numbers["amount"]=new(77,2);
        library.Save(edited);
        var custom=library.Create("我的自定义方案",edited,"保留自定义改动");
        var before=library.Read();
        HistoricalProfiles.Install(library);
        var after=library.Read();
        Check(after.SelectedId==before.SelectedId,"Selection preserved");
        foreach(var profile in before.Profiles)
            Check(ConfigurationJson.Write(profile)==ConfigurationJson.Write(after.Profiles.Single(p=>p.Id==profile.Id)),"Existing profile preserved: "+profile.Id);
        Check(after.Profiles.Count==before.Profiles.Count+14,"14 corrected revisions added");
        foreach(var (id,doc) in bundles){
            var fixedProfile=after.Profiles.Single(p=>p.Id==id+"-fightme-fix");
            Check(fixedProfile.Name.EndsWith("（修正版）"),"Revision clearly named");
            Check(ConfigurationJson.Write(fixedProfile.Configuration)==ConfigurationJson.Write(doc.Configuration),"Revision uses corrected defaults");
        }
        HistoricalProfiles.Install(library);
        Check(ConfigurationJson.Write(after)==ConfigurationJson.Write(library.Read()),"Repeated startup does not duplicate or overwrite");
        Check(new ConfigurationProfiles(path,old,ModularRuntime.ValidateComplete).Read().Profiles.Count==after.Profiles.Count,"Library persisted");
        File.Delete(path);
        GD.Print($"PASS: {checks} Fight Me damage, self/enemy Strength and profile upgrade checks.");
    }
}
