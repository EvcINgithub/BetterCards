using BetterCards.Core;
using BetterCards.Modular;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Unlocks;
using MegaCrit.Sts2.Core.ValueProps;
static class V114Checks
{
    internal static void Run()
    {
        var checks=0;void Check(bool value,string name){if(!value)throw new Exception("0.114 baseline: "+name);checks++;}
        var currentId=ModularRuntime.CreateProfile("0.115 愚者对照",ModularRuntime.DefaultsFor("0.115"));
        ModularRuntime.SelectProfile(currentId);
        Check(ModularRuntime.Cards.Count==94,"94 definitions");
        var originals=((CardModel[])AccessTools.Method(typeof(FoolCardPool),"GenerateAllCards").Invoke(ModelDb.CardPool<FoolCardPool>(),null)!).Concat(new CardModel[]{ModelDb.Card<Sadness>(),ModelDb.Card<Joy>(),ModelDb.Card<TheShot>()}).ToArray();
        Check(originals.Select(c=>c.Id.ToString()).ToHashSet().SetEquals(ModularRuntime.Cards.Select(c=>c.Definition.Replaces!)),"Native full identity coverage");
        foreach(var original in originals){
            var modular=ModularRuntime.Cards.Single(c=>c.Definition.Replaces==original.Id.ToString());
            var up=original.ToMutable();var modUp=(FoolPrototypeCard)modular.ToMutable();
            if(up.IsUpgradable){up.UpgradeInternal(true);modUp.UpgradeInternal(true);}
            Check(modular.EnergyCost.Canonical==original.EnergyCost.Canonical,original.Id+" base cost");
            Check(modUp.EnergyCost.GetWithModifiers(CostModifiers.None)==up.EnergyCost.GetWithModifiers(CostModifiers.None),original.Id+" upgraded cost");
            Check(modular.Type==original.Type&&modular.Rarity==original.Rarity,original.Id+" type/rarity");
            Check(modular.TargetType==original.TargetType,original.Id+" target "+modular.TargetType+" != "+original.TargetType);
            Check(modular.Tags.ToHashSet().SetEquals(original.Tags),original.Id+" tags");
            Check(modular.Keywords.ToHashSet().SetEquals(original.Keywords),original.Id+" keywords");
            Check(modUp.Keywords.ToHashSet().SetEquals(up.Keywords),original.Id+" upgraded keywords");
            Check(modular.MultiplayerConstraint==original.MultiplayerConstraint,original.Id+" multiplayer");
            Check(modular.CanBeGeneratedInCombat==original.CanBeGeneratedInCombat,original.Id+" generation");
            foreach(var (key,value) in original.DynamicVars){
                if(key.StartsWith("Calculated",StringComparison.Ordinal))continue;
                var after=up.DynamicVars[key].BaseValue;
                Check(modular.Definition.Effects.SelectMany(e=>e.Numbers.Values).Any(n=>n.At(0)==value.BaseValue&&n.At(1)==after),original.Id+" numeric "+key+" "+value.BaseValue+" -> "+after);
            }
            foreach(var e in modular.ActiveEffects)Check(e.Timing!=EffectTiming.OnPlay||FoolPrototypeCatalog.Modules.Executor.Supports(e.Template),"Missing executor "+e.Template);
        }
        foreach(var pool in ModelDb.AllCardPools){
            var zero=pool.GetUnlockedCards(UnlockState.none,CardMultiplayerConstraint.SingleplayerOnly).ToArray();
            var all=pool.GetUnlockedCards(UnlockState.all,CardMultiplayerConstraint.SingleplayerOnly).ToArray();
            Check(zero.OfType<IModularCard>().Select(c=>c.DefinitionId).ToHashSet().SetEquals(all.OfType<IModularCard>().Select(c=>c.DefinitionId)),"Progress gated modular cards in "+pool.Id);
            Check(zero.All(c=>c.MultiplayerConstraint!=CardMultiplayerConstraint.MultiplayerOnly),"Multiplayer card entered singleplayer");
        }
        Check(ModelDb.CardPool<IroncladCardPool>().GetUnlockedCards(UnlockState.none,CardMultiplayerConstraint.SingleplayerOnly).Count()<ModelDb.CardPool<IroncladCardPool>().GetUnlockedCards(UnlockState.all,CardMultiplayerConstraint.SingleplayerOnly).Count(),"Vanilla progression was bypassed");
        var moved=ModularRuntime.Draft;var movedIndex=moved.Cards.FindIndex(c=>c.Replaces=="CARD.TWIN_SHOT");
        moved.Cards[movedIndex]=moved.Cards[movedIndex] with {RewardPool="Ironclad"};
        var movedId=ModularRuntime.CreateProfile("异色牌池解锁检查",moved);ModularRuntime.SelectProfile(movedId);
        Check(ModelDb.CardPool<IroncladCardPool>().GetUnlockedCards(UnlockState.none,CardMultiplayerConstraint.SingleplayerOnly).Any(c=>c is BetterCardsFool_114_TwinShot),"Moved modular card was progress gated");
        ModularRuntime.SelectProfile("builtin-fool-0114");ModularRuntime.DeleteProfile(movedId);ModularRuntime.DeleteProfile(currentId);
        var migrationPath=Path.Combine(Path.GetTempPath(),"BetterCardsMigration",Guid.NewGuid().ToString("N"),"profiles.json");
        var oldStore=new ConfigurationProfiles(migrationPath,ModularRuntime.DefaultsFor("0.113"),ModularRuntime.ValidateComplete);
        var oldId=oldStore.Selected.Id;var oldContent=ConfigurationJson.Write(oldStore.Selected.Configuration);
        oldStore.EnsureBuiltIn("builtin-fool-0114","0.114 原版",ModularRuntime.Defaults);
        var reopened=new ConfigurationProfiles(migrationPath,ModularRuntime.Defaults,ModularRuntime.ValidateComplete);
        Check(reopened.Selected.Id==oldId&&ConfigurationJson.Write(reopened.Selected.Configuration)==oldContent,"Adding new defaults overwrote old selection or rules");
        Check(reopened.Read().Profiles.Any(p=>p.Configuration.RuleVersion=="0.114"),"0.114 built-in did not persist on upgrade");
        var player=LegacyPowerChecks.Player();var ki=(FoolPrototypeCard)ModelDb.Card<BetterCardsFool_113_KiChant>().ToMutable();ki.Owner=player;
        var verse=LegacyPowerChecks.Power<BetterCardsFool_114_KiVersePower>(player);Check(verse.ModifyCardPlayCount(ki,null,1)==1,"0.114 Ki Verse repeats Ki-only");
        var cho=(FoolPrototypeCard)ModelDb.Card<BetterCardsFool_113_ChoLimbs>().ToMutable();cho.Owner=player;
        Check(verse.ModifyCardPlayCount(cho,null,1)>1,"0.114 Ki Verse does not repeat Cho");
        var stretch=LegacyPowerChecks.Power<StretchPower>(player);LegacyPowerChecks.Set(stretch,"_amount",5);var play=LegacyPowerChecks.Play(cho);
        stretch.BeforeCardPlayed(play).GetAwaiter().GetResult();LegacyPowerChecks.Set(stretch,"_amount",9);
        Check(stretch.ModifyBlockAdditive(player.Creature,5,ValueProp.Move,cho,play)==5,"Legacy stretch leaked into 0.114");
        ModularRuntime.Start("114-frozen");var saved=ModularRuntime.Active!.Save();ModularRuntime.End();
        ModularRuntime.SelectProfile("builtin-fool-0113");
        var rejected=false;try{ModularRuntime.Restore(saved);}catch(System.IO.InvalidDataException){rejected=true;}
        Check(rejected&&ModularRuntime.Active==null,"Cross-version save accepted");
        Check(ModularRuntime.Cards.Count==93&&ModelDb.CardPool<FoolCardPool>().AllCards.Count()==90,"Switch back leaked 0.114 cards");
        ModularRuntime.SelectProfile("builtin-fool-0114");ModularRuntime.Restore(saved);Check(ModularRuntime.Active!.Read().RuleVersion=="0.114","Matching 0.114 save rejected");ModularRuntime.End();
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"fool-0.114-default.json"),ConfigurationJson.Write(ModularRuntime.Defaults));
        Console.WriteLine($"PASS: {checks} 0.115 native parity and historical 0.114 baseline/unlock/profile assertions across 94 cards.");
    }
}

