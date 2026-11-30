using BetterCards.Core;
using Godot;

namespace BetterCards.Modular;

internal static class CardPaintingGeometry
{
    // 0.114 card.tscn: normal Portrait 250x190; AncientPortrait 598x842 at half scale.
    // Ordinary cards share the rectangle; their native frame/border supplies the type-specific silhouette.
    internal static Vector2I CanvasSize(ModularCardDefinition card)=>card.Rarity=="Ancient"?new(1196,1684):new(1000,760);
    internal static Image? ReadTexture(Texture2D? texture)
    {
        if(texture==null)return null;
        // AtlasTexture.GetImage tries to crop before decompressing. Native compressed atlases
        // must instead be decoded first, then cropped with their padding preserved.
        if(texture is AtlasTexture atlas){
            using var source=ReadTexture(atlas.Atlas);
            if(source==null)return null;
            var region=atlas.Region;
            if(region.Size==Vector2.Zero)region=new(Vector2.Zero,source.GetSize());
            var result=Image.CreateEmpty(atlas.GetWidth(),atlas.GetHeight(),false,Image.Format.Rgba8);result.Fill(Colors.Transparent);
            result.BlitRect(source,new Rect2I((Vector2I)region.Position,(Vector2I)region.Size),(Vector2I)atlas.Margin.Position);
            return result;
        }
        var image=texture.GetImage();
        if(image==null)return null;
        if(image.IsCompressed()&&image.Decompress()!=Error.Ok){image.Dispose();throw new InvalidDataException("这张卡图无法解压为绘图画布。");}
        image.Convert(Image.Format.Rgba8);return image;
    }
    internal static Image Fit(Image? source,Vector2I size,Color paper)
    {
        var result=Image.CreateEmpty(size.X,size.Y,false,Image.Format.Rgba8);result.Fill(paper);
        if(source==null||source.IsEmpty())return result;
        using var scaled=(Image)source.Duplicate();
        if(scaled.IsCompressed()&&scaled.Decompress()!=Error.Ok)throw new InvalidDataException("这张卡图无法解压为绘图画布。");
        scaled.Convert(Image.Format.Rgba8);
        // Crop before scaling so an extremely wide/tall imported image cannot allocate a giant intermediate.
        float ratio=(float)size.X/size.Y;
        int width=Math.Min(scaled.GetWidth(),Math.Max(1,(int)Math.Round(scaled.GetHeight()*ratio)));
        int height=Math.Min(scaled.GetHeight(),Math.Max(1,(int)Math.Round(scaled.GetWidth()/ratio)));
        using var crop=scaled.GetRegion(new Rect2I((scaled.GetWidth()-width)/2,(scaled.GetHeight()-height)/2,width,height));
        crop.Resize(size.X,size.Y,Image.Interpolation.Lanczos);
        result.BlitRect(crop,new Rect2I(Vector2I.Zero,size),Vector2I.Zero);
        return result;
    }
    internal static Vector2 ToTexture(Vector2 point,Vector2 controlSize,Vector2 textureSize)
    {
        float scale=Math.Min(controlSize.X/textureSize.X,controlSize.Y/textureSize.Y);
        return scale>0?(point-(controlSize-textureSize*scale)/2)/scale:new(-1,-1);
    }
}
