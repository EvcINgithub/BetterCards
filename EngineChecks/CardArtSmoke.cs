using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using System.IO.Compression;

internal static class CardArtSmoke
{
    internal static async Task Run(Node root)
    {
        int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Card art: "+why);checks++;}
        bool render=DisplayServer.GetName()!="headless";root.GetTree().Root.GuiEmbedSubwindows=true;
        void Reject(Action action,string why){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("Accepted "+why);}
        T Field<T>(object obj,string field)=>(T)AccessTools.Field(obj.GetType(),field).GetValue(obj)!;
        string originalPath=ModularRuntime.ConfigPath;
        var originalModDirectory=WorkshopStorage.DirectoryOverride;
        var config=ModularRuntime.Draft;var card=config.Cards.First(c=>c.Replaces!=null);
        var native=ModelDb.All.OfType<CardModel>().First(c=>c is not FoolPrototypeCard&&c.Id.ToString()!=card.Replaces&&!c.Id.ToString().StartsWith("CARD.BETTER_CARDS_")&&ResourceLoader.Exists(c.PortraitPath));
        using var input=Image.CreateEmpty(96,64,false,Image.Format.Rgba8);input.Fill(new Color("#D9383A"));input.SetPixel(2,3,new Color("#3CA4E8"));
        var asset=CardArtStore.Save(input);var expected=System.IO.File.ReadAllBytes(CardArtStore.FilePath(asset));
        Check(CardArtwork.ValidAsset(asset)&&CardArtStore.Save(input)==asset,"Immutable content identity and deduplication");
        Check(CardArtStore.DirectoryPath==System.IO.Path.Combine(WorkshopStorage.DirectoryPath,"CardArt"),"Fixed directory in game user data");
        var artCard=card with{Artwork=new(Asset:asset)};
        var withArt=config with{Cards=config.Cards.Select(c=>c.Id==card.Id?artCard:c).ToList()};
        ModularRuntime.ValidateComplete(withArt);
        var plain=ConfigurationJson.Write(config);Check(!plain.Contains("artwork"),"Existing configuration serialization unchanged");
        var encoded=ConfigurationJson.Write(withArt);Check(encoded.Contains(asset)&&!encoded.Contains(Convert.ToBase64String(expected)),"Config contains references only, not image bytes");
        Check(ConfigurationJson.Read<CardConfiguration>(encoded).Cards.Single(c=>c.Id==card.Id).Artwork?.Asset==asset,"JSON reference roundtrip");
        Check(CustomCards.Copy(artCard).Artwork==artCard.Artwork,"Copy retains art reference");
        Check(SelectedCardTransfer.Build(config,withArt,new HashSet<string>{card.Id},false).Configuration.Cards.Single(c=>c.Id==card.Id).Artwork==artCard.Artwork,"Partial card transfer retains art");
        Reject(()=>ModularRuntime.ValidateComplete(withArt with{Cards=[artCard with{Artwork=new(Asset:"../escape.png")}]}),"path traversal reference");
        Reject(()=>ModularRuntime.ValidateComplete(withArt with{Cards=[artCard with{Artwork=new(asset,native.Id.ToString())}]}),"ambiguous reference");
        var directory=System.IO.Path.GetDirectoryName(originalPath)!;var pack=System.IO.Path.Combine(directory,"card-art.zip");
        var jpg=System.IO.Path.Combine(directory,"import.jpg");input.SaveJpg(jpg);var jpgAsset=CardArtStore.ImportImage(jpg);Check(CardArtStore.Texture(jpgAsset)!=null,"JPG import normalized to PNG");
        var webp=System.IO.Path.Combine(directory,"import.webp");input.SaveWebp(webp);Check(CardArtStore.Texture(CardArtStore.ImportImage(webp))!=null,"WebP import normalized to PNG");
        Check(CardArtStore.ImportImage(CardArtStore.FilePath(asset))==asset,"PNG import content deduplicated");
        var dup=withArt with{Cards=[artCard,CustomCards.Copy(artCard)]};
        Check(CardArtStore.ExportPack(dup,pack)==1,"Pack deduplicates shared images");
        using(var zip=ZipFile.OpenRead(pack))Check(zip.Entries.Count==2&&zip.Entries.All(e=>e.FullName=="manifest.json"||e.FullName==asset),"Pack contains only directory and image");
        var profileId=ModularRuntime.CreateProfile("卡图测试",withArt,"卡图与配置分开分享");
        var profileCode=ProfileShareCode.Encode(ModularRuntime.ExportProfile(profileId));
        var imported=ModularRuntime.ImportProfile(ProfileShareCode.Decode(profileCode),"ignore");
        Check(imported.Configuration.Cards.Single(c=>c.Id==card.Id).Artwork==artCard.Artwork,"Share-code import preserves reference");
        var before=ConfigurationJson.Write(ModularRuntime.Profiles);
        // Emulate another PC with an empty, fixed card-art folder, without touching real AppData.
        ModularRuntime.ConfigPathOverride=System.IO.Path.Combine(directory,"receiver",Guid.NewGuid().ToString("N"),"config.json");
        WorkshopStorage.DirectoryOverride=System.IO.Path.Combine(System.IO.Path.GetDirectoryName(ModularRuntime.ConfigPath)!,"mods","BetterCards");
        Check(CardArtStore.Missing(withArt)==1&&CardArtStore.Texture(asset)==null,"Config can arrive before its pictures");
        Check(CardArtPresentation.Preview(artCard)!=null,"Missing image falls back to native artwork");
        Check(CardArtStore.ImportPack(pack)==1&&System.IO.File.ReadAllBytes(CardArtStore.FilePath(asset)).SequenceEqual(expected),"Independent image-pack import restores exact file");
        Check(CardArtStore.Missing(withArt)==0&&CardArtStore.ImportPack(pack)==1,"Repeat image import is safe");
        Check(ConfigurationJson.Write(ModularRuntime.Profiles)==before,"Image import cannot change configuration library");
        var second=System.IO.Path.Combine(directory,"second.zip");Check(CardArtStore.ExportPack(withArt,second)==1,"Receiver can re-export referenced pictures");
        using(var loaded=Image.LoadFromFile(CardArtStore.FilePath(asset)))Check(loaded.GetPixel(2,3).B>0.8f&&loaded.GetWidth()==96,"Image pixels and dimensions preserved");
        var bad=System.IO.Path.Combine(directory,Guid.NewGuid()+"-bad-art.zip");
        using(var zip=ZipFile.Open(bad,ZipArchiveMode.Create)){
            using(var w=new StreamWriter(zip.CreateEntry("manifest.json").Open()))w.Write(ConfigurationJson.Write(new CardArtStore.Manifest("BetterCards.CardArt",1,[asset])));
            using(var w=zip.CreateEntry(asset).Open())w.Write(new byte[]{1,2,3});
        }
        Reject(()=>CardArtStore.ImportPack(bad),"corrupt PNG pack");
        Check(System.IO.File.ReadAllBytes(CardArtStore.FilePath(asset)).SequenceEqual(expected),"Rejected pack leaves existing image intact");
        var traversal=System.IO.Path.Combine(directory,Guid.NewGuid()+"-traversal-art.zip");
        using(var zip=ZipFile.Open(traversal,ZipArchiveMode.Create)){
            using(var w=new StreamWriter(zip.CreateEntry("manifest.json").Open()))w.Write(ConfigurationJson.Write(new CardArtStore.Manifest("BetterCards.CardArt",1,["../escape.png"])));
            using(var w=zip.CreateEntry("../escape.png").Open())w.Write(expected);
        }
        Reject(()=>CardArtStore.ImportPack(traversal),"archive traversal");
        // Rendering hooks must use the new image in both the hand and inspect-card screen.
        ModularRuntime.ConfigPathOverride=originalPath;WorkshopStorage.DirectoryOverride=originalModDirectory;var selected=ModularRuntime.Profiles.SelectedId;
        ModularRuntime.SelectProfile(profileId);var model=ModelDb.GetById<CardModel>(ModelId.Deserialize(card.Id));
        Check(model.Portrait==CardArtStore.Texture(asset)&&model.BigPortrait==CardArtStore.Texture(asset),"Normal and large portraits use custom texture");
        Check(!model.HasBetaPortrait,"Beta setting cannot hide custom image");
        var nativeCard=artCard with{Artwork=new(NativeCard:native.Id.ToString())};
        var nativeConfig=withArt with{Cards=withArt.Cards.Select(c=>c.Id==card.Id?nativeCard:c).ToList()};
        var nativeProfile=ModularRuntime.CreateProfile("复用卡图测试",nativeConfig);ModularRuntime.SelectProfile(nativeProfile);
        model=ModelDb.GetById<CardModel>(ModelId.Deserialize(card.Id));
        Check(model.PortraitPath==native.PortraitPath,"Native artwork reuse selects chosen portrait");
        Check(((FoolPrototypeCard)model).Definition.Replaces==card.Replaces&&((FoolPrototypeCard)model).Definition.SourceCard==card.SourceCard,"Artwork reuse cannot change gameplay family");
        Check(ConfigurationJson.Write(((FoolPrototypeCard)model).Definition.Effects)==ConfigurationJson.Write(card.Effects),"Artwork reuse cannot change actions");
        var parent=new Control();root.AddChild(parent);ModularEditorOverlay.Open(parent);await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var editor=parent.GetNode<ModularEditorOverlay>("BetterCardsModuleEditor");
        editor.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="更换 / 绘制卡图").EmitSignal(Button.SignalName.Pressed);
        var manager=editor.GetNode<CardArtWindow>("CardArtManager");Check(manager.Visible,"Card artwork manager opens");
        if(render){await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var screenshot=root.GetViewport().GetTexture().GetImage();Check(screenshot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/card-art-ui.png"))==Error.Ok,"Artwork UI rendered");}
        var editing=Field<string>(editor,"_selected");manager.Apply(new(Asset:asset));
        Check(editor.CaptureProfileDraft().Cards.Single(c=>c.Id==editing).Artwork?.Asset==asset,"Artwork assignment reaches unsaved editor draft");
        Check(ModularRuntime.Draft.Cards.Single(c=>c.Id==editing).Artwork?.Asset!=asset,"Preview does not overwrite saved config");
        manager.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="自己绘制卡图").EmitSignal(Button.SignalName.Pressed);
        var nested=manager.FindChildren("*","",true,false).OfType<CardPainter>().Single();Check(nested.Visible,"Drawing opens inside artwork manager");
        nested.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="清空画布").EmitSignal(Button.SignalName.Pressed);
        nested.EmitSignal(Window.SignalName.CloseRequested);var close=nested.GetChildren().OfType<ConfirmationDialog>().Single();Check(close.Visible&&!nested.IsQueuedForDeletion(),"Unapplied painting requires close confirmation");close.EmitSignal(ConfirmationDialog.SignalName.Canceled);
        nested.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="应用到草稿").EmitSignal(Button.SignalName.Pressed);
        var nestedAsset=editor.CaptureProfileDraft().Cards.Single(c=>c.Id==editing).Artwork?.Asset;
        Check(nestedAsset!=null&&System.IO.File.Exists(CardArtStore.FilePath(nestedAsset)),"Nested painter applies artwork to editor");
        nested.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);manager.Apply(new(Asset:asset));
        manager.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="复用已有卡图").EmitSignal(Button.SignalName.Pressed);
        var reuse=manager.GetNode<ConfirmationDialog>("ReuseCardArt");Check(reuse.Visible&&reuse.FindChildren("*","ItemList",true,false).OfType<ItemList>().Single().ItemCount>100,"Reuse picker contains native and stored artwork");reuse.QueueFree();
        manager.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var profiles=new ModularProfilesOverlay(editor);parent.AddChild(profiles);
        AccessTools.Field(profiles.GetType(),"_selected").SetValue(profiles,nativeProfile);
        var uiPack=System.IO.Path.Combine(directory,"ui-art.zip");profiles.ExportArtPack(uiPack);
        Check(System.IO.File.Exists(uiPack)&&CardArtStore.ImportPack(uiPack)==1,"Profile UI exports current unsaved card art separately");
        var profilesBefore=ConfigurationJson.Write(ModularRuntime.Profiles);profiles.ImportArtPack(uiPack);
        Check(ConfigurationJson.Write(ModularRuntime.Profiles)==profilesBefore,"Profile UI artwork import leaves profiles intact");profiles.QueueFree();
        var artImages=new Dictionary<string,Image>();var painter=new CardPainter();string? painted=null;
        painter.Open(editor,card,"测试绘制",artImages,input,image=>painted=CardArtStore.Save(image));
        await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var preview=Field<TextureRect>(painter,"_preview");var face=Field<SubViewport>(painter,"_face");
        var pos=painter.PreviewPoint(new Vector2(80,80));
        preview.EmitSignal(Control.SignalName.GuiInput,new InputEventMouseButton{Position=pos,ButtonIndex=MouseButton.Left,Pressed=true});
        Check(artImages[card.Id].GetPixel(80,80).R>0.8f,"Paint stroke reaches illustration");
        painter.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="应用到草稿").EmitSignal(Button.SignalName.Pressed);
        Check(painted!=null&&System.IO.File.Exists(CardArtStore.FilePath(painted)),"Drawing applied as persistent art file");
        using(var drawing=Image.LoadFromFile(CardArtStore.FilePath(painted!)))Check(drawing.GetSize()==CardPaintingGeometry.CanvasSize(card),"Applied artwork excludes card frame and text");
        painter.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        var carrier=ModelDb.GetById<CardModel>(CustomCards.CarrierId);
        var invalid=new CardArtWindow();invalid.Open(editor,card with{Cost=new(999)},_=>throw new Exception("Invalid preview applied artwork"));
        invalid.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="自己绘制卡图").EmitSignal(Button.SignalName.Pressed);
        Check(Field<Label>(invalid,"_status").Text.StartsWith("无法生成整卡预览"),"Invalid draft reports failure without escaping the UI");
        Check(ReferenceEquals(carrier,ModelDb.GetById<CardModel>(CustomCards.CarrierId)),"Failed preview restores canonical carrier");
        invalid.QueueFree();parent.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);foreach(var image in artImages.Values)image.Dispose();
        ModularRuntime.SelectProfile(selected);ModularRuntime.DeleteProfile(profileId);ModularRuntime.DeleteProfile(imported.Id);ModularRuntime.DeleteProfile(nativeProfile);
        GD.Print($"PASS: {checks} card artwork checks (drawing, importing, reuse, portraits, separate transfer, fixed folder and invalid archives).");
    }
}

