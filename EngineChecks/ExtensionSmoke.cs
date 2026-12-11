using BetterCards.Core;
using BetterCards.Extensions;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Connection;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Unlocks;

internal static class ExtensionSmoke
{
    private static int _checks;
    private static void Check(bool ok,string why){if(!ok)throw new Exception("Extensions: "+why);_checks++;}
    private static void Fails(Action call,string contains)
    {try{call();}catch(Exception ex){Check(ex.ToString().Contains(contains),"Expected "+contains+", got "+ex);return;}throw new Exception("Expected rejection: "+contains);}
    internal static void BeforeModels()
    {
        var module=new ActionModule("Test","测试",new HashSet<EffectTarget>{EffectTarget.Self},[],[],_=>"测试",(_,_)=>Task.CompletedTask);
        Fails(()=>ActionExtensions.Register(new("BadApi","错误API","1.0.0",2),module),"API");
        Fails(()=>ActionExtensions.Register(new("BadBatch","错误批次","1.0.0"),module,module),"重复");
        Fails(()=>ActionExtensions.CreateEffect("Ext.BadBatch.Test","test"),"未注册");
        Fails(()=>ActionExtensions.Register(new("BadDescription","错误描述","1.0.0"),module with{Description=v=>v("missing")}),"不存在");
        Fails(()=>ActionExtensions.Register(new("BadValue","错误数值","1.0.0"),module with{Parameters=[new("amount",0,10)],Values=[new("amount",ActionValueKind.Number,_=>1)]}),"重名");
    }
    internal static async Task Run(Node root)
    {
        const string strikeId="Ext.BetterCardsExampleActions.HandStrike",guardId="Ext.BetterCardsExampleActions.DiscardGuard";
        var effect=ActionExtensions.CreateEffect(strikeId,"example") with{Numbers=new(){["amount"]=new(5,2),["perCard"]=new(2),["count"]=new(1)}};
        var guard=ActionExtensions.CreateEffect(guardId,"guard") with{Numbers=new(){["amount"]=new(3),["perCard"]=new(2)}};
        var registry=FoolPrototypeCatalog.Modules.Registry;
        Check(registry.All.Count(s=>s.Extension!=null)==2,"Catalog contains both example actions");
        Check(FoolPrototypeCatalog.Modules.Executor.Supports(strikeId),"Executor registered");
        foreach(var bad in new[]{-1m,1.5m,2147483648m}){
            var module=ActionExtensions.Get(strikeId)!.Module with{Values=[new("damage",ActionValueKind.Damage,_=>bad)]};
            Fails(()=>ActionExtensions.Calculate(module,"damage",new()),"必须是");
        }
        Fails(()=>BetterCardsExampleActions.Entry.Initialize(),"注册已结束");
        ModularRuntime.SelectProfile("builtin-history-114");
        var config=ModularRuntime.Draft;var index=config.Cards.FindIndex(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");
        var defend=config.Cards.FindIndex(c=>c.Replaces=="CARD.DEFEND_IRONCLAD");
        config.Cards[index]=config.Cards[index] with{Name="余牌打击（示例）",Effects=[effect]};
        config.Cards[defend]=config.Cards[defend] with{Name="弃牌护盾（示例）",Effects=[guard]};
        ModularRuntime.ValidateComplete(config);Check(true,"Full config validates");
        var id=ModularRuntime.CreateProfile("扩展动作示例",config,"打击按其它手牌增伤并抽牌；防御按弃牌堆数量获得格挡。");
        var json=ModularRuntime.ExportProfile(id);
        System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../examples/BetterCardsExampleActions/example.profile.json"),json);
        var imported=ModularRuntime.ImportProfile(json,"示例");Check(imported.Configuration.Cards[index].Effects[0].Extension==effect.Extension,"JSON retains dependency");
        Check(ProfileShareCode.Decode(ProfileShareCode.Encode(json))==json,"BC1 roundtrip");
        var delta=DeltaProfileCode.Encode(ConfigurationJson.Read<ConfigurationProfileDocument>(json));
        Check(DeltaProfileCode.Decode(delta)==json,"BC2 roundtrip");
        var composed=ProfileComposition.Compose(ModularRuntime.Draft,config,new HashSet<string>{"Ironclad"});
        Check(composed.Cards.Single(c=>c.Replaces=="CARD.STRIKE_IRONCLAD").Effects[0].Extension==effect.Extension,"Partial profile copy retains dependency");
        var missing=BasicTemplates.Create().Registry;
        var only=new CardConfiguration{Cards=[config.Cards[index]]};
        Check(missing.Validate(only).Any(e=>e.Contains("缺少扩展 BetterCardsExampleActions 1.0.0")),"Missing extension reports ID and version");
        Check(missing.Validate(only,true).Count==0,"Stored unavailable profile retained");
        void BadDependency(ExtensionDependency? dependency,string expected){var bad=only with{Cards=[only.Cards[0] with{Effects=[effect with{Extension=dependency}]}]};Check(registry.Validate(bad).Any(e=>e.Contains(expected)),expected);}
        BadDependency(null,"依赖信息");BadDependency(effect.Extension! with{Version="2.0.0"},"不匹配");
        BadDependency(effect.Extension! with{ApiVersion=2},"不匹配");BadDependency(effect.Extension! with{Sha256=new string('0',64)},"不匹配");
        Check(RunConfiguration.GameplayFingerprint(only)!=RunConfiguration.GameplayFingerprint(only with{Cards=[only.Cards[0] with{Effects=[effect with{Extension=effect.Extension! with{Version="2.0.0"}}]}]}),"Dependency included in run identity");
        var frozen=RunConfiguration.Start("extensions-test",only,registry);
        Fails(()=>RunConfiguration.Restore(frozen.Save(),frozen.RunId,true,missing),"缺少扩展");
        Check(RunConfiguration.Restore(frozen.Save(),frozen.RunId,true,registry).Fingerprint==frozen.Fingerprint,"Exact extension restores run");
        var libraryPath=ProjectSettings.GlobalizePath("user://extensions-library.json");
        System.IO.File.WriteAllText(libraryPath,ConfigurationJson.Write(new ConfigurationLibrary(1,"broken",[new("broken","缺扩展",only),new("valid","可用",new(){Cards=[]})])));
        void Available(CardConfiguration c){var errors=missing.Validate(c);if(errors.Count>0)throw new InvalidDataException(string.Join("\n",errors));}
        var library=new ConfigurationProfiles(libraryPath,new(),Available,c=>{if(missing.Validate(c,true).Count>0)throw new Exception("Invalid storage");});
        Fails(()=>library.Select("broken"),"缺少扩展");library.Select("valid");library.Rename("broken","仍然保留");library.Save(new(){Cards=[]});
        Check(library.Read().Profiles.Single(p=>p.Id=="broken").Configuration.Cards[0].Effects[0].Extension==effect.Extension,"Unrelated saves preserve missing extension profile");
        Handshakes();
        ModularRuntime.SelectProfile(id);
        using(var battle=new RoleMechanismSmoke.Battle("extension-play","Ironclad")){
            battle.Reset();var card=battle.Add("StrikeIronclad",PileType.Hand);battle.Add("DefendIronclad");battle.Add("DefendIronclad");battle.Add("DefendIronclad",PileType.Draw);
            await PowerCmd.Apply<StrengthPower>(battle.Context,battle.Player.Creature,2,battle.Player.Creature,null);
            await PowerCmd.Apply<VulnerablePower>(battle.Context,battle.Enemy,1,battle.Player.Creature,null);
            var variable=card.DynamicVars["example_damage"];variable.UpdateCardPreview(card,CardPreviewMode.Normal,battle.Enemy,true);
            Check(variable.BaseValue==9,"Hand preview excludes source card");var preview=variable.PreviewValue;
            Check(preview==16,"Native strength and vulnerable preview once");
            var text=card.GetDescriptionForPile(PileType.Hand);Check(!text.Contains("{example_")&&text.Contains("伤害"),"Card description resolves result token");
            PileType.Hand.GetPile(battle.Player).RemoveInternal(card,true);PileType.Play.GetPile(battle.Player).AddInternal(card,silent:true);
            var hp=battle.Enemy.CurrentHp;await battle.Play(card);
            Check(hp-battle.Enemy.CurrentHp==preview,"Execution equals preview after leaving hand");Check(PileType.Hand.GetPile(battle.Player).Cards.Count==3,"Chained draw executes");
            battle.Reset();card=battle.Add("StrikeIronclad",PileType.Play);battle.Add("DefendIronclad");
            typeof(CardModel).GetMethod("UpgradeInternal",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic)!.Invoke(card,[true]);
            hp=battle.Enemy.CurrentHp;await battle.Play(card);Check(hp-battle.Enemy.CurrentHp==9,"Upgraded parameter used once, fresh hand count");
            var saved=CardModel.FromSerializable(card.ToSerializable());Check(saved.CurrentUpgradeLevel==1&&saved.DynamicVars.ContainsKey("example_damage"),"Card save restores result provider");
            battle.Reset();battle.Add("StrikeIronclad",PileType.Discard);battle.Add("StrikeIronclad",PileType.Discard);card=battle.Add("DefendIronclad",PileType.Play);
            await PowerCmd.Apply<DexterityPower>(battle.Context,battle.Player.Creature,2,battle.Player.Creature,null);
            variable=card.DynamicVars["guard_block"];variable.UpdateCardPreview(card,CardPreviewMode.Normal,null,true);Check(card.GainsBlock&&variable.PreviewValue==9,"Block kind and native dexterity preview");
            await battle.Play(card);Check(battle.Player.Creature.Block==9,"Block execution matches");
        }
        foreach(var mode in new[]{GameMode.Standard,GameMode.Blitz}){
            ModularRuntime.SelectProfile(id);SerializableRun save;
            using(var battle=new RoleMechanismSmoke.Battle("extension-load-"+mode,"Ironclad",mode)){
                var run=(RunState)battle.Player.RunState;run.AddPlayerDebug(Player.CreateForNewRun<Silent>(UnlockState.none,2),-1);
                foreach(var act in run.Acts)act.GenerateRooms(run);
                save=RunManager.Instance.ToSave(null);
            }
            ModularRuntime.SelectProfile("builtin-history-114");var before=ConfigurationJson.Write(ModularRuntime.Draft);
            var message=new ClientLoadJoinResponseMessage{serializableRun=save,playersAlreadyConnected=[]};var writer=new PacketWriter{WarnOnGrow=false};message.Serialize(writer);
            var reader=new PacketReader();reader.Reset(writer.Buffer);var received=new ClientLoadJoinResponseMessage();received.Deserialize(reader);
            var transport=System.Reflection.DispatchProxy.Create<INetGameService,HostLoadSmoke.ClientTransport>();
            var lobby=new LoadRunLobby(transport,new LoadListener(),received);
            Check(ModularRuntime.LoadedLobbyBlockReason(lobby)==null&&ModularRuntime.Active!.Read().Cards[index].Effects[0].Extension==effect.Extension,"Host extension loaded through native lobby "+mode);
            var restored=RunState.FromSerializable(lobby.Run);Check(restored.Players.Count==2&&restored.GameMode==mode,"Full native save restored "+mode);
            lobby.CleanUp(true);Check(ModularRuntime.Active==null&&ConfigurationJson.Write(ModularRuntime.Draft)==before,"Local profile restored after loaded lobby "+mode);
            var envelope=ConfigurationJson.Read<RunConfigurationEnvelope>(SnapshotCodec.Decode(ModularRuntime.SnapshotPayload(save)));
            var wrongJson=envelope.ConfigurationJson.Replace(effect.Extension!.Sha256,new string('0',64));
            var wrong=envelope with{ConfigurationJson=wrongJson,Sha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(wrongJson)))};
            save.Modifiers.Single(m=>m.Id?.ToString()==ModularRuntime.SnapshotId).Props!.strings=[new("Payload",SnapshotCodec.Encode(ConfigurationJson.Write(wrong)))];
            Fails(()=>ModularRuntime.PrepareHostLoad(save),"不匹配");Check(ModularRuntime.Active==null&&ConfigurationJson.Write(ModularRuntime.Draft)==before,"Rejected load cannot change local state "+mode);
        }
        ModularRuntime.SelectProfile(id);
        // Actual new-run reception path: local selection differs, dependency validation precedes activation.
        ModularRuntime.Start("extension-host");var payload=ModularRuntime.ExportActiveSnapshot();ModularRuntime.End();ModularRuntime.SelectProfile("builtin-history-114");
        var marker=(BetterCardsFool_113_RunSnapshot)ModelDb.GetById<ModifierModel>(ModelDb.GetId<BetterCardsFool_113_RunSnapshot>()).ToMutable();marker.Payload=payload;
        var modifiers=new List<ModifierModel>{marker};ReceiveHostConfigurationPatch.Prefix("extension-host",ref modifiers);
        Check(ModularRuntime.Active!.Read().Cards[index].Effects[0].Extension==effect.Extension&&modifiers.Count==0,"Client receives host extension config");ModularRuntime.End();
        var parent=new Control();root.AddChild(parent);ModularEditorOverlay.Open(parent);
        await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var editor=parent.GetNode<ModularEditorOverlay>("BetterCardsModuleEditor");
        AccessTools.Method(typeof(ModularEditorOverlay),"AddCard").Invoke(editor,null);
        AccessTools.Method(typeof(ModularEditorOverlay),"ShowModuleChooser").Invoke(editor,null);
        var picker=(Tree)AccessTools.Field(typeof(ModularEditorOverlay),"_modulePicker").GetValue(editor)!;
        var entries=picker.GetRoot().GetChildren().Select(item=>item.GetText(0)).ToArray();
        Check(entries.Any(t=>t.Contains("余牌打击")&&t.Contains("示例动作包")),"Workshop auto collection and owner label");
        Check(WorkshopSearch.Index("余牌打击").Contains("ypdj"),"Extension pinyin searchable");
        IEnumerable<Node> Descendants(Node n)=>n.GetChildren().SelectMany(c=>new[]{c}.Concat(Descendants(c)));
        var search=Descendants(editor).OfType<LineEdit>().Last(l=>l.PlaceholderText.StartsWith("搜索效果、"));search.Text="ypdj";search.EmitSignal(LineEdit.SignalName.TextChanged,"ypdj");
        Check(picker.GetRoot().GetChildCount()==1&&picker.GetSelected().GetMetadata(0).AsString()==strikeId,"Actual picker pinyin filter");
        editor.GetNode<ConfirmationDialog>("ModuleChooser").EmitSignal(ConfirmationDialog.SignalName.Confirmed);
        var draft=editor.CaptureProfileDraft();Check(draft.Cards.Last().Effects.Single().Extension==effect.Extension,"UI add and capture stamp dependency");
        parent.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        ModularRuntime.DeleteProfile(id);ModularRuntime.DeleteProfile(imported.Id);
        GD.Print($"PASS: {_checks} extension checks: native independent loader, registration, schema/dependencies, share codes, partial copy, real combat/preview/upgrades, card saves, native handshake, host configuration and workshop.");
    }
    private sealed class LoadListener:ILoadRunLobbyListener
    {
        public void PlayerConnected(LoadRunLobbyPlayer p){}public void RemotePlayerDisconnected(ulong id){}
        public Task<bool> ShouldAllowRunToBegin()=>Task.FromResult(true);public void BeginRun(){}
        public void PlayerReadyChanged(ulong id){}public void LocalPlayerDisconnected(NetErrorInfo info){}
    }
    private sealed class HandshakeHandler: IHandshakeHandler
    {
        public NetGameType Type=>NetGameType.Host;
        public bool Success;public NetErrorInfo? Error;
        public void SendHandshakeMessage(ulong id,PacketWriter writer){}
        public void HandshakeFailed(ulong id,NetErrorInfo error)=>Error=error;
        public void HandshakeSucceeded(ulong id,PeerVersionInfo info)=>Success=true;
    }
    private static void Handshakes()
    {
        var list=ModManager.GetGameplayRelevantModNameList()!;var token=list.Single(x=>x.StartsWith("BetterCards扩展:"));
        Check(token.Contains("BetterCardsExampleActions-1.0.0-API1-")&&token.EndsWith(ActionExtensions.CreateEffect("Ext.BetterCardsExampleActions.HandStrike","e").Extension!.Sha256),"Native handshake includes full DLL hash");
        foreach(var kind in new[]{"same","missing","version","api","hash"}){
            var remote=list.ToList();if(kind=="missing")remote.Remove(token);if(kind=="version")remote[remote.IndexOf(token)]=token.Replace("-1.0.0-","-2.0.0-");if(kind=="hash")remote[remote.IndexOf(token)]=token[..^64]+new string('0',64);
            if(kind=="api")remote[remote.IndexOf(token)]=token.Replace("-API1-","-API2-");
            var local=new PeerVersionInfo{version="0.115.0",gameplayAffectingMods=list,idDatabaseHash=123};
            var handler=new HandshakeHandler();var manager=new HandshakeManager(handler,local,new PacketWriter{WarnOnGrow=false});manager.BeginHandshakeFor(2);
            var writer=new PacketWriter{WarnOnGrow=false};HandshakeManager.WriteHandshakeMessage(2,local with{gameplayAffectingMods=remote},writer);
            var reader=new PacketReader();reader.Reset(writer.Buffer);manager.HandshakeMessageReceived(2,reader);
            Check(kind=="same"?handler.Success&&handler.Error==null:!handler.Success&&handler.Error!=null,"Native connection check "+kind);
        }
    }
    internal static void PrepareMissing()
    {
        var config=HistoricalProfiles.Read().Single(p=>p.Id=="builtin-history-114").Document.Configuration;
        var i=config.Cards.FindIndex(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");
        config.Cards[i]=config.Cards[i] with{Effects=[new(){InstanceId="e",Template="Ext.Absent.Test",Extension=new("Absent","1.0.0",1,new string('A',64)),Target=EffectTarget.SelectedEnemy}]};
        System.IO.File.WriteAllText(ModularRuntime.ProfilesPath,ConfigurationJson.Write(new ConfigurationLibrary(1,"missing-extension",[new("missing-extension","缺失扩展示例",config)])));
    }
    internal static void CheckMissing()
    {
        Check(ModularRuntime.Ready&&ModularRuntime.StartupProfileNotice?.Contains("Absent")==true,"Cold start falls back with explanation");
        Check(ModularRuntime.Profiles.Profiles.Any(p=>p.Id=="missing-extension"),"Unavailable profile preserved");
        Fails(()=>ModularRuntime.SelectProfile("missing-extension"),"缺少扩展");
        GD.Print($"PASS: {_checks} missing-extension cold-start checks.");
    }
}
