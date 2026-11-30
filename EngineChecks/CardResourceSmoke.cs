using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Managers;

internal static class CardResourceSmoke
{
    internal static async Task Run(Node root)
    {
        var prefs=(PrefsSaveManager)AccessTools.Field(typeof(SaveManager),"_prefsSaveManager").GetValue(SaveManager.Instance)!;
        prefs.Prefs??=new PrefsSave();
        var gameAssembly=typeof(CardModel).Assembly;
        var originals=gameAssembly.GetTypes()
            .Where(t=>!t.IsAbstract && t.IsSubclassOf(typeof(CardModel)))
            .Select(t=>ModelDb.GetByIdOrNull<CardModel>(ModelDb.GetId(t)))
            .OfType<CardModel>().ToArray();
        var overlayCards=originals.Where(c=>c.HasBuiltInOverlay).ToArray();
        GD.Print($"Native cards: {originals.Length}. Built-in overlays: {string.Join(", ",overlayCards.Select(c=>c.Id))}");
        var errors=new HashSet<string>();
        var missingPortraits=new Dictionary<string,string>();
        var missingBigPortraits=new Dictionary<string,string>();
        var checkedPaths=new Dictionary<string,bool>();
        var seenIds=new HashSet<ModelId>();
        var views=0;
        var view=ResourceLoader.Load<PackedScene>("res://scenes/cards/card.tscn").Instantiate<NCard>();
        root.AddChild(view);

        void CheckFace(FoolPrototypeCard model)
        {
            var path=model.PortraitPath;
            var sourceId=model.Definition.SourceCard??model.Definition.Replaces??model.DefinitionId;
            if(path==CardModel.MissingPortraitPath)missingPortraits.TryAdd(sourceId,model.Definition.Name);
            var large=model.BigPortrait;
            if(model.Portrait==null || large==null)throw new InvalidDataException("Missing portrait: "+path);
            if(path!=CardModel.MissingPortraitPath && large.ResourcePath==CardModel.MissingPortraitPath)
                missingBigPortraits.TryAdd(sourceId,model.Definition.Name);
            view.Model=model;
            view.UpdateVisuals(PileType.None,CardPreviewMode.Normal);
            if(model.Original?.HasBuiltInOverlay==true && (!model.HasBuiltInOverlay || !view.OverlayContainer.GetChildren().Any(n=>n.SceneFilePath==model.Original.OverlayPath)))
                throw new InvalidDataException("Missing source overlay: "+model.Original.OverlayPath);
            views++;
        }

        try{
            foreach(var profile in BundledProfileCatalog.Current()){
                ModularRuntime.SelectProfile(profile.Id);
                var cards=ModularRuntime.Cards;
                foreach(var card in cards){
                    seenIds.Add(card.Id);
                    try{
                        foreach(var path in card.RunAssetPaths){
                            if(!checkedPaths.TryGetValue(path,out var exists))checkedPaths[path]=exists=ResourceLoader.Exists(path);
                            if(!exists)errors.Add($"{card.Id} | missing declared run asset {path}");
                        }
                        CheckFace(card);
                        if(card.MaxUpgradeLevel>0){
                            var preview=CustomCards.ArtPreview(card.Definition,"RESOURCE_TEST");
                            preview.SetWorkshopPreviewLevel(1);
                            CheckFace(preview);
                        }
                    }catch(Exception ex){errors.Add($"{card.Id} {card.Definition.Name} | {ex.GetBaseException().Message}");}
                }
                GD.Print($"Checked {profile.Name}: {cards.Count} definitions");
                await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
            }
            var science=ModularRuntime.Cards.Single(c=>c.Definition.Replaces=="CARD.MAD_SCIENCE").Definition;
            foreach(var type in new[]{"Attack","Skill","Power","Status","Curse","Quest"}){
                try{
                    var model=CustomCards.ArtPreview(science with{CardType=type},"SCIENCE_TYPE");
                    view.Model=model;
                    view.UpdateVisuals(PileType.None,CardPreviewMode.Normal);
                }catch(Exception ex){errors.Add($"Edited {science.Name} ({type}): {ex.GetBaseException().Message}");}
            }
        }finally{view.Free();}
        foreach(var (id,title) in missingPortraits.OrderBy(pair=>pair.Key))GD.Print($"Default portrait: {id} {title}");
        foreach(var (id,title) in missingBigPortraits.OrderBy(pair=>pair.Key))GD.Print($"Default large portrait only: {id} {title}");
        foreach(var error in errors.Order())GD.Print("Card resource failure: "+error);
        GD.Print($"Card resource audit: {seenIds.Count} distinct IDs, {views} card views, {checkedPaths.Count} declared assets, {missingPortraits.Count} default portraits, {errors.Count} distinct failures.");
        if(errors.Count!=0)throw new InvalidDataException("Card resource checks failed.");
    }
}
