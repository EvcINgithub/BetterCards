using BetterCards;
using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using System.Reflection;
internal static class CardVisualSmoke
{
    internal static void BindNativeScripts()=>typeof(Node).Assembly.GetType("Godot.Bridge.ScriptManagerBridge")!.GetMethod("LookupScriptsInAssembly",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static)!.Invoke(null,[typeof(NCard).Assembly]);
    internal static async Task Run(Node root)
    {
        var checks=0;void Check(bool ok,string why){if(!ok)throw new Exception("Card visuals: "+why);checks++;}
        root.GetTree().Root.GuiEmbedSubwindows=true;
        var parent=new Control{Theme=CardEditorOverlay.CreateTheme()};root.AddChild(parent);parent.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var scene=ResourceLoader.Load<PackedScene>("res://scenes/cards/card.tscn");
        var node=scene.Instantiate<NCard>();parent.AddChild(node);node.Position=new(400,350);
        TextureRect Part(string name)=>node.GetNode<TextureRect>("%"+name);
        var baseline=ModularRuntime.AllDefaults.Cards.Single(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");
        var original=ConfigurationJson.Write(ModularRuntime.Draft);
        foreach(var type in new[]{"Attack","Skill","Power","Status","Curse","Quest"})foreach(var x in new[]{false,true}){
            var definition=baseline with{CardType=type,Cost=new(0),XCost=x,StarCost=new(0),StarXCost=x,Keywords=["Unplayable"]};
            node.Model=CustomCards.ArtPreview(definition);node.UpdateVisuals(PileType.None,CardPreviewMode.Normal);
            Check(!Part("EnergyIcon").Visible&&!Part("UnplayableEnergyIcon").Visible&&!Part("StarIcon").Visible&&!Part("UnplayableStarIcon").Visible,"Unplayable cost hidden "+type+x);
            Check(node.Model.EnergyCost.Canonical==0&&node.Model.Keywords.Contains(CardKeyword.Unplayable),"Presentation did not change rule "+type+x);
        }
        node.Model=CustomCards.ArtPreview(baseline with{Cost=new(0),Keywords=[]});node.UpdateVisuals(PileType.None,CardPreviewMode.Normal);
        Check(Part("EnergyIcon").Visible,"Reused card node restores playable zero-cost icon");
        node.Model=CustomCards.ArtPreview(baseline with{XCost=true,Keywords=[]});node.UpdateVisuals(PileType.None,CardPreviewMode.Normal);
        Check(Part("EnergyIcon").Visible,"Playable X cost remains");
        var selected=ModularRuntime.Profiles.SelectedId;var upgradeConfig=ModularRuntime.AllDefaults;
        upgradeConfig.Cards[upgradeConfig.Cards.FindIndex(c=>c.Id==baseline.Id)]=baseline with{Cost=new(0),Keywords=["Unplayable"],KeywordChanges=[new(1,"Unplayable",false)]};
        var upgradeProfile=ModularRuntime.CreateProfile("费用显示测试",upgradeConfig);ModularRuntime.SelectProfile(upgradeProfile);
        var upgrade=(FoolPrototypeCard)ModelDb.GetById<CardModel>(ModelId.Deserialize(baseline.Id)).ToMutable();
        node.Model=upgrade;node.UpdateVisuals(PileType.None,CardPreviewMode.Normal);Check(!Part("EnergyIcon").Visible,"Before upgrade hidden");
        upgrade.UpgradeInternal(true);node.UpdateVisuals(PileType.None,CardPreviewMode.Normal);Check(Part("EnergyIcon").Visible,"Upgrade removing unplayable restores icon");
        using(var battle=new RoleMechanismSmoke.Battle("unplayable-cost","Ironclad")){
            var hand=battle.Add("StrikeIronclad");node.Model=hand;node.UpdateVisuals(PileType.Hand,CardPreviewMode.Normal);
            Check(!Part("EnergyIcon").Visible&&!Part("UnplayableEnergyIcon").Visible,"In-hand cost and slash hidden");
        }
        ModularRuntime.SelectProfile(selected);ModularRuntime.DeleteProfile(upgradeProfile);
        node.Model=RoleCatalog.Native("StrikeIronclad");node.UpdateVisuals(PileType.None,CardPreviewMode.Normal);Check(Part("EnergyIcon").Visible,"Native card unchanged");node.QueueFree();
        using(var nativeArt=CardPaintingGeometry.ReadTexture(RoleCatalog.Native("StrikeIronclad").Portrait)){
            Check(nativeArt!=null&&!nativeArt.IsCompressed()&&nativeArt.GetSize()==RoleCatalog.Native("StrikeIronclad").Portrait.GetSize(),"Native compressed atlas decoded and cropped");
            Check(nativeArt!.GetData().Where((_,i)=>i%4==3).Any(a=>a>0),"Native painting starts with visible pixels");
        }
        using(var source=Image.CreateEmpty(64,32,false,Image.Format.Rgba8)){
            source.Fill(Colors.Red);source.FillRect(new Rect2I(32,0,32,32),Colors.Green);
            using var texture=ImageTexture.CreateFromImage(source);using var atlas=new AtlasTexture{Atlas=texture,Region=new(32,0,32,32),Margin=new(3,4,6,8)};
            using var decoded=CardPaintingGeometry.ReadTexture(atlas);using var native=atlas.GetImage();
            // Native GetImage returns only Region; rendering uses the texture size and Margin.
            using var region=decoded!.GetRegion(new Rect2I(3,4,32,32));
            Check(decoded.GetSize()==new Vector2I(38,40)&&decoded.GetPixel(0,0).A==0&&decoded.GetPixel(37,39).A==0&&region.GetData().SequenceEqual(native.GetData()),"Atlas region pixels and rendered padding preserved");
        }
        using(var narrow=Image.CreateEmpty(4096,1,false,Image.Format.Rgba8)){
            narrow.Fill(Colors.Red);using var fitted=CardPaintingGeometry.Fit(narrow,new(1000,760),Colors.Black);
            Check(fitted.GetSize()==new Vector2I(1000,760)&&fitted.GetPixel(500,380).R>.8f,"Extreme aspect image fitted without oversized intermediate");
        }
        using var input=Image.CreateEmpty(576,360,false,Image.Format.Rgba8);input.Fill(new Color("#203858"));
        input.FillRect(new Rect2I(200,0,176,360),new Color("#52C44B"));
        foreach(var rarity in new[]{"Common","Ancient"}){
            var card=baseline with{Rarity=rarity,Cost=new(0),Keywords=["Unplayable"]};
            var images=new Dictionary<string,Image>();Image? applied=null;var painter=new CardPainter();painter.Open(parent,card,"画布匹配测试",images,input,im=>applied=(Image)im.Duplicate());
            await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
            var view=(NCard)AccessTools.Field(typeof(CardPainter),"_cardView").GetValue(painter)!;
            var art=images[card.Id];var size=CardPaintingGeometry.CanvasSize(card);
            Check(art.GetSize()==size,"Canvas dimensions "+rarity);
            var portrait=view.GetNode<TextureRect>(rarity=="Ancient"?"%AncientPortrait":"%Portrait");
            Check(Math.Abs(portrait.Size.X/portrait.Size.Y-(float)size.X/size.Y)<.001,"Canvas matches real portrait ratio "+rarity);
            Check(!view.GetNode<TextureRect>("%EnergyIcon").Visible,"Painter uses same hidden cost rule");
            foreach(var pixel in new[]{new Vector2(40,40),(Vector2)size/2,new Vector2(size.X-40,size.Y-40)})Check(painter.ImagePoint(painter.PreviewPoint(pixel)).DistanceTo(pixel)<.1,"Brush map alignment "+rarity+" pixel="+pixel+" screen="+painter.PreviewPoint(pixel)+" actual="+painter.ImagePoint(painter.PreviewPoint(pixel))+" window="+painter.Size+" portrait="+portrait.Size);
            var preview=(TextureRect)AccessTools.Field(typeof(CardPainter),"_preview").GetValue(painter)!;
            var position=painter.PreviewPoint(new(80,80));preview.EmitSignal(Control.SignalName.GuiInput,new InputEventMouseButton{Position=position,ButtonIndex=MouseButton.Left,Pressed=true});
            Check(art.GetPixel(80,80).R>.8f,"Painting maps to correct pixel "+rarity);
            painter.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="撤销").EmitSignal(Button.SignalName.Pressed);Check(art.GetPixel(80,80).R<.8f,"Undo retains dimensions "+rarity);
            var toggle=(CheckButton)AccessTools.Field(typeof(CardPainter),"_canvasOnly").GetValue(painter)!;toggle.ButtonPressed=true;
            Check(painter.ImagePoint(painter.PreviewPoint(new(80,80))).DistanceTo(new(80,80))<.1,"Raw canvas brush map "+rarity);toggle.ButtonPressed=false;
            painter.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="应用到草稿").EmitSignal(Button.SignalName.Pressed);
            Check(applied?.GetSize()==size,"Applied image excludes frame "+rarity);applied?.Dispose();
            if(DisplayServer.GetName()!="headless"){
                for(int i=0;i<3;i++)await root.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                Check(await painter.SaveImage(ProjectSettings.GlobalizePath("res://../reference/checks/card-painter-"+rarity+".png"))==Error.Ok,"Native face export "+rarity);
                using var shot=root.GetViewport().GetTexture().GetImage();shot.SavePng(ProjectSettings.GlobalizePath("res://../reference/checks/card-painter-ui-"+rarity+".png"));
            }
            painter.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);foreach(var image in images.Values)image.Dispose();
        }
        Check(ConfigurationJson.Write(ModularRuntime.Draft)==original,"Detached previews do not change active definitions");
        parent.QueueFree();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);GC.Collect();GC.WaitForPendingFinalizers();await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
        GD.Print($"PASS: {checks} unplayable-cost and native-painting checks.");
    }
}




