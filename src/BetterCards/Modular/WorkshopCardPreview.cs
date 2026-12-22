using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards;
namespace BetterCards.Modular;

/// <summary>Native renderer shared by workshop and artwork manager. No database registration or owner.</summary>
internal sealed partial class WorkshopCardPreview:TextureRect
{
    private SubViewport? _viewport;
    private readonly string _previewKey=Guid.NewGuid().ToString("N");
    internal NCard? CardView {get;private set;}
    internal void ShowCard(ModularCardDefinition definition,int level=0,bool showSignature=false)
    {
        // Build and validate before replacing the last valid visual.
        var model=CustomCards.ArtPreview(definition,_previewKey);model.SetWorkshopPreviewLevel(level);
        if(showSignature)SignatureLibCompatibility.BindPreview(model,definition.Id);
        if(_viewport==null){
            _viewport=new(){Size=new(720,1000),TransparentBg=true,Disable3D=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(_viewport);
            CardView=ResourceLoader.Load<PackedScene>("res://scenes/cards/card.tscn").Instantiate<NCard>();
            _viewport.AddChild(CardView);CardView.Position=new(360,500);CardView.Scale=Vector2.One*2;
            Texture=_viewport.GetTexture();
        }
        CardView!.Model=model;CardView.UpdateVisuals(PileType.None,CardPreviewMode.Normal);
    }
    internal WorkshopCardPreview(){ExpandMode=ExpandModeEnum.IgnoreSize;StretchMode=StretchModeEnum.KeepAspectCentered;SizeFlagsVertical=SizeFlags.ExpandFill;CustomMinimumSize=new(0,210);MouseFilter=MouseFilterEnum.Stop;}
}
