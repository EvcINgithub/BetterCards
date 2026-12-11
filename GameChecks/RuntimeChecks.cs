using BetterCards.Core;
using BetterCards.Modular;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Managers;
using MegaCrit.Sts2.Core.TestSupport;

static class RuntimeChecks
{
    private static void IgnoreLog(string message,int skipFrames) {}
    private static IEnumerable<CodeInstruction> WithoutNativeLog(IEnumerable<CodeInstruction> code)
    {foreach(var i in code){if(i.operand is System.Reflection.MethodInfo m && m.DeclaringType?.FullName=="MegaCrit.Sts2.Core.Logging.Log" && m.Name=="Info")i.operand=AccessTools.Method(typeof(RuntimeChecks),nameof(IgnoreLog));yield return i;}}
    public static void Run()
    {
        var count=0;void Check(bool value,string name){if(!value)throw new Exception(name);count++;}
        TestMode.IsOn=true;
        ModularRuntime.ConfigPathOverride=Path.Combine(Path.GetTempPath(),"BetterCardsChecks",Guid.NewGuid().ToString("N"),"config.json");
        var harmony=new Harmony("BetterCards.RuntimeChecks");
        harmony.PatchAll(typeof(FoolPrototypeCard).Assembly);
        AccessTools.Property(typeof(MegaCrit.Sts2.Core.Modding.ModManager),"State").SetValue(null,MegaCrit.Sts2.Core.Modding.ModManagerState.Skipped);
        ModelDb.ResetForTest();
        ModelDb.Init();
        MegaCrit.Sts2.Core.Modding.AssemblyInfo.Init();
        MegaCrit.Sts2.Core.Modding.AssemblyInfo.ModMap![typeof(FoolPrototypeCard).Assembly]=new(){path="test",manifest=new(){id="BetterCards",affectsGameplay=true}};
        harmony.Patch(AccessTools.Method(typeof(ModelIdSerializationCache),"Init"),transpiler:new HarmonyMethod(typeof(RuntimeChecks),nameof(WithoutNativeLog)));
        ModelIdSerializationCache.Init();
        ModelDb.InitIds();
        Check(ModularRuntime.Draft.RuleVersion=="0.115"&&ModularRuntime.Profiles.SelectedId=="builtin-history-115","Fresh install did not select 0.115");
        var fixtures=(ConfigurationProfiles)AccessTools.Field(typeof(ModularRuntime),"_profiles").GetValue(null)!;
        fixtures.EnsureBuiltIn("builtin-fool-0113","测试·愚者0113",ModularRuntime.DefaultsFor("0.113"));
        fixtures.EnsureBuiltIn("builtin-fool-0114","测试·愚者0114",ModularRuntime.Defaults);
        fixtures.EnsureBuiltIn("builtin-all-0114","测试·角色0114",ModularRuntime.AllDefaults);
        ModularRuntime.SelectProfile("builtin-fool-0113");
        Check(ModularRuntime.Cards.Count==93,"Missing card definition");
        Check(ModelDb.CardPool<FoolCardPool>().AllCards.Count()==90,"Fool pool must contain exactly old 90");
        Check(ModelDb.CardPool<FoolCardPool>().AllCards.All(c=>c is FoolPrototypeCard),"Original Fool leaked into pool");
        Check(ModelDb.Character<Fool>().StartingDeck.All(c=>c is FoolPrototypeCard),"Original starting deck leaked");
        Check(ModelDb.CardPool<TokenCardPool>().AllCards.Count(c=>c is BetterCardsFool_113_Joy)==1,"Token replacement missing");
        Check(ModelDb.CardPool<StatusCardPool>().AllCards.Count(c=>c is BetterCardsFool_113_Sadness)==1,"Status replacement missing");
        Check(!ModelDb.CardPool<TokenCardPool>().AllCards.Any(c=>c.GetType().Name=="Joy"),"Vanilla Joy still in token pool");
        Check(RunSaveManager.GetRunSavePath(1,"current_run.save").EndsWith("bettercards_current_run.save"),"Save path not isolated");
        foreach(var card in ModularRuntime.Cards){
            Check(card.Original==null || card.Original.Id.ToString()==card.Definition.Replaces,"Wrong original art source: "+card.Id);
            if(card.Original!=null)Check(card.Original.Pool.GetType().Name==card.Definition.RewardPool+"CardPool","Art source pool unavailable after replacement");
            if(card.Original==null)Console.WriteLine("Removed 0.114 model (retained 0.113 definition): "+card.Definition.Replaces);
            var desc=ModularPresentation.Description(card);
            Check(!desc.Contains("9000000"),"Unresolved symbolic value: "+card.Id);
            foreach(var effect in card.Definition.Effects){
                Check(effect.Timing!=EffectTiming.OnPlay||FoolPrototypeCatalog.Modules.Executor.Supports(effect.Template),"No executor: "+effect.Template);
                foreach(var key in effect.Numbers.Keys)Check(card.DynamicVars.ContainsKey(effect.InstanceId+"_"+key),"No dynamic parameter");
            }
        }
        BaselineChecks.Run();
        var defaults=ModularRuntime.DefaultsFor("0.113");
        var draft=ModularRuntime.Draft;
        var strike=draft.Cards.Single(c=>c.Id.EndsWith("STRIKE_FOOL"));
        var idx=draft.Cards.IndexOf(strike);
                var effects=strike.Effects.Select(e=>e with{Numbers=new(e.Numbers)}).ToList();
        effects[0].Numbers["amount"]=new(6,3,8);
        draft.Cards[idx]=strike with{Cost=new(1,0,2),VisualPool="Ironclad",Rarity="Rare",KeywordChanges=[new(0,"Retain",true)],Effects=effects};
        ModularRuntime.SaveDraft(draft);
        ModularRuntime.Start("integration-test");
                var clamped=ModelDb.Card<BetterCardsFool_113_StrikeFool>().ToMutable();
        Check(clamped.Keywords.Contains(MegaCrit.Sts2.Core.Entities.Cards.CardKeyword.Retain),"Level-zero keyword change was ignored");
        Check(clamped.DynamicVars.Values.OfType<MegaCrit.Sts2.Core.Localization.DynamicVars.DamageVar>().Single().BaseValue==8,"Base value ignored minimum clamp");
        clamped.UpgradeInternal(true);
        Check(clamped.DynamicVars.Values.OfType<MegaCrit.Sts2.Core.Localization.DynamicVars.DamageVar>().Single().BaseValue==9,"Upgrade applied wrong clamp delta");
        Check(!typeof(FoolPrototypeCard).Assembly.GetReferencedAssemblies().Any(a=>a.Name=="BetterCards.Core"),"Mod package still requires unresolved external core DLL");
        var fingerprint=ModularRuntime.Active!.Fingerprint;
        var payload=ModularRuntime.Active.Save();
        Check(ModelDb.Card<BetterCardsFool_113_StrikeFool>().EnergyCost.Canonical==2,"Draft not bound on start");
        Check(ModelDb.Card<BetterCardsFool_113_StrikeFool>().VisualCardPool is IroncladCardPool,"Color override not used");
        ModularRuntime.SaveDraft(defaults);
        Check(ModularRuntime.Active.Fingerprint==fingerprint,"Saving draft switched active run");
        Check(ModelDb.Card<BetterCardsFool_113_StrikeFool>().EnergyCost.Canonical==2,"Active canonical replaced by draft");
        var save=new SerializableRun();ModularRuntime.AttachSnapshot(save);
        Check(SnapshotCodec.Decode(save.Modifiers.Single().Props!.strings!.Single().value)==payload,"Snapshot not embedded");
        ModularRuntime.End();
        Check(ModelDb.Card<BetterCardsFool_113_StrikeFool>().EnergyCost.Canonical==1,"New default not restored after run");
        var blocked=false;try{ModularRuntime.Restore(payload);}catch(InvalidDataException){blocked=true;}
        Check(blocked&&ModularRuntime.Active==null,"Mismatched save was not rejected without activation");
        var originalProfile=ModularRuntime.Profiles.SelectedId;
        var customProfile=ModularRuntime.CreateProfile("自定义",draft);ModularRuntime.SelectProfile(customProfile);
        ModularRuntime.RenameProfile(customProfile,"重命名");
        ModularRuntime.Restore(payload);
        blocked=false;try{ModularRuntime.SelectProfile(originalProfile);}catch(InvalidOperationException){blocked=true;}
        Check(blocked&&ModularRuntime.Profiles.SelectedId==customProfile,"Profile switch mutated active run");
        Check(ModelDb.Card<BetterCardsFool_113_StrikeFool>().EnergyCost.Canonical==2,"Load used disk draft instead of saved snapshot");
        var model=ModelDb.Card<BetterCardsFool_113_ShowOff>().ToMutable();
        ((FoolPrototypeCard)model).IncreasePermanentGrowth("effect1",7);
        var serialized=model.ToSerializable();
        var loaded=(FoolPrototypeCard)CardModel.FromSerializable(serialized);
        Check(loaded.GetPermanentGrowth("effect1")==7,"Permanent module growth lost on load");
        foreach(var power in new[]{"TUNE_POWER","FREE_CARD_POWER","QUIETUS_POWER","MYTHIC_FORM_POWER"})
            Check(LegacyPowerTextPatch.TryText("BETTER_CARDS_FOOL_113_"+power+".description",out var text)&&text.Length>0,"Legacy power text missing");
        ModularRuntime.End();
        ModularRuntime.SelectProfile(originalProfile);
        ProfileChecks.Run();
        ProfileTransferChecks.Run();
        CompatibilityChecks.Run().GetAwaiter().GetResult();
        V114Checks.Run();
        Role114Checks.Run();
        FlexibleProfileChecks.Run();
        harmony.UnpatchAll(harmony.Id);
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"fool-modules.default.json"),ConfigurationJson.Write(defaults));
        Console.WriteLine($"PASS: {count} runtime integration assertions (all Harmony patches, pools, isolated saves, snapshots, custom configuration, saved growth). No in-game UI claim.");
    }
}




