using BetterCards.Core;
using System.Text.Json.Nodes;

var (registry, executor) = BasicTemplates.Create();
int assertions = 0;
void Check(bool condition, string message) { if (!condition) throw new Exception(message); assertions++; }
void Fails(Action action, string message)
{
    bool failed = false;
    try { action(); } catch (Exception e) when (e is InvalidOperationException or InvalidDataException) { failed = true; }
    Check(failed,message);
}
EffectDefinition Damage(string id, decimal amount) => new()
{
    InstanceId=id,Template="Damage",Target=EffectTarget.SelectedEnemy,
    Numbers=new() { ["amount"]=new(amount,3,Maximum:999),["hits"]=new(1) }
};
var card = new ModularCardDefinition
{
    Id="CARD.BETTER_CARDS_FOOL_113_STRIKE_FOOL", Replaces="CARD.STRIKE_FOOL", Name="打击",
    CardType="Attack", Rarity="Basic", VisualPool="Fool", RewardPool="Fool", MaximumUpgradeLevel=null,
    Effects=[Damage("attack",6)], Keywords=["Exhaust"], KeywordChanges=[new(2,"Exhaust",false),new(2,"Retain",true)]
};
var draft = new CardConfiguration { Cards=[card] };
Check(registry.Validate(draft).Count==0,"Valid multi-upgrade configuration rejected");
var declining=Damage("attack",1);
declining.Numbers["amount"]=new(1,-1);
var problem=registry.Validate(new(){Cards=[card with { Effects=[declining] }]}).Single();
Check(problem.Contains("打击")&&problem.Contains("Damage")&&problem.Contains("+2")&&problem.Contains("为 -1"),"Report the first out-of-range upgrade");
declining.Numbers["amount"]=new(1,-1,Minimum:0);
Check(registry.Validate(new(){Cards=[card with { Effects=[declining] }]}).Count==0,"Unlimited growth with an explicit floor");
Check(registry.Validate(draft with{Scope="AllCards",RuleVersion="0.113"}).Count==0,"Full historical profile cannot preserve Fool 0.113 compatibility");
Check(registry.Describe(card,2).Contains("12"),"Description must follow upgrade growth");
Check(!card.KeywordsAt(5).Contains("Exhaust") && card.KeywordsAt(5).Contains("Retain"),"Keyword changes must be idempotent");

var run = RunConfiguration.Start("run-a",draft,registry);
var saved = run.Save();
draft.Cards.Clear();
Check(run.Read().Cards.Count==1,"Editor mutation contaminated frozen run");
run.Read().Cards[0].Effects.Clear();
Check(run.Read().Cards[0].Effects.Count==1,"Read snapshot leaked mutable references");
Fails(()=>run.Replace(draft),"Hot swap must be forbidden");
Check(RunConfiguration.Restore(saved,"run-a",true,registry).Fingerprint==run.Fingerprint,"Reload changed definition");
Fails(()=>RunConfiguration.Restore(saved,"run-a",false,registry),"Disabled mod loaded mod save");
Fails(()=>RunConfiguration.Restore(saved,"run-b",true,registry),"Cross-run save accepted");
var corrupted=JsonNode.Parse(saved)!;
corrupted["configurationJson"]=corrupted["configurationJson"]!.GetValue<string>().Replace("打击","篡改");
// UTF-8 JSON may escape Chinese. Alter a numeric literal as a deterministic second option.
corrupted["configurationJson"]=corrupted["configurationJson"]!.GetValue<string>().Replace("\"base\": 6","\"base\": 7");
Fails(()=>RunConfiguration.Restore(corrupted.ToJsonString(),"run-a",true,registry),"Corrupt snapshot accepted");

var conflict=card with { Effects=[Damage("attack",6),new() { InstanceId="ally",Template="GainBlock",Target=EffectTarget.SelectedAlly,FromLevel=2,Numbers=new(){["amount"]=new(5)} }] };
Check(registry.Validate(new(){Cards=[conflict]}).Any(x=>x.Contains("conflicting")),"Upgrade target conflict not detected");
var safeSwitch=card with {Effects=[Damage("attack",6) with {ThroughLevel=1},conflict.Effects[1]]};
Check(registry.Validate(new(){Cards=[safeSwitch]}).Count==0,"Non-overlapping target upgrade rejected");
var unknown=card with { Effects=[Damage("unknown",6) with {Template="NativeCard.OnPlay"}] };
Check(registry.Validate(new(){Cards=[unknown]}).Count>0,"Opaque native-card fallback accepted");
var malformed=card with {Effects=[Damage("attack",6) with {Numbers=null!}]};
Check(registry.Validate(new(){Cards=[malformed]}).Count>0,"Null parameters accepted");

var block=new EffectDefinition {InstanceId="block",Template="GainBlock",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(5)}};
var fatal=new EffectDefinition {InstanceId="fatal",Template="TimberFatalSweep",Target=EffectTarget.SelectedEnemy,Numbers=new(){["amount"]=new(8),["fatalAmount"]=new(12)}};
var port=new FakeCombat { KillOnNextHit=true };
await executor.Play(card with {Effects=[Damage("kill-first",6),fatal,block]},0,port);
Check(port.Events.SequenceEqual(new[]{"Damage:SelectedEnemy:6:1","Block:Self:5"}),"Dead target incorrectly caused fatal reward or cancelled self block");
port=new FakeCombat { KillOnNextHit=true };
await executor.Play(card with {Effects=[fatal,block]},0,port);
Check(port.Events.SequenceEqual(new[]{"Damage:SelectedEnemy:8:1","Damage:AllEnemies:12:1","Block:Self:5"}),"Own fatal result did not trigger bounded reward");
port=new FakeCombat {KillOnNextHit=true,EndCombatOnKill=true};
await executor.Play(card with {Effects=[fatal,block]},0,port);
Check(port.Events.Count==1,"Effects continued after combat ended");
port=new FakeCombat();
try { await executor.Play(card with {Effects=[block,unknown.Effects[0]]},0,port); throw new Exception("Missing executor accepted"); }
catch(InvalidDataException) { Check(port.Events.Count==0,"Unsupported sequence partially executed"); }
var profilePath=Path.Combine(Path.GetTempPath(),"BetterCards-batch-"+Guid.NewGuid().ToString("N")+".json");
var library=new ConfigurationProfiles(profilePath,draft,c=>{if(registry.Validate(c).Count>0)throw new InvalidDataException("Invalid configuration");});
var initialProfile=library.Selected;
library.EnsureBuiltIns([new("history-a","历史方案",draft),new("history-b","历史方案",draft)]);
Check(library.Selected==initialProfile || ConfigurationJson.Write(library.Selected)==ConfigurationJson.Write(initialProfile),"Batch installation changed current profile");
Check(library.Read().Profiles.Count==3&&library.Read().Profiles.Select(p=>p.Name).Distinct().Count()==3,"Batch installation did not resolve name collision");
var installed=File.ReadAllText(profilePath);
library.EnsureBuiltIns([new("history-a","应忽略的更新",draft with{Cards=[]})]);
Check(File.ReadAllText(profilePath)==installed,"Batch reinstallation overwrote an existing profile");
Fails(()=>library.EnsureBuiltIns([new("history-c","有效前项",draft),new("history-bad","无效后项",draft with{Cards=[unknown]})]),"Invalid batch accepted");
Check(File.ReadAllText(profilePath)==installed&&library.Read().Profiles.Count==3,"Failed batch partially installed profiles");
assertions+=ShareCodeChecks.Run(library);
File.Delete(profilePath);
Console.WriteLine($"PASS: {assertions} behavioral checks (core only; no in-game equivalence claim).");

sealed class FakeCombat : ICombatPort
{
    public List<string> Events {get;}=[];
    public bool KillOnNextHit {get;set;}
    public bool EndCombatOnKill {get;set;}
    public bool CanContinue {get;private set;}=true;
    private bool _selectedAlive=true;
    public bool HasLegalTarget(EffectTarget target)=>target!=EffectTarget.SelectedEnemy || _selectedAlive;
    public Task<DamageOutcome> Damage(EffectTarget target,decimal amount,int hits,CancellationToken c)
    {
        Events.Add($"Damage:{target}:{amount}:{hits}");
        bool killed=KillOnNextHit; KillOnNextHit=false;
        if(killed) {_selectedAlive=false;if(EndCombatOnKill)CanContinue=false;}
        return Task.FromResult(new DamageOutcome(killed));
    }
    public Task GainBlock(EffectTarget t,decimal n,CancellationToken c){Events.Add($"Block:{t}:{n}");return Task.CompletedTask;}
    public Task Draw(int n,CancellationToken c){Events.Add($"Draw:{n}");return Task.CompletedTask;}
    public Task GainEnergy(int n,CancellationToken c){Events.Add($"Energy:{n}");return Task.CompletedTask;}
}
