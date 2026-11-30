using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Saves.Runs;

static class FlexibleSmoke
{
    internal static async Task Run(Node parent)
    {
        var checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Flexible engine: "+why);checks++;}
        var previous=ModularRuntime.Profiles.SelectedId;
        var cfg=ModularRuntime.AllDefaults;var source=cfg.Cards.Single(c=>c.Replaces=="CARD.ANGER");
        var copy=CustomCards.Copy(source);cfg.Cards.Add(copy);cfg.Cards.RemoveAll(c=>c.Replaces=="CARD.SIDESTEP");
        var profile=ModularRuntime.CreateProfile("自由卡牌 UI 测试",cfg);ModularRuntime.SelectProfile(profile);
        using(var b=new RoleMechanismSmoke.Battle("custom-copy")){
            b.Reset();var canonical=ModelDb.GetById<CardModel>(ModelId.Deserialize(copy.Id));
            var card=(FoolPrototypeCard)b.State.CreateCard(canonical,b.Player);PileType.Play.GetPile(b.Player).AddInternal(card,silent:true);
            Check(ResourceLoader.Exists(card.PortraitPath),"Copied portrait");
            Check(card.GetDescriptionForPile(PileType.None).Length>0,"Custom description");
            var hp=b.Enemy.CurrentHp;await b.Play(card);
            Check(hp-b.Enemy.CurrentHp==6,"Custom module damage");
            Check(b.Player.PlayerCombatState!.DiscardPile.Cards.Any(c=>c.Id==card.Id&&!ReferenceEquals(c,card)),"Copy-self lost custom identity");
            card.UpgradeInternal(true);card.IncreasePermanentGrowth("retained",4);
            var saved=card.ToSerializable();var writer=new PacketWriter();saved.Serialize(writer);writer.WriteInt(456,16);
            var reader=new PacketReader();reader.Reset(writer.Buffer);var decoded=new SerializableCard();decoded.Deserialize(reader);
            Check(decoded.Id==card.Id&&reader.ReadInt(16)==456&&reader.BitPosition==writer.BitPosition,"Native card packet alignment");
            var restored=(FoolPrototypeCard)CardModel.FromSerializable(decoded);
            Check(restored.Id==card.Id&&restored.CurrentUpgradeLevel==1&&restored.GetPermanentGrowth("retained")==4,"Native custom card restore");
            Check(!ModularRuntime.Pool("Silent").AllCards.Any(c=>c.Id.ToString().Contains("SIDESTEP")),"Deleted original returned");
        }
        var host=new Control();parent.AddChild(host);host.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);ModularEditorOverlay.Open(host);
        await parent.ToSignal(parent.GetTree(),SceneTree.SignalName.ProcessFrame);
        var editor=host.GetNode<ModularEditorOverlay>("BetterCardsModuleEditor");
        T Field<T>(string name)=>(T)AccessTools.Field(typeof(ModularEditorOverlay),name).GetValue(editor)!;
        void Call(string name,params object?[] args)=>AccessTools.Method(typeof(ModularEditorOverlay),name).Invoke(editor,args);
        CardConfiguration Draft()=>Field<CardConfiguration>("_draft");
        Call("FocusCard",copy.Id);Call("CopyCard");var copiedId=Field<string>("_selected");
        Check(copiedId!=copy.Id&&Draft().Cards.Count==555,"UI copied card");
        Field<LineEdit>("_name").Text="独立副本测试";Field<LineEdit>("_startingCopies").Text="2";Field<CheckBox>("_rewardEligible").ButtonPressed=false;
        Call("Save");Check(Field<Label>("_status").Text.StartsWith("已保存"),"UI save copied card: "+Field<Label>("_status").Text);
        Check(ModularRuntime.Draft.Cards.Single(c=>c.Id==copiedId) is{Name:"独立副本测试",StartingCopies:2,RewardEligible:false},"UI membership fields");
        Check(ModularRuntime.Draft.Cards.Single(c=>c.Id==copy.Id).Name==copy.Name,"Copy edits leaked");
        Call("DeleteCard");Check(!Draft().Cards.Any(c=>c.Id==copiedId),"UI delete");Call("UndoDelete");Check(Draft().Cards.Any(c=>c.Id==copiedId),"Undo kept identity");
        Call("DeleteCard");Call("Save");Check(ModelDb.GetByIdOrNull<CardModel>(ModelId.Deserialize(copiedId))==null,"Saved delete registry");
        Call("AddCard");var blank=Field<string>("_selected");Call("Save");
        Check(ModularRuntime.Draft.Cards.Single(c=>c.Id==blank).Effects.Count==0,"Blank card rejected");
        Check(ResourceLoader.Exists(ModelDb.GetById<CardModel>(ModelId.Deserialize(blank)).PortraitPath),"Blank art fallback");
        Field<LineEdit>("_startingCopies").Text="1.5";Call("Save");Check(Field<Label>("_status").Text.StartsWith("输入未保存"),"Fractional starter count accepted");Field<LineEdit>("_startingCopies").Text="0";
        host.QueueFree();await parent.ToSignal(parent.GetTree(),SceneTree.SignalName.ProcessFrame);
        var empty=ModularRuntime.DefaultsFor("0.113");empty.Cards.RemoveAll(c=>c.Replaces is not ("CARD.JOY" or "CARD.SADNESS"));var emptyId=ModularRuntime.CreateProfile("最小方案测试",empty);ModularRuntime.SelectProfile(emptyId);
        host=new Control();parent.AddChild(host);ModularEditorOverlay.Open(host);editor=host.GetNode<ModularEditorOverlay>("BetterCardsModuleEditor");
        Check(Field<ItemList>("_cards").ItemCount==2,"Minimal editor");Call("DeleteCard");Call("DeleteCard");Check(Draft().Cards.Count==0,"Delete last card");Call("Save");Check(Field<Label>("_status").Text.StartsWith("保存失败"),"Missing external token accepted");
        Call("AddCard");Call("DeleteCard");Call("UndoDelete");Check(Draft().Cards.Count==1,"Recreate empty draft");
        host.QueueFree();ModularRuntime.SelectProfile(previous);ModularRuntime.DeleteProfile(profile);ModularRuntime.DeleteProfile(emptyId);
        GD.Print($"PASS: {checks} real Godot checks for custom card execution, native serialization, editor add/copy/delete/undo, membership and empty profiles.");
    }
}
