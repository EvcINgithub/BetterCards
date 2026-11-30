using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards;
namespace BetterCards.Modular;

internal sealed partial class CardPainter : Window
{
    private Vector2I _artSize;
    private NCard _cardView=null!;
    private TextureRect _portrait=null!;
    private readonly CheckButton _canvasOnly=new(){Text="只看纯画布"};
    private readonly SubViewport _face=new(){Disable3D=true,TransparentBg=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};
    private readonly TextureRect _preview=new(){ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,SizeFlagsVertical=Control.SizeFlags.ExpandFill,CustomMinimumSize=new(0,200)};
    private readonly Stack<Image> _undo=new();
    private readonly ColorPickerButton _ink=new(){Color=new Color("#F2C94C")};
    private readonly SpinBox _brush=new(){MinValue=2,MaxValue=72,Value=12,Step=1};
    private readonly CheckButton _erase=new(){Text="橡皮"};
    private readonly Label _status=new(){AutowrapMode=TextServer.AutowrapMode.WordSmart};
    private Image _art=null!;
    private ImageTexture _texture=null!;
    private Vector2? _last;
    private string _fileName="卡面";
    private readonly Color _paper=new("#302C29");
    private bool _dirty;
    private Action<Image>? _apply;
    private void ApplyPainting(){if(_apply==null)return;_apply(_art);_dirty=false;_status.Text="插画已应用到当前草稿，返回工坊点击「保存方案」后生效。";}
    private void RequestClose()
    {
        if(!_dirty){QueueFree();return;}
        var dialog=new ConfirmationDialog{Title="还有未应用的绘制内容",DialogText="直接关闭将丢弃本次未应用的绘制内容。",OkButtonText=_apply!=null?"应用到草稿并关闭":"继续绘制",CancelButtonText="继续绘制",DialogHideOnOk=false};AddChild(dialog);
        dialog.AddButton("放弃绘制并关闭",true,"discard");dialog.CustomAction+=_=>QueueFree();dialog.Canceled+=dialog.QueueFree;
        dialog.Confirmed+=()=>{try{if(_apply!=null){ApplyPainting();QueueFree();}else dialog.QueueFree();}catch(Exception ex){dialog.DialogText="应用失败："+ex.Message;}};dialog.PopupCenteredClamped(new Vector2I(560,240),.9f);
    }

    internal void Open(Control owner, ModularCardDefinition card,string title,Dictionary<string,Image> paintings,Image? initial=null,Action<Image>? apply=null)
    {
        Title="卡面绘制 · "+title;Transient=true;Exclusive=true;Theme=owner.Theme;Size=new(860,820);_apply=apply;
        owner.AddChild(this);
        _artSize=CardPaintingGeometry.CanvasSize(card);
        if(!paintings.TryGetValue(card.Id,out var art)||art.GetSize()!=_artSize){
            var converted=CardPaintingGeometry.Fit(art??initial,_artSize,_paper);
            art?.Dispose();art=converted;paintings[card.Id]=art;
        }
        _art=art;_texture=ImageTexture.CreateFromImage(_art);
        _fileName=string.Concat(title.Select(ch=>System.IO.Path.GetInvalidFileNameChars().Contains(ch)?'_':ch));
        var panel=new PanelContainer();AddChild(panel);panel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new("#181C24"),BorderColor=new("#C59B5F"),BorderWidthLeft=1,BorderWidthRight=1,BorderWidthTop=1,BorderWidthBottom=1,ContentMarginLeft=10,ContentMarginRight=10,ContentMarginTop=10,ContentMarginBottom=10});
        var layout=new VBoxContainer();panel.AddChild(layout);
        var bar=new HFlowContainer();layout.AddChild(bar);
        bar.AddChild(new Label{Text="画笔"});bar.AddChild(_ink);bar.AddChild(new Label{Text="粗细"});bar.AddChild(_brush);bar.AddChild(_erase);
        void Button(string name,Action action){var b=new Button{Text=name};b.Pressed+=action;bar.AddChild(b);}
        Button("撤销",()=>{if(_undo.TryPop(out var old)){_art.BlitRect(old,new Rect2I(Vector2I.Zero,_artSize),Vector2I.Zero);old.Dispose();_texture.Update(_art);_dirty=true;}});
        Button("清空画布",()=>{_undo.Push((Image)_art.Duplicate());_art.Fill(_paper);_texture.Update(_art);_dirty=true;});
        if(apply!=null)Button("应用到草稿",()=>{try{ApplyPainting();}catch(Exception ex){_status.Text="应用失败："+ex.Message;}});
        Button("导出整卡 PNG",ChooseFile);Button("返回",RequestClose);
        bar.AddChild(_canvasOnly);
        _face.Size=new(720,1000);AddChild(_face);
        layout.AddChild(_preview);layout.AddChild(_status);
        _cardView=ResourceLoader.Load<PackedScene>("res://scenes/cards/card.tscn").Instantiate<NCard>();
        _cardView.Position=(Vector2)_face.Size/2;_cardView.Scale=Vector2.One*2;_face.AddChild(_cardView);
        _cardView.Model=CustomCards.ArtPreview(card);_cardView.UpdateVisuals(PileType.None,CardPreviewMode.Normal);
        _cardView.SetPortraitTexture(_texture);
        _portrait=_cardView.GetNode<TextureRect>(card.Rarity=="Ancient"?"%AncientPortrait":"%Portrait");
        // The same image rectangle and native frame are used in-game and in this viewport.
        _preview.Texture=_face.GetTexture();_preview.GuiInput+=Paint;
        _canvasOnly.Toggled+=raw=>{_last=null;_preview.Texture=raw?_texture:_face.GetTexture();};
        _status.Text=$"画布 {_artSize.X}×{_artSize.Y}，按游戏原版卡框实时预览。勾选「只看纯画布」可绘制边框遮挡区；「应用到草稿」仅保存插画，需回工坊保存方案。";
        CloseRequested+=RequestClose;
        TreeExiting+=()=>{while(_undo.TryPop(out var snapshot))snapshot.Dispose();};
        PopupCenteredClamped(new Vector2I(860,820),0.90f);
    }

    private void Paint(InputEvent input)
    {
        if(input is InputEventMouseButton button && button.ButtonIndex==MouseButton.Left){
            _last=null;if(!button.Pressed)return;
        }else if(input is not InputEventMouseMotion motion || !motion.ButtonMask.HasFlag(MouseButtonMask.Left))return;
        var mouse=(InputEventMouse)input;
        var point=ImagePoint(mouse.Position);
        if(!new Rect2(Vector2.Zero,_artSize).HasPoint(point)){_last=null;return;}
        if(_last==null){
            if(_undo.Count>=20){var items=_undo.ToArray();_undo.Clear();items[^1].Dispose();for(int i=items.Length-2;i>=0;i--)_undo.Push(items[i]);}
            _undo.Push((Image)_art.Duplicate());
        }
        var start=_last??point;
        int radius=(int)_brush.Value/2,steps=Math.Max(1,(int)Math.Ceiling(start.DistanceTo(point)/Math.Max(1,radius/2)));
        Color color=_erase.ButtonPressed?_paper:_ink.Color;
        for(int i=0;i<=steps;i++){
            var pos=(Vector2I)start.Lerp(point,(float)i/steps);
            for(int y=-radius;y<=radius;y++){
                int half=(int)Math.Sqrt(radius*radius-y*y);
                var row=new Rect2I(pos.X-half,pos.Y+y,2*half+1,1).Intersection(new(Vector2I.Zero,_artSize));
                if(row.HasArea())_art.FillRect(row,color);
            }
        }
        _last=point;_texture.Update(_art);_dirty=true;_preview.AcceptEvent();
    }
    internal Vector2 ImagePoint(Vector2 position)
    {
        if(_canvasOnly.ButtonPressed)return CardPaintingGeometry.ToTexture(position,_preview.Size,_artSize);
        var facePoint=CardPaintingGeometry.ToTexture(position,_preview.Size,_face.Size);
        var local=_portrait.GetGlobalTransformWithCanvas().AffineInverse()*facePoint;
        return CardPaintingGeometry.ToTexture(local,_portrait.Size,_artSize);
    }
    internal Vector2 PreviewPoint(Vector2 pixel)
    {
        Vector2 facePoint;
        Vector2 textureSize;
        if(_canvasOnly.ButtonPressed){facePoint=pixel;textureSize=_artSize;}
        else{
            var artScale=Math.Min(_portrait.Size.X/_artSize.X,_portrait.Size.Y/_artSize.Y);
            facePoint=_portrait.GetGlobalTransformWithCanvas()*((_portrait.Size-(Vector2)_artSize*artScale)/2+pixel*artScale);
            textureSize=_face.Size;
        }
        float scale=Math.Min(_preview.Size.X/textureSize.X,_preview.Size.Y/textureSize.Y);
        return (_preview.Size-textureSize*scale)/2+facePoint*scale;
    }
    private void ChooseFile()
    {
        var file=new FileDialog{Title="导出整张卡面 PNG",FileMode=FileDialog.FileModeEnum.SaveFile,Access=FileDialog.AccessEnum.Filesystem,Filters=["*.png ; PNG 图片"],CurrentFile=_fileName+".png",UseNativeDialog=true};
        AddChild(file);file.Canceled+=file.QueueFree;
        file.FileSelected+=async path=>{
            file.QueueFree();
            try{
                if(!path.EndsWith(".png",StringComparison.OrdinalIgnoreCase))path+=".png";
                var result=await SaveImage(path);
                _status.Text=result==Error.Ok?"已导出 "+path:"导出失败："+result;
            }catch(Exception ex){_status.Text="导出失败："+ex.Message;}
        };
        file.PopupCenteredRatio(.8f);
    }
    internal async Task<Error> SaveImage(string path)
    {
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        using var image=_face.GetTexture().GetImage();
        return image==null || image.IsEmpty()?Error.CantCreate:image.SavePng(path);
    }
}
